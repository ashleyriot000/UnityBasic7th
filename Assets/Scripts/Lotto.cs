using UnityEngine;

public class Lotto : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log($"{gameObject.name} : 나 시작했어");
    }

    private void OnEnable()
    {
        Debug.Log($"{gameObject.name} : 나 활성화 됐어");
    }

    private void OnDisable()
    {
        Debug.Log($"{gameObject.name} : 나 비활성화 됐어");
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log($"[{Time.time}] 이만큼 시간이 지났어");
        
    }
}
