using UnityEngine;
using UnityEngine.InputSystem;

public class PhysicsMover : MonoBehaviour
{
    public Mover.MoveType mType = Mover.MoveType.Camera;
    public Vector3 forward = Vector3.zero;
    public float speed = 3f;
    public Transform targetCamera;
    public Rigidbody rb;

    private void Start()
    {
        if(targetCamera == null)
        {
            targetCamera = Camera.main.transform;
        }

        if(rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        if(rb != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
    }

    /// <summary>
    /// 프로젝트 설정에 정해놓은 시간에 한번 업데이트, 업데이트 한번에 여러번 호출될 수도
    /// 호출이 안될 수 도 있다.
    /// </summary>
    void FixedUpdate()
    {
        if(mType == Mover.MoveType.Self)
        {
            rb.MovePosition(
                rb.position + 
                (transform.forward * forward.z + transform.right * forward.x) * 
                speed * Time.fixedDeltaTime);
        }
        else if(mType == Mover.MoveType.World)
        {
            rb.MovePosition(
                rb.position + 
                (Vector3.forward * forward.z + Vector3.right * forward.x) * 
                speed * Time.fixedDeltaTime);
        }
        else
        {
            //카메라 기준 이동
            Vector3 f = targetCamera.forward;
            f.y = 0f;
            f = f.normalized;
            Vector3 r = targetCamera.right;
            r.y = 0f;
            r = r.normalized;

            rb.MovePosition(
                rb.position +
                (f * forward.z + r * forward.x) * speed * Time.fixedDeltaTime);
        }
    }

    public void OnMove(InputValue value)
    {
        //입력값은 2차원 Vector값이라  Z축이 없음.
        Vector2 direction = value.Get<Vector2>();
        //좌우방향은 X, 위아래 방향은 Z축으로 바꾸어야 함.
        forward.x = direction.x;
        forward.z = direction.y;
    }
}
