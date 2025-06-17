using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTakeDamage : MonoBehaviour
{
    [SerializeField, Header("���̓G��HP")] protected int _enemyHP = 1000;
    [Header("�`���[�W���Ԃɏ�Z���鐔�l")]
    [SerializeField] protected int _damageMultiplier = 499;
    [Header("�m�[�`���[�W�ł��^������Œ�_���[�W")]
    [SerializeField] protected int _minDamage = 200;
    [Header("�����ɏ�Z����l")]
    [SerializeField] protected int _explosionMultiplier = 1000;
    [Header("���ʂ܂ł̎��Ԃ𒲐�����l")]
    [SerializeField] protected float _deathTimeMultiplier = 2.5f;
    [SerializeField, Header("�X�e�[�g�؂�ւ��̂��߂̃X�N���v�g")]
    private EnemyMove _enemyMove = default;
    [SerializeField, Header("HP�̃L�����o�X�̃X�N���v�g��o�^")]
    protected EnemyDamageUI _hpUI = default;

    private GameObject _playerObject = default;
    protected CoinKeep _coinKeep = default;
    private readonly string PLAYERTAGNAME = "Player";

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
            _bombDeath = true;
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
