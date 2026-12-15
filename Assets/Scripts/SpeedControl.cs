using UnityEngine;
using UnityEngine.UI;

public class SpeedControl : MonoBehaviour
{
    public ShaftController shaft;
    public Text rpmText;

    public void SetRPM(float rpm)
    {
        if (shaft == null)
            return;

        shaft.SetRPM(rpm);
        rpmText.text = $"RPM : {rpm}";
    }
}
