using UnityEngine;
using UnityEngine.UI;

public class TriggerDetector : MonoBehaviour
{
    public Toggle detectToggle;
    public MeshRenderer render;
    public Color hitColor;
    private Color originColor;
    void Start()
    {
        if (render == null)
        {
            render = GetComponent<MeshRenderer>();
        }

        if (render != null)
        {
            originColor = render.material.color;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (render == null)
            return;

        render.material.color = hitColor;
        detectToggle.isOn = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (render == null)
            return;

        render.material.color = originColor;
        detectToggle.isOn = false;
    }
}
