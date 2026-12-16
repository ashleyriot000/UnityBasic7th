using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterAnimation : MonoBehaviour
{
    public Animator anim;

    void Start()
    {
        if(anim == null)
            anim = GetComponent<Animator>();
    }

    public void OnMove(InputValue value)
    {
        anim.SetFloat("Speed", value.Get<Vector2>().magnitude);
    }

    public void OnSprint(InputValue value)
    {
        anim.SetBool("IsRunning", value.isPressed);
    }

}
