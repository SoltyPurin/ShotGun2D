using UnityEngine;
using UnityEngine.UI;

public class EnemyDamageUI : MonoBehaviour
{
    [SerializeField]protected Slider _hpSlider;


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
