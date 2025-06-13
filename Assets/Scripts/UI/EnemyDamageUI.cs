using UnityEngine;
using UnityEngine.UI;

public class EnemyDamageUI : MonoBehaviour
{
    [SerializeField]private Slider _hpSlider;


    public void Initialize( float maxHP)
    {
        _hpSlider.maxValue = maxHP;
        _hpSlider.value = maxHP;
    }

    public void UpdateHP(float currentHP)
    {
        Debug.Log(currentHP);
        _hpSlider.value = currentHP;
    }

}
