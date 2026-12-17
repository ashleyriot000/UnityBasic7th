using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Healthbar : MonoBehaviour
{
    public Slider bar;
    public Text label;

    public float duration = 1f;
    public Ease easingType = Ease.Linear;

    private float _max;


    /// <summary>
    /// 슬라이더 최대 값을 설정.
    /// </summary>
    /// <param name="maxHealth"></param>
    public void Initialize(int maxHealth)
    {
        bar.DOKill();
        bar.maxValue = maxHealth;
        bar.value = maxHealth;
        _max = maxHealth;
        UpdateLabel(_max);
    }

    /// <summary>
    /// 슬라이더의 값을 변경하는 메서드
    /// </summary>
    /// <param name="health"></param>
    public void ChangeHealth(int health)
    {
        //bar.value = health;
        bar.DOKill();
        bar.DOValue(health, duration)
            .SetEase(easingType)
            .SetLink(gameObject)
            .OnUpdate(() => UpdateLabel(bar.value))
            .OnComplete(() => UpdateLabel(health));
    }

    private void UpdateLabel(float value)
    {
        if (label != null)
        {
            label.text = $"{value:F1} / {_max:F1}";
        }
    }
}
