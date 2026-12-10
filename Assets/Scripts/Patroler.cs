using UnityEngine;

public class Patroler : MonoBehaviour
{
    //public Vector3[] destinations;     //목적지들 위치
    public Transform[] destinations;
    public Transform patroler;     //순환하는 게임오브젝트
    public float speed;             //이동 속도(m/s)
    public int count = 0;           //순환 횟수(0:무제한, 1~ 지정횟수)
    
    private bool _hasArrival;        //도착 여부
    private int _index;              //도착지 순서
    private int _current;            //현재 순환한 횟수.
    
    void Start()
    {
        if (destinations.Length < 2)
        {
            _hasArrival = true;
            return;
        }
            
        _index = 1;
        patroler.localPosition = destinations[0].localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        //도착했으면 멈춰.
        if (_hasArrival)
            return;


        //목적지로 이동.
        patroler.localPosition =
            Vector3.MoveTowards(
                patroler.localPosition,
                destinations[_index].localPosition,
                speed * Time.deltaTime);

        //목적지와 같으면 다음 도착지로 변경
        if (patroler.localPosition == destinations[_index].localPosition)
        {
            patroler.localPosition = destinations[_index].localPosition;
            if (_index == 0)
                _current++; 
            
            _index++;

            //모든 도착지를 경유했으면 첫 목적지로 변경
            if (_index >= destinations.Length)
            {
                _index = 0;
            }

            if (count > 0 && _current == count)
                _hasArrival = true;
        }
    }
}
