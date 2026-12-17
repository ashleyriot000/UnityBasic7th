using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 5;

    private int currentHp;

    private void OnEnable()
    {
        currentHp = maxHealth;
    }

    /// <summary>
    /// 체력을 깍는 데미지를 받는 메서드
    /// </summary>
    /// <param name="dmg">받는 데미지량</param>
    /// <returns>데미지로 인한 사망했는지 여부</returns>
    public bool TakeDamage(int dmg)
    {
        currentHp = Mathf.Clamp(currentHp - dmg, 0, maxHealth);
        if (currentHp == 0)
        {
            Die();
            return true;
        }

        return false;
    }

    private void Die()
    {
        //파괴
        //Destroy(gameObject);

        //비활성화(부활 가능)
        gameObject.SetActive(false);
    }
}
