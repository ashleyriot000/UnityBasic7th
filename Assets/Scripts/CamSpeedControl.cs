using UnityEngine;
using UnityEngine.UI;

public class CamSpeedControl : MonoBehaviour
{
    public Rotator rotator;
    public Text rpmText;

    public void SetSpeed(float speed)
    {
        if (rotator == null)
            return;

        rotator.rotateSpeed = speed;
        rpmText.text = $"카메라 회전 속도 : {speed:F1}";
    }
}
