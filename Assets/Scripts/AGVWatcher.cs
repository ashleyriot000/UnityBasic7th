using System;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class AGVWatcher : MonoBehaviour
{
    //AGV의 패턴
    public enum MoveState
    {
        None = 0,
        Watching,       //감시중
        Tracing,        //추적중
        Returning,      //복귀중
        Max
    }

    public NavMeshAgent agent;
    public Transform target;
    public MoveState currentState = MoveState.Watching;

    [Header("감시 모드 관련")]
    public Transform eyePosition;
    public Transform watchPoint;
    [Range(5f, 100f)]
    public float watchableDistance = 5f;
    [Range(10f, 90f)]
    public float watchableAngle = 30f;
    public float watchRotateSpeed = 20f;
    public float watchRotateAngle = 15f;

    [Header("추적 모드 관련")]
    public GameObject explosionEffect;
    public float interval = 1f;         //AI의 판단 주기
    public float explosionDistance = 1f;//폭발 거리

    public int explosionDMG = 1;
    private bool _isLeft = false;
    private float _nextTime;


    private void Start()
    {
        if(agent == null)
            agent = GetComponent<NavMeshAgent>();

        switch (currentState)
        {

            case MoveState.Watching:
                SetWatchMode();
                break;
            case MoveState.Tracing:
                SetTraceMode();
                break;            
            default:
                break;
        }
    }

    private void Update()
    {
        switch (currentState)
        {
            case MoveState.Watching:
                Watch();
                break;
            case MoveState.Tracing:
                Trace();
                break;
            case MoveState.Returning:
                Return();
                break;
            default:
                break;
        }
    }

    private void Return()
    {
        //귀환 도중이어도 타겟이 감지되면 다시 추적모드로 전환
        if(target != null && CheckTarget(false, out float distance))
        {
            SetTraceMode();
            return;
        }

        //감시지역까지 도착했는지 확인
        if(!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            SetWatchMode();
        }
    }

    private void Trace()
    {
        if (target == null)
        {
            SetReturnMode();
            return;
        }

        if(!CheckTarget(true, out float distance))
        {
            SetReturnMode();
            return;
        }

        if(distance < explosionDistance)
        {
            //폭발 이펙트 생성
            Instantiate<GameObject>(explosionEffect, transform.position, transform.rotation);
            //Health 컴포넌트를 찾아서 TakeDamage메서드 호출하기(?키워드를 이용해서 못찾으면 호출하지 않게)
            target.GetComponent<Health>()?.TakeDamage(explosionDMG);
            //자폭으로 파괴하기
            Destroy(gameObject);
        }

        if (_nextTime > Time.time)
            return;

        _nextTime = Time.time + interval;
        agent.SetDestination(target.position);
    }

    private void SetReturnMode()
    {
        currentState = MoveState.Returning;
        agent.updatePosition = true;
        agent.updateRotation = true;

        //감시 지역으로 돌아가기.
        agent.SetDestination(watchPoint.position);
    }

    private void Watch()
    {
        //삼항연산자 (bool) ? A : B;  앞의 참/거짓 결과에 따라 참이면 
        Quaternion destination = _isLeft ? watchPoint.rotation * Quaternion.Euler(0f, -watchableAngle, 0f) :
            watchPoint.rotation * Quaternion.Euler(0f, watchableAngle, 0f);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, destination, watchRotateSpeed * Time.deltaTime);

        if (Quaternion.Angle(transform.rotation, destination) < 0.001f)
        {
            _isLeft = !_isLeft;
        }

        if(target != null && CheckTarget(false, out float targetDistance))
        {
            SetTraceMode();
        }
    }

    /// <summary>
    /// 타겟이 시야거리, 시야각 안에 들어와 있는지 체크하는 함수
    /// </summary>
    /// <param name="onlyDistanceCheck">거리만 확인할 거냐</param>
    /// <param name="targetDistance">타겟과의 거리</param>
    /// <returns></returns>
    private bool CheckTarget(bool onlyDistanceCheck, out float targetDistance)
    {
        //타겟의 방향을 알아냄
        //목적지 - 현재 위치 => 현재 위치기준 목적지 방향과 거리를 알아낼 수 있음.
        Vector3 toward = target.position - transform.position;
        targetDistance = toward.magnitude;
        if (targetDistance > watchableDistance)
            return false;   //못찾음

        if (onlyDistanceCheck)
            return true;

        //벡터의 내적을 이용. 정면 방향에 타겟이 있는지 구할 수 있음.
        //타겟과 나의 정면이 일치할 경우 1, 반대방향이면 -1, 좌우 90방향에 있으면 0
        if(Vector3.Dot(eyePosition.forward, toward.normalized) > Mathf.Cos(watchableAngle * Mathf.Deg2Rad))
        {
            return true; //찾아냄
        }

        return false;
    }

    private void SetTraceMode()
    {
        agent.updateRotation = true;
        agent.updatePosition = true;
        agent.SetDestination(target.position);
        _nextTime = Time.time + interval;
        currentState = MoveState.Tracing;
        
    }

    private void SetWatchMode()
    {
        _isLeft = true;
        agent.updatePosition = false;
        agent.updateRotation = false;
        currentState = MoveState.Watching;
    }





    //씬뷰 화면에 항상 그려주는 함수
    private void OnDrawGizmos()
    {
        //시야 반경을 원형으로 그리기
        if (currentState == MoveState.Watching)
            Handles.color = Color.orange;
        else if(currentState == MoveState.Tracing)
            Handles.color = Color.red;

        Handles.DrawWireDisc(eyePosition.position, Vector3.up, watchableDistance);

        //부채꼴 왼쪽/오른쪽 경계선
        Vector3 leftAngle = CalculateAngle(-watchableAngle, true);
        Vector3 rightAngle = CalculateAngle(watchableAngle, true);
        Handles.DrawLine(eyePosition.position, leftAngle * watchableDistance + eyePosition.position);
        Handles.DrawLine(eyePosition.position, rightAngle * watchableDistance + eyePosition.position);
        if (currentState == MoveState.Watching)
            Handles.color = new Color(1, 0.64f, 0, 0.1f);
        else if (currentState == MoveState.Tracing)
            Handles.color = new Color(1, 0, 0, 0.1f);

        Handles.DrawSolidArc(eyePosition.position, Vector3.up, leftAngle, watchableAngle * 2f, watchableDistance);
    }

    private Vector3 CalculateAngle(float angle, bool anglesGlobal)
    {
        if(anglesGlobal)
        {
            angle += eyePosition.eulerAngles.y;
        }

        return new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0f, Mathf.Cos(angle * Mathf.Deg2Rad));
    }

    //게임오브젝트를 선택하면 씬뷰 화면에 그려주는 함수
    //private void OnDrawGizmosSelected()
    //{

    //}

}
