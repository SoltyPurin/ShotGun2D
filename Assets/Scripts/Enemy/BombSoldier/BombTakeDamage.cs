using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombTakeDamage : EnemyTakeDamage
{
    [Header("”š”­ƒvƒƒgƒRƒ‹İ’è")]
    [SerializeField] private BombProtocol _bombProtocol = default;
    private bool _hasExploted = false;
    public override void TakeDamege(float chargeTime)
    {
        if (_hasExploted) return;
        float damage = chargeTime * 499;
        _enemyHP = (_enemyHP - (int)damage);
        if (_enemyHP <= 0)
        {
            _hasExploted = true;
            _bombProtocol.BombCircleCheck();
            Destroy(this.gameObject);
        }
    }
}