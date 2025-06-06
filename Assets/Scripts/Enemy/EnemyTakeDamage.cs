using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTakeDamage : MonoBehaviour
{
    [Header("その敵のHP")]
    [SerializeField] private int _enemyHP = 1000;
    public virtual void TakeDamege(float chargeTime)
    {
        float damage = chargeTime * 499;
        _enemyHP = (_enemyHP - (int)damage);
        Debug.Log("ダメージは"+(int)damage);
        Debug.Log("残りHP" + _enemyHP);
        if(_enemyHP<= 0)
        {
            Destroy(this.gameObject);
        }
    }
}
