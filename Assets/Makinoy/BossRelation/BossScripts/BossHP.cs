using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossHP : EnemyTakeDamage
{
    //[SerializeField, Header("その敵のHP")] protected int _enemyHP = 1000;
    public int BossHPVariable
    {
        get { return _enemyHP; }
    }
    //[Header("チャージ時間に乗算する数値")]
    //[SerializeField] protected int _damageMultiplier = 499;
    //[Header("ノーチャージでも与えられる最低ダメージ")]
    //[SerializeField] protected int _minDamage = 200;
    //[Header("爆発に乗算する値")]
    //[SerializeField] protected int _explosionMultiplier = 1000;
    [Header("必殺技のダメージ")]
    [SerializeField] protected float _ultMultiplier = 1500;
    //[Header("死ぬまでの時間を調整する値")]
    //[SerializeField] protected float _deathTimeMultiplier = 2.5f;


    private GameObject[] _enemyObjects = default;
    private GameObject[] _enemyObjects2 = default;
    //protected CoinKeep _coinKeep = default;
    private readonly string PLAYERTAGNAME = "Player";
    private readonly string ENEMYTAGNAME = "Enemy";

    private void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);
        _coinKeep = _playerObject.GetComponent<CoinKeep>();
    }
    public override void SetTakeDamege(float chargeTime, PlayerState state)
    {
        _damageAnimator.SetTrigger("Damage");
        if (state == PlayerState.Ultimate)
        {
            float damage = _ultMultiplier;
            _enemyHP = (_enemyHP - (int)damage);
            if (_enemyHP <= 0)
            {
                StartCoroutine(DeathProtocol(chargeTime));
            }
        }
        else
        {
            float damage = chargeTime * _damageMultiplier;
            damage = Mathf.Max(damage, _minDamage);
            _enemyHP = (_enemyHP - (int)damage);
            if (_enemyHP <= 0)
            {
                StartCoroutine(DeathProtocol(chargeTime));
            }
        }
    }

    public override void SetExplosionDamgage(float chargeTime)
    {
        float damage = _explosionMultiplier;
        _enemyHP = (_enemyHP - (int)damage);
        if (_enemyHP <= 0)
        {
            StartCoroutine(DeathProtocol(1));
        }

    }

    //public  void SetExplosionDamgage(float chargeTime)
    //{
    //    float damage = chargeTime * _explosionMultiplier;
    //    _enemyHP = (_enemyHP - (int)damage);
    //    if (_enemyHP <= 0)
    //    {
    //        StartCoroutine(DeathProtocol(chargeTime));
    //    }
    //}

    public override IEnumerator DeathProtocol(float chargeTime)
    {
        float timeLeftUntilDeath = chargeTime /_deathTimeMultiplier;
        yield return new WaitForSeconds(timeLeftUntilDeath);
        _coinKeep.AdditionCoin();
        _enemyObjects = GameObject.FindGameObjectsWithTag("Enemy");
        _enemyObjects2 = GameObject.FindGameObjectsWithTag("Armor");
        foreach (GameObject enemy in _enemyObjects)
        {
            GameObject.Destroy(enemy);
        }
        foreach (GameObject enemy2 in _enemyObjects2)
        {
            GameObject.Destroy(enemy2);
        }
        Instantiate(_deathObject, transform.position, Quaternion.identity);
        Destroy(this.gameObject);

    }
}
