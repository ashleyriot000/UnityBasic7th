using UnityEngine;
using UnityEngine.EventSystems;

public class Rotator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool needRotate = true;
    public bool pointerReactable = true;    //포인터 반응 여부
    public Transform target = null;         //공전 타겟
    public Vector3 rotateAxis = Vector3.up;
    public float rotateSpeed = 30f;

    private float _distance;

    private void Start()
    {
        if(target != null)
        {
            //목적지 - 현재 위치 => 목적 방향과 거리를 알 수 있음.
            Vector3 direction = target.position - transform.position;
            _distance = direction.magnitude;

            //목적 방향으로 향하는 회전값 구하고 적용.
            //Quaternion.LookRotation 목표 방향으로 회전값을 구하는 메서드
            transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        }
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!pointerReactable)
            return;

        needRotate = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!pointerReactable)
            return;


        needRotate = false;
    }

    void Update()
    {
        //회전할 필요가 없으면 정지
        if (!needRotate)
            return;

        //Rotate(회전축 * 회전량 * 시간 변화량)
        transform.Rotate(rotateAxis * rotateSpeed * Time.deltaTime, Space.World);
        if(target != null)
        {
            transform.position = -transform.forward * _distance + target.position;
        }
    }
}
