using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public class FollowCamera : MonoBehaviour
{
    public Transform camTransform;      //따라다닐 카메라의 트랜스폼    
    public Transform targetTransform;   //카메라가 바라봐야 하는 트랜스폼
    public float distance = 3f;         //카메라와 타겟과의 거리
    public float sensitivity = 0.1f;    //마우스 감도

    private Vector3 currentAngle;       //현재 각도

    void Start()
    {
        camTransform.position = targetTransform.position + (-camTransform.forward * distance);
        currentAngle = camTransform.rotation.eulerAngles;
    }

    
    void LateUpdate()
    {
        camTransform.rotation = Quaternion.Euler(currentAngle);
        if (camTransform != null && targetTransform != null)
        {
            camTransform.position = -camTransform.forward * distance + targetTransform.position;
        }
    }

    public void OnLook(InputValue value)
    {
#if UNITY_EDITOR
        if (EditorApplication.isPlaying)
        {
            if (Time.frameCount < 5)
                return;
        }
#endif

        Vector2 delta = value.Get<Vector2>();
        currentAngle.y += delta.x * sensitivity;
        currentAngle.x -= delta.y * sensitivity;
        currentAngle.x = Mathf.Clamp(currentAngle.x, -89f, 89f);
    }
}
