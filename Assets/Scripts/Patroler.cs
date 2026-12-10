using UnityEngine;

public class Patroler : MonoBehaviour
{
    public Vector3[] destinations;     //목적지들 위치
    public float speed;             //이동 속도(m/s)
    
    private bool _hasArrival;        //도착 여부
    private int _index;              //도착지 순서
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //도착했으면 멈춰.
        //if (_hasArrival)
        //    return;

        //목적지로 이동.
        transform.position =
            Vector3.MoveTowards(
                transform.position,
                destinations[_index],
                speed * Time.deltaTime);

        //목적지와 같으면 도착 완료 
        if (transform.position == destinations[_index])
        {
            //hasArrival = true;
            _index++;
            if (_index >= destinations.Length)
                _index = 0;
        }
    }
}
