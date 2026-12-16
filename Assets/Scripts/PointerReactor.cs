using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class PointerReactor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UnityEvent<Color> onChangedColor;
    public MeshRenderer render;
    private Color originColor;


    public Color GetColor
    {
        get
        {
            return originColor;    
        }
        set
        {
            if (originColor == value)
                return;

            originColor = value;
            onChangedColor?.Invoke(originColor);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (render == null)
            return;

        render.material.color = Random.ColorHSV();
        GetColor = Random.ColorHSV();
        render.material.EnableKeyword("_EMISSION");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (render == null)
            return;

        render.material.color = originColor;
        render.material.DisableKeyword("_EMISSION");
    }

    private void Start()
    {
        if (render == null)
            render = GetComponent<MeshRenderer>();

        if (render != null)
        {
            render.material.color = originColor = Random.ColorHSV();
        }

        onChangedColor.AddListener((x) => Debug.Log($"색이 바뀌었어. {x}으로!!"));
        GetColor = Color.white;
    }
}
