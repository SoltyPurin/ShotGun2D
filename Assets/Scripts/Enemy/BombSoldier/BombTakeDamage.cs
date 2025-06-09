using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombTakeDamage : EnemyTakeDamage
{
    [Header("爆発プロトコル設定")]
    [SerializeField] private BombProtocol _bombProtocol = default;
    private bool _hasExploted = false;

    public override void SetExplosionDamgage(float chargeTime)
    {
        if (_hasExploted) return;
        float damage = chargeTime * _explosionMultiplier;
        Debug.Log("爆発ダメージは" + damage);
        _enemyHP = (_enemyHP - (int)damage);
        if (_enemyHP <= 0)
        {
            _bombProtocol.BombCircleCheck();
            _coinKeep.AdditionCoin();
            Destroy(this.gameObject);
            _hasExploted = true;
        }
    }

    public void PlayerCollision()
    {
        Destroy(this.gameObject);
    }

    public void NormalDeath()
    {
        _coinKeep.AdditionCoin();
        Destroy(this.gameObject);
    }
}