using UnityEngine;
using UnityEngine.InputSystem;

public class TargetRotator : MonoBehaviour
{
    public Mover.MoveType mType = Mover.MoveType.Self;      //이동 방식
    public float rotateSpeed = 90f; //회전 속도(초당 최대 회전 각도)
    public Transform targetCamera;  //카메라의 위치 정보

    private Quaternion targetRotation;  //목표 회전.
    private Vector2 _direction;         //유저 플레이어 인풋(WASD) 방향
    
    void Start()
    {
        //현재 방향을 목표방향으로 선정.
        targetRotation = transform.rotation;
    }

    
    void Update()
    {
        //방향키를 떼는 순간의 회전방향을 목표 방향으로 설정.
        if (_direction.sqrMagnitude < 0.1f)
        {
            targetRotation = transform.rotation;
            return;
        }
        //카메라 기준 방향
        Vector3 f = targetCamera.forward;
        f.y = 0f;
        f = f.normalized;
        Vector3 r = targetCamera.right;
        r.y = 0f;
        r = r.normalized;

        //최종 목표 방향을 계산.
        targetRotation = mType switch
        {
            Mover.MoveType.World =>
            Quaternion.LookRotation(Vector3.forward * _direction.y + Vector3.right * _direction.x,
            Vector3.up),
            Mover.MoveType.Camera =>
            Quaternion.LookRotation(f * _direction.y + r * _direction.x,
            Vector3.up),
            _ => Quaternion.identity
        };

        //최종 목표 방향으로 회전.
        transform.rotation = 
            Quaternion.RotateTowards(
                transform.rotation, 
                targetRotation, rotateSpeed * Time.deltaTime);
    }


    //WASD 방향키 입력의 콜백함수
    public void OnMove(InputValue value)
    {
        _direction = value.Get<Vector2>();
    }
}
