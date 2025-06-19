using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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
    private EnemyMove _enemyMove = default;
    [SerializeField, Header("HPを表示するUI")]
    protected EnemyDamageUI _hpUI = default;
    [SerializeField,Header("ダメージを表示するテキストのゲームオブジェクト")]
    protected GameObject _damageTextObject = default;
    [SerializeField,Header("ダメージ表記用UI")]
    protected Text _damageText = default;
    [SerializeField, Header("アニメーションのオブジェクト")]
    private GameObject _deathObject = default;

    protected GameObject _playerObject = default;
    protected CoinKeep _coinKeep = default;
    private readonly string PLAYERTAGNAME = "Player";
    private SEManager _playeTheSEManager = default;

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
        _damageTextObject.SetActive(false);
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);
        _coinKeep = _playerObject.GetComponent<CoinKeep>();
        GameObject seManager = GameObject.FindWithTag("SEManager");
        _playeTheSEManager = seManager.GetComponent<SEManager>();
        if(_hpUI != null)
        {
            _hpUI.Initialize(_enemyHP);
        }
    }
    public virtual void SetTakeDamege(float chargeTime,PlayerState state)
    {
        _damageTextObject.SetActive(true);
        if (state == PlayerState.Ultimate)
        {
            _hpUI.UpdateHP(0);
            _damageText.text = _enemyHP.ToString("F0");
            float delayInSeconds = 1.0f;
            float fakeCharge = delayInSeconds * _deathTimeMultiplier;
            StartCoroutine(DeathProtocol(fakeCharge));
        }
        else
        {
            float damage = chargeTime * _damageMultiplier;
            damage = Mathf.Max(damage, _minDamage);
            _enemyHP = (_enemyHP - (int)damage);
            _damageText.text = damage.ToString("F0");
            _hpUI.UpdateHP(_enemyHP);
            _playeTheSEManager.PlayEnemyDamageSound();
            if (_enemyHP <= 0)
            {
                StartCoroutine(DeathProtocol(chargeTime));
            }
        }
        StartCoroutine(DeActiveDamageText());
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
        _playeTheSEManager.PlayDropSound();
        yield return new WaitForSeconds(2);
        Destroy(this.gameObject);
    }
    public virtual void SetExplosionDamgage(float chargeTime)
    {
        _damageTextObject.SetActive(true);
        float damage = chargeTime * _explosionMultiplier;
        _enemyHP = (_enemyHP - (int)damage);
        _damageText.text = damage.ToString("F0");
        _hpUI.UpdateHP(_enemyHP);
        if (_enemyHP <= 0)
        {
            _bombDeath = true;
            StartCoroutine(DeathProtocol(chargeTime));
        }
        StartCoroutine(DeActiveDamageText());
    }

    public virtual IEnumerator DeathProtocol(float chargeTime)
    {
        float timeLeftUntilDeath = chargeTime /_deathTimeMultiplier;
        _playeTheSEManager.PlayEnemyDeathSound();
        yield return new WaitForSeconds(timeLeftUntilDeath);
        _playeTheSEManager.PlayRoadKill();
        _playeTheSEManager.PlayMoneyDropSound();
        _coinKeep.AdditionCoin();
        Instantiate(_deathObject,transform.position, Quaternion.identity);
        Destroy(this.gameObject);
    }

    public void ContactStoneDeath()
    {
        _playeTheSEManager.PlayRoadKill();
        _damageText.text = _enemyHP.ToString("F0");
        StartCoroutine(DeActiveDamageText());
        Instantiate(_deathObject, transform.position, Quaternion.identity);
        _coinKeep.AdditionCoin();
        Destroy(this.gameObject);
    }

    protected IEnumerator DeActiveDamageText()
    {
        yield return new WaitForSeconds(1);
        _damageTextObject.SetActive(false);
    }
}
