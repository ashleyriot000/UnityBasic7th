using UnityEngine;
using UnityEngine.InputSystem;

public class Mover : MonoBehaviour
{
    public enum MoveType
    {
        Self,
        World,
        Camera
    }

    public MoveType mtype = MoveType.Self;  //이동 방식
    public Vector3 forward = Vector3.zero;  //이동 방향
    public float speed = 3f;                //이동 속도(㎧)
    public Transform targetCamera;

   /// <summary>
   /// 화면을 그릴때마다 한번 호출
   /// </summary>
    void Update()
    {
        //Translate(이동 방향 * 속도 * 시간의 변화량) => 현재 위치에서 파라메터에 입력한 벡터값만큼 이동.
        if (mtype == MoveType.Self)
            transform.Translate(forward * speed * Time.deltaTime);
        else if (mtype == MoveType.World)
            transform.Translate(forward * speed * Time.deltaTime, Space.World);
        else
        {
            //카메라 기준 이동
            Vector3 f = targetCamera.forward;
            f.y = 0f;
            f = f.normalized;
            Vector3 r = targetCamera.right;
            r.y = 0f;
            r = r.normalized;

            //transform.position += (f * forward.z + r * forward.x) * speed * Time.deltaTime;
            transform.Translate((f * forward.z + r * forward.x) * speed * Time.deltaTime, Space.World);

        }
    }

    //이동 콜백 함수
    public void OnMove(InputValue value)
    {
        //입력값은 2차원 Vector값이라  Z축이 없음.
        Vector2 direction = value.Get<Vector2>();
        //좌우방향은 X, 위아래 방향은 Z축으로 바꾸어야 함.
        forward.x = direction.x;
        forward.z = direction.y;
    }
    public void OnEnter()
    {
        Debug.Log("Enter키 눌렀지?!");
    }
}
