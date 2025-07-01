using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombTakeDamage : EnemyTakeDamage
{
    [Header("”š”­ƒvƒƒgƒRƒ‹İ’è")]
    [SerializeField] private BombProtocol _bombProtocol = default;
    private bool _hasExploted = false;

    public override void SetExplosionDamgage(float chargeTime)
    {
        if (_hasExploted) return;
        float damage = chargeTime * _explosionMultiplier;
        _enemyHP = (_enemyHP - (int)damage);
        if (_enemyHP <= 0)
        {
            _bombProtocol.BombCircleCheck();
            _coinKeep.AdditionCoin();
            _hasExploted = true;
            Destroy(this.gameObject);
        }
    }

    public override IEnumerator DeathProtocol(float chargeTime)
    {
        float timeLeftUntilDeath = chargeTime / _deathTimeMultiplier;
        _playTheSEManager.PlayEnemyDeathSound();
        yield return new WaitForSeconds(timeLeftUntilDeath);
        _bombProtocol.BombCircleCheck();
        _playTheSEManager.PlayMoneyDropSound();
        _coinKeep.AdditionCoin();
        Instantiate(_deathObject, transform.position, Quaternion.identity);
        Destroy(this.gameObject);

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