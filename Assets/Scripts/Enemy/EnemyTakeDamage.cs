using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTakeDamage : MonoBehaviour
{
    [SerializeField, Header("その敵のHP")] protected int _enemyHP = 1000;
    [Header("チャージ時間に乗算する数値")]
    [SerializeField] protected int _damageMultiplier = 499;
    [Header("ノーチャージでも与えられる最低ダメージ")]
    [SerializeField] protected int _minDamage = 200;
    [Header("爆発に乗算する値")]
    [SerializeField] protected int _explosionMultiplier = 1000;
    [Header("死ぬまでの時間を調整する値")]
    [SerializeField] protected float _deathTimeMultiplier = 2.5f;
    [SerializeField, Header("ステート切り替えのためのスクリプト")]
    private EnemyMove _enemyMove = default;
    [SerializeField, Header("HPのキャンバスのスクリプトを登録")]
    protected EnemyDamageUI _hpUI = default;

    private GameObject _playerObject = default;
    protected CoinKeep _coinKeep = default;
    private readonly string PLAYERTAGNAME = "Player";

    private void Start()
    {
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);
        _coinKeep = _playerObject.GetComponent<CoinKeep>();
        _hpUI.Initialize(_enemyHP);
    }
    public virtual void SetTakeDamege(float chargeTime,PlayerState state)
    {
        if(state == PlayerState.Ultimate)
        {
            _hpUI.UpdateHP(0);
            float delayInSeconds = 1.0f;
            float fakeCharge = delayInSeconds * _deathTimeMultiplier;
            StartCoroutine(DeathProtocol(fakeCharge));
        }
        else
        {
            float damage = chargeTime * _damageMultiplier;
            damage = Mathf.Max(damage, _minDamage);
            _enemyHP = (_enemyHP - (int)damage);
            _hpUI.UpdateHP(_enemyHP);
            if (_enemyHP <= 0)
            {
                StartCoroutine(DeathProtocol(chargeTime));
            }
        }
    }

    public void FallDamage()
    {
        _enemyMove.EnemyState = EnemyState.fall;
        _enemyHP -= _enemyHP;
        _coinKeep.AdditionCoin();
        StartCoroutine(FallDeathProtocol());
    }
    private IEnumerator FallDeathProtocol()
    {
        yield return new WaitForSeconds(2);
        Destroy(this.gameObject);
    }
    public virtual void SetExplosionDamgage(float chargeTime)
    {
        float damage = chargeTime * _explosionMultiplier;
        _enemyHP = (_enemyHP - (int)damage);
        _hpUI.UpdateHP(_enemyHP);
        if (_enemyHP <= 0)
        {
            StartCoroutine(DeathProtocol(chargeTime));
        }
    }

    public IEnumerator DeathProtocol(float chargeTime)
    {
        float timeLeftUntilDeath = chargeTime /_deathTimeMultiplier;
        yield return new WaitForSeconds(timeLeftUntilDeath);
        _coinKeep.AdditionCoin();
        Destroy(this.gameObject);
    }

    public IEnumerator ContactStoneDeath()
    {
        yield return new WaitForSeconds(1);
        Destroy(this.gameObject);
    }
}
