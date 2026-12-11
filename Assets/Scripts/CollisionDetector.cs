using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    public MeshRenderer render;
    public Color hitColor;
    private Color originColor;
    void Start()
    {
        if(render == null)
        {
            render = GetComponent<MeshRenderer>();
        }

        if(render != null)
        {
            originColor = render.material.color;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (render == null)
            return;

        render.material.color = hitColor;
    }

    //private void OnCollisionStay(Collision collision)
    //{
        
    //}

    private void OnCollisionExit(Collision collision)
    {
        if (render == null)
            return;

        render.material.color = originColor;
    }

}
