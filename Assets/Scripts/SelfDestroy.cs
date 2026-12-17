using UnityEngine;

public class SelfDestroy : MonoBehaviour
{
    public float duration = 1f;
    private float _deadTime;
    void Start()
    {
        _deadTime = Time.time + duration;
    }

    void Update()
    {
        if (_deadTime > Time.time)
            return;

        Destroy(gameObject);
    }
}
