using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Mover : MonoBehaviour
{
    public Vector3 forward = Vector3.zero;
    public float speed = 3f;

   
    void Update()
    {
        transform.Translate(forward * speed * Time.deltaTime);
    }

    public void OnMove(InputValue value)
    {
        Vector2 direction = value.Get<Vector2>();
        forward.x = direction.x;
        forward.z = direction.y;
    }
}
