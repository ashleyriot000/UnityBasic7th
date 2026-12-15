
using UnityEngine;

public class RobotArmController : MonoBehaviour
{
    public Animator anim;
    public GripperController gripper;

    void Start()
    {
        if (anim == null)
            anim = GetComponent<Animator>();

        if (anim != null)
        {
            anim.SetBool("IsOn", true);
        }
    }

    public void TurnOn(bool isOn)
    {
        if (anim == null)
            return;

        anim.SetBool("IsOn", isOn);
    }

    public void TryGrab()
    {
        if (anim == null)
            return;

        Debug.Log("TryGrab");
        anim.SetTrigger("Grab");
    }

    public void TryRelease()
    {
        if (anim == null)
            return;

        anim.SetTrigger("Release");
    }

    public void Grab()
    {
        if (gripper == null)
            return;

        gripper.Grab();
    }

    public void Release()
    {
        if (gripper == null)
            return;

        gripper.Release();
    }


}
