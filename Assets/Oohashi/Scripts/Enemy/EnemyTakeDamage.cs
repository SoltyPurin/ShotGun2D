using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTakeDamage : MonoBehaviour
{
    [SerializeField, Header("敵のHP")] protected int _enemyHP = 1000;
    [Header("ダメージに乗算する値")]
    [SerializeField] protected int _damageMultiplier = 499;
    [Header("ノーチャージの時の最低ダメージ")]
    [SerializeField] protected int _minDamage = 200;
    [Header("爆発の時の乗算値")]
    [SerializeField] protected int _explosionMultiplier = 1000;
    [Header("死ぬまでのタイムラグ")]
    [SerializeField] protected float _deathTimeMultiplier = 2.5f;
    [SerializeField, Header("移動のスクリプト")]
    protected EnemyMove _enemyMove = default;
    [SerializeField, Header("HPを表示するUI")]
    protected EnemyDamageUI _hpUI = default;
    [SerializeField, Header("コイン落とすスクリプト")]
    private PlayerCoinDrop _playerCoinDrop = default;
    //[SerializeField, Header("死んだときのアニメーションスクリプト")]
    //private Effect _deathAnimation = default;
    [Header("アニメーションのオブジェクト")]
    public GameObject _deathObject = default;
    [Header("ダメージエフェクトのアニメーター")]
    public Animator _damageAnimator = default;

    protected GameObject _playerObject = default;
    protected CoinKeep _coinKeep = default;
    private readonly string PLAYERTAGNAME = "Player";
    protected SEManager _playTheSEManager = default;

    private bool _bombDeath = false;//爆弾で死んだかを確認
    public int get_EnemyHP
    {
        get { return _enemyHP; }
    }
    public bool get_BombDeath
    {
        get { return _bombDeath; }
    }
    private void Start()
    {
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);
        _coinKeep = _playerObject.GetComponent<CoinKeep>();
        GameObject seManager = GameObject.FindWithTag("SEManager");
        _playTheSEManager = seManager.GetComponent<SEManager>();
        if(_hpUI != null)
        {
            _hpUI.Initialize(_enemyHP);
        }
    }
    public virtual void SetTakeDamege(float chargeTime,PlayerState state)
    {
        _damageAnimator.SetTrigger("Damage");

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
            _playTheSEManager.PlayEnemyDamageSound();
            if (_enemyHP <= 0)
            {
                StartCoroutine(DeathProtocol(chargeTime));
            }
        }
    }

    public virtual void SetMirrorDamage(float chargeTime)
    {
        float damage = chargeTime * _damageMultiplier;
        damage = Mathf.Max(damage, _minDamage);
        _enemyHP = (_enemyHP - (int)damage);
        _hpUI.UpdateHP(_enemyHP);
        _playTheSEManager.PlayEnemyDamageSound();
        if (_enemyHP <= 0)
        {
            StartCoroutine(DeathProtocol(chargeTime));
        }
    }

    public virtual void FallDamage()
    {
        _enemyMove.EnemyState = EnemyState.fall;
        _enemyHP -= _enemyHP;
        _playTheSEManager.PlayDropSound();
        StartCoroutine(FallDeathProtocol());
    }
    private IEnumerator FallDeathProtocol()
    {
        ComboCounter counter = GameObject.FindWithTag("ComboCounter").GetComponent<ComboCounter>();
        counter.ComboPlus();
        yield return new WaitForSeconds(2);
        _playTheSEManager.PlayMoneyDropSound();
        _coinKeep.AdditionCoin();
        Instantiate(_deathObject, transform.position, Quaternion.identity);
        if (_playerCoinDrop != null)
        {
            _playerCoinDrop.CoinDrop(1);

        }
        Destroy(this.gameObject);
    }
    public virtual void SetExplosionDamgage(float chargeTime)
    {
        float damage = chargeTime * _explosionMultiplier;
        _enemyHP = (_enemyHP - (int)damage);
        _hpUI.UpdateHP(_enemyHP);
        if (_enemyHP <= 0)
        {
            _bombDeath = true;
            StartCoroutine(DeathProtocol(chargeTime));
        }
    }

    public virtual IEnumerator DeathProtocol(float chargeTime)
    {
        float timeLeftUntilDeath = chargeTime /_deathTimeMultiplier;
        _playTheSEManager.PlayEnemyDeathSound();
        yield return new WaitForSeconds(timeLeftUntilDeath);
        ComboCounter counter = GameObject.FindWithTag("ComboCounter").GetComponent<ComboCounter>();
        counter.ComboPlus();
        _playTheSEManager.PlayMoneyDropSound();
        _coinKeep.AdditionCoin();
        Instantiate(_deathObject,transform.position, Quaternion.identity);
        if(_playerCoinDrop != null)
        {
            _playerCoinDrop.CoinDrop(1);

        }
        Destroy(this.gameObject);
    }

    public virtual void ContactStoneMethod()
    {
        _playTheSEManager.PlayRoadKill();
        Instantiate(_deathObject, transform.position, Quaternion.identity);
        if (_playerCoinDrop != null)
        {
            _playerCoinDrop.CoinDrop(1);

        }
        _coinKeep.AdditionCoin();
        Destroy(this.gameObject);
    }
}
