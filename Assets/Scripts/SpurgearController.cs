using UnityEngine;

public class SpurgearController : MonoBehaviour
{
    public Animator anim;
    public float maxSpeed = 20f;
    private float speed;
    private float direction = 1;

    void Start()
    {
        if(anim == null)
            anim = GetComponent<Animator>();

        if(anim != null)
        {
            anim.SetFloat("Speed", 0f);
        }
    }

    public void OnUp()
    {
        speed = Mathf.Clamp(speed + 0.1f, 0f, maxSpeed);
        anim.SetFloat("Speed", speed * direction);
    }
    public void OnDown()
    {
        speed = Mathf.Clamp(speed - 0.1f, 0f, maxSpeed);
        anim.SetFloat("Speed", speed * direction);
    }
    public void OnReverse()
    {
        direction *= -1;
        anim.SetFloat("Speed", speed * direction);
    }
}
