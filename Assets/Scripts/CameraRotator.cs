using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRotator : MonoBehaviour
{
    public float sensitivity = 0.1f;        //마우스 감도
    private Vector2 currentAngle;        //현재 방향(360도 기준)
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        currentAngle = transform.rotation.eulerAngles;
        currentAngle.y = 0;
    }

    private void Update()
    {
        transform.rotation = Quaternion.Euler(currentAngle);
    }


    /// <summary>
    /// 마우스 포인터의 변화값을 받는 콜백 함수
    /// </summary>
    /// <param name="value"></param>
    public void OnLook(InputValue value)
    {
#if UNITY_EDITOR
        if(EditorApplication.isPlaying)
        {
            if (Time.frameCount < 5)
                return;
        }
#endif

        Vector2 delta = value.Get<Vector2>();
        currentAngle.y += delta.x * sensitivity;
        currentAngle.x -= delta.y * sensitivity;
    }


}
