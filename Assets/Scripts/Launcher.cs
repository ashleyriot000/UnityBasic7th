using UnityEngine;
using UnityEngine.InputSystem;

public class Launcher : MonoBehaviour
{
    public GameObject prefab;
    public float launchPower = 1000f;
    public float launchDelay = 0.5f;

    private bool _isPressed = false;
    private float _nextLaunchTime;

    private void Start()
    {
        //커서를 화면 정가운데에 고정시키고 보이지 않게 함.
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void OnAttack(InputValue value)
    {
        _isPressed = value.isPressed;
    }

    private void Update()
    {
        if (_nextLaunchTime > Time.time)
            return;

        if(_isPressed)
        {
            GameObject go = Instantiate<GameObject>(prefab, transform.position, Quaternion.identity);
            Rigidbody rb = go.GetComponent<Rigidbody>();
            rb.AddForce(transform.forward * launchPower);
            _nextLaunchTime = Time.time + launchDelay;
        }
    }
}
