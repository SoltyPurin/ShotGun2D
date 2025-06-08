using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTakeDamage : MonoBehaviour
{
    [Header("その敵のHP")]
    [SerializeField] protected int _enemyHP = 1000;
    [Header("チャージ時間に乗算する数値")]
    [SerializeField] protected int _damageMultiplier = 499;
    [Header("爆発に乗算する値")]
    [SerializeField] protected int _explosionMultiplier = 1000;
    [Header("死ぬまでの時間を調整する値")]
    [SerializeField] protected float _deathTimeMultiplier = 2.5f;
    public virtual void SetTakeDamege(float chargeTime)
    {
        float damage = chargeTime * _damageMultiplier;
        _enemyHP = (_enemyHP - (int)damage);
        if(_enemyHP<= 0)
        {
            StartCoroutine(DeathProtocol(chargeTime));
        }
    }

    public virtual void SetExplosionDamgage(float chargeTime)
    {
        float damage = chargeTime * _explosionMultiplier;
        _enemyHP = (_enemyHP - (int)damage);
        if (_enemyHP <= 0)
        {
            StartCoroutine(DeathProtocol(chargeTime));
        }
    }

    private IEnumerator DeathProtocol(float chargeTime)
    {
        float timeLeftUntilDeath = chargeTime /_deathTimeMultiplier;
        yield return new WaitForSeconds(timeLeftUntilDeath);
        Destroy(this.gameObject);

    }
}
