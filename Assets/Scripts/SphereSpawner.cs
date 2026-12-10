using UnityEngine;

public class SphereSpawner : MonoBehaviour
{
    public GameObject prefab;   //스폰시킬 게임오브젝트
    public float startTime = 2f;    //처음 스폰 시작 시간
    public float spawnDelay = 0.5f; //스폰 딜레이 시간
    public Vector3 spawnCenterPosition = Vector3.zero;  
    public float spawnRange = 3f;       //스폰 랜덤 범위

    private float nextSpawnTime;    //다음 스폰 시간
    
    private void Start()
    {
        nextSpawnTime = Time.time + startTime;
    }

    void Update()
    {
        if (prefab == null)
            return;

        if (nextSpawnTime > Time.time)
            return;

        Vector3 spawnPos = spawnCenterPosition + Random.insideUnitSphere * spawnRange;
        GameObject.Instantiate<GameObject>(prefab, spawnPos, Quaternion.identity);
        nextSpawnTime = Time.time + spawnDelay;
    }
}
