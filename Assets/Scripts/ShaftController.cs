using UnityEngine;

public class ShaftController : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("목표 분당 회전수(RPM)")]
    [Range(0, 1200)]
    public int targetRPM = 100;

    [Tooltip("목표 속도에 도달하거나 멈출 때 걸리는 가감속 시간(초)")]
    public float accelerationTime = 1f;

    [Tooltip("회전할 축(기본:Y축)")]
    public Vector3 rotationAxis = Vector3.up;

    public Rigidbody rb;
    private float _currentSpeedRadPerSec = 0f;
    private float _smoothVelocity = 0f;

    void Start()
    {
        if(rb == null)
            rb = GetComponent<Rigidbody>();

        if(rb != null)
        {
            //리지드바디의 기본 각 회전속도 제한값은 7rad/s;
            rb.maxAngularVelocity = 600f;
            UpdateMaxAngularVelocity();
        }
    }

    void FixedUpdate()
    {
        //1. RPM을 라디안/초(rad/s)로 변환
        //공식: RPM * 6(초당 각도) * (Math.PI / 180) = RPM * 0.10472...
        float targetSpeedRadPerSec = targetRPM * 6f * Mathf.Deg2Rad;

        //2. SmoothDamp를 사용해 현재 속도를 목표 속도로 부드럽게 보간(가감속 기능 구현)
        _currentSpeedRadPerSec = Mathf.SmoothDamp(
            _currentSpeedRadPerSec,
            targetSpeedRadPerSec,
            ref _smoothVelocity,
            accelerationTime,
            Mathf.Infinity,
            Time.fixedDeltaTime
            );

        //3. Rigidbody의 각속도(angularVelocity)에 반영
        rb.angularVelocity = rotationAxis.normalized * _currentSpeedRadPerSec;
    }
    /// <summary>
    /// 초당 최대 회전수 한계를 계산해서 리지드바디에 회전 한계속도를 제한을 푸는 용도.
    /// </summary>
    public void UpdateMaxAngularVelocity()
    {
        if (rb == null)
            return;

        float maxReqRad = Mathf.Abs(targetRPM * 6f * Mathf.Deg2Rad);
        if(rb.maxAngularVelocity < maxReqRad)
        {
            rb.maxAngularVelocity = maxReqRad;
        }
    }
    /// <summary>
    /// 목표 RPM 변경 함수
    /// </summary>
    /// <param name="value">분당 최대 회전수</param>
    public void SetRPM(float value)
    {
        targetRPM = (int)value;
        UpdateMaxAngularVelocity();
    }
}
