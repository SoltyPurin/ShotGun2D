using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTakeDamage : MonoBehaviour
{
    [Header("‚»‚Ì“G‚ÌHP")]
    [SerializeField] protected int _enemyHP = 1000;
    public virtual void TakeDamege(float chargeTime)
    {
        float damage = chargeTime * 499;
        _enemyHP = (_enemyHP - (int)damage);
        if(_enemyHP<= 0)
        {
            Destroy(this.gameObject);
        }
    }
}
