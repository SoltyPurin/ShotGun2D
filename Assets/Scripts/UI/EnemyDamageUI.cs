using UnityEngine;
using UnityEngine.UI;

public class EnemyDamageUI : MonoBehaviour
{
    private Slider _hpSlider;

    private void Awake()
    {
        _hpSlider = GetComponentInChildren<Slider>();
    }
    public void Initialize( float maxHP)
    {
        _hpSlider.maxValue = maxHP;
        _hpSlider.value = maxHP;
    }

    public void UpdateHP(float currentHP)
    {
        _hpSlider.value = currentHP;
    }

}
