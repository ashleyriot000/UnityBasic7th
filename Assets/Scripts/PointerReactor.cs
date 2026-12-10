using UnityEngine;
using UnityEngine.EventSystems;

public class PointerReactor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public MeshRenderer render;
    private Color originColor;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (render == null)
            return;

        render.material.color = Random.ColorHSV();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (render == null)
            return;

        
        render.material.color = originColor;
    }

    private void Start()
    {
        if (render == null)
            render = GetComponent<MeshRenderer>();

        if (render != null)
        {
            render.material.color = originColor = Random.ColorHSV();
        }
    }
}
