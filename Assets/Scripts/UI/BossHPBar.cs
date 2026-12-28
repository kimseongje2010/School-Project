using UnityEngine;
using UnityEngine.UI;

public class BossHPBar : MonoBehaviour
{
    private Slider slider;
    private Boss boss;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slider = GetComponent<Slider>();
        boss = Boss.Instance;
    }

    private void Update()
    {
        slider.value = boss.hp / boss.maxHp;
    }
}
