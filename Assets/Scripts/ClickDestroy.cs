using UnityEngine;
using UnityEngine.EventSystems;

public class ClickDestroy : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        //gameObject.SetActive(false);  //비활성화
        Destroy(gameObject);        //씬에서 소거시킴.
    }
}
