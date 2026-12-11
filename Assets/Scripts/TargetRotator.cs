using UnityEngine;
using UnityEngine.InputSystem;

public class TargetRotator : MonoBehaviour
{
    public Mover.MoveType mType = Mover.MoveType.Self;      //이동 방식
    public float rotateSpeed = 90f; //회전 속도(초당 최대 회전 각도)
    public Transform targetCamera;  //카메라의 위치 정보

    private Quaternion targetRotation;  //목표 회전.
    
    void Start()
    {
        targetRotation = transform.rotation;
    }

    
    void Update()
    {
        transform.rotation = 
            Quaternion.RotateTowards(
                transform.rotation, 
                targetRotation, rotateSpeed * Time.deltaTime);
    }

    public void OnMove(InputValue value)
    {
        Vector2 direction = value.Get<Vector2>();

        //방향키를 떼는 순간의 회전방향을 목표 방향으로 설정.
        if(direction.sqrMagnitude < 0.1f)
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


        targetRotation = mType switch
        {
            Mover.MoveType.World => 
            Quaternion.LookRotation(Vector3.forward * direction.y + Vector3.right * direction.x,
            Vector3.up),
            Mover.MoveType.Camera => 
            Quaternion.LookRotation(f * direction.y + r * direction.x,
            Vector3.up),
            _ => Quaternion.identity
        };
    }
}
