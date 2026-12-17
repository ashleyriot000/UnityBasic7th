using UnityEditor;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 5;
    public Healthbar bar;
    public bool debugMode = false;
    //[SerializeField] 코드상으로는 비공개를 유지하지만 인스펙터 창에는 표시해줌.
    [SerializeField, Delayed] private int currentHp;

    private void Awake()
    {
            
    }

    private void OnEnable()
    {
        currentHp = maxHealth;
        if(bar == null)
        {
            GameObject go = GameObject.Find("Slider");
            if(go != null)
                bar = go.GetComponent<Healthbar>();

            if (bar != null)
                bar.Initialize(currentHp);
        }
    }

    /// <summary>
    /// 체력을 깍는 데미지를 받는 메서드
    /// </summary>
    /// <param name="dmg">받는 데미지량</param>
    /// <returns>데미지로 인한 사망했는지 여부</returns>
    public bool TakeDamage(int dmg)
    {
        currentHp = Mathf.Clamp(currentHp - dmg, 0, maxHealth);
        if(bar != null)
        {
            bar.ChangeHealth(currentHp);
        }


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

#if UNITY_EDITOR
    //인스펙터 창에 변수를 변경했을 때 호출되는 함수.
    private void OnValidate()
    {

        //재생중이 아니면 무시
        if (!EditorApplication.isPlaying)
            return;

        //디버깅 모드가 아니면 무시
        if (!debugMode)
            return;

        bar.ChangeHealth(currentHp);
    }
#endif
}
