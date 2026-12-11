using UnityEngine;
using UnityEngine.EventSystems;

public class ClickDestroy : MonoBehaviour, IPointerDownHandler
{
    public AudioClip clip;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        //씬 안에 "이름"으로 된 게임오브젝트를 찾아 반환.
        GameObject go = GameObject.Find("DestroyCount");
        //반환된 게임오브젝트가 들어있다면
        if(go != null)
        {
            //게임오브젝트 안에 DestroyCounter 컴포넌트를 찾아 반환.
            DestroyCounter dc = go.GetComponent<DestroyCounter>();
            //컴포넌트가 들어 있다면
            if(dc != null)
            {
                //원하는 메서드 호출.
                dc.AddCount();
            }
        }

        AudioSource.PlayClipAtPoint(clip, transform.position);
        //gameObject.SetActive(false);  //비활성화
        Destroy(gameObject);        //씬에서 소거시킴.
    }
}
