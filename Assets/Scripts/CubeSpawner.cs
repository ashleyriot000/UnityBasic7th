using System.Collections.Generic;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    public GameObject prefab;
    public float startSpawnTime = 2f;
    public float spawnDelay = 5f;
    public RobotArmController robotArm;

    public List<Rigidbody> triggerList = new List<Rigidbody>();

    private float nextSpawnTime = 0f;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"{other.gameObject.name} Enter");
        if (other.attachedRigidbody.isKinematic)
            return;

        if (triggerList.Contains(other.attachedRigidbody))
            return;

        triggerList.Add(other.attachedRigidbody);
        if (triggerList.Count > 0)
            robotArm.TryGrab();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!triggerList.Contains(other.attachedRigidbody))
            return;

        triggerList.Remove(other.attachedRigidbody);
    }
    private void Start()
    {
        nextSpawnTime = Time.time + startSpawnTime;
    }

    private void Update()
    {
        if (triggerList.Count > 0)
            return;

        if (nextSpawnTime > Time.time)
            return;

        Instantiate<GameObject>(prefab, transform.position, transform.localRotation);
        nextSpawnTime = Time.time + spawnDelay;
    }
}
