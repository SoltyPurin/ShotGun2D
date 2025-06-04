using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTakeDamage : MonoBehaviour
{
    [Header("‚»‚Ì“G‚ÌHP")]
    [SerializeField] private float _enemyHP = 10;
    public virtual void TakeDamege(float damage)
    {
        _enemyHP -= damage;
    }
}
