using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Healthbar : MonoBehaviour
{
    public Slider bar;

    public float duration = 1f;
    public Ease easingType = Ease.Linear;


    /// <summary>
    /// 슬라이더 최대 값을 설정.
    /// </summary>
    /// <param name="maxHealth"></param>
    public void Initialize(int maxHealth)
    {
        bar.maxValue = maxHealth;
    }

    /// <summary>
    /// 슬라이더의 값을 변경하는 메서드
    /// </summary>
    /// <param name="health"></param>
    public void ChangeHealth(int health)
    {
        //bar.value = health;
        bar.DOValue(health, duration).SetEase(easingType);
    }

}
