using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditor.Rendering.ShadowCascadeGUI;

public class BossHP : EnemyTakeDamage
{
    #region
    //[SerializeField, Header("その敵のHP")] protected int _enemyHP = 1000;
    public int BossHPVariable
    {
        get { return _enemyHP; }
    }
    private float _firstHP = default;
    private float _halfFirstHP = default;
    [Header("必殺技のダメージ")]
    [SerializeField] protected float _ultMultiplier = 1500;
    [SerializeField, Header("コライダー登録")]
    private CircleCollider2D _collider = default;
    [SerializeField, Header("落下のダメージ")]
    private int _fallDamage = 1000;
    [SerializeField, Header("岩にぶつかった時のダメージ")]
    private int _stoneDamage = 700;
    [SerializeField]
    private GameObject _deathEffects = default;
    [SerializeField]
    private GameObject _shadow = default;
    [SerializeField]
    private HitFlash _hitFlash = default;

    [SerializeField, Header("BossのState管理のスクリプト")]
    private BossStateManagement _stateManagement = default;
    [SerializeField]
    private Animator _bossAnimator = default;

    private bool _canFormChange = true;
    private GameObject[] _enemyObjects = default;
    private GameObject[] _enemyObjects2 = default;
    //protected CoinKeep _coinKeep = default;
    private readonly string PLAYERTAGNAME = "Player";

    private PlayBossDeadExplosion _deathExplosion = default;
    private GameObject _bossHPGage = default;
    private BossHPGageAnimeCon _hPGageAnimeCon = default;
    internal bool _secondForm = false;
    internal bool _isInvincible = true;
    private bool _isAnimeGot = false;
    private bool canDieState = false;



    #endregion

    private void Start()
    {
        _deathExplosion = GameObject.FindWithTag("ExplosionManager").GetComponent<PlayBossDeadExplosion>();
        Scene currentScene = SceneManager.GetActiveScene();
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);
        _coinKeep = _playerObject.GetComponent<SoulKeep>();
        GameObject seManager = GameObject.FindWithTag("SEManager");
        _playTheSEManager = seManager.GetComponent<SEManager>();
        _firstHP = _enemyHP;
        _halfFirstHP = _firstHP / 2;
    }

    private void FixedUpdate()
    {
        bool isHPhalf = (_halfFirstHP >= _enemyHP);
        bool isStopState = (_stateManagement._currentState == BossStateManagement.BossState.Stop);


        if (isHPhalf && !_secondForm && isStopState)
        {
            _secondForm = true;
        }

        if (!_isAnimeGot)
        {
            _bossHPGage = GameObject.FindGameObjectWithTag("BossHPGageUI");
            _hPGageAnimeCon = _bossHPGage.GetComponent<BossHPGageAnimeCon>();
            _isAnimeGot = true;
        }
        else
        {
            return;
        }


    }

    public override void SetMirrorDamage(float chargeTime)
    {
        float damage = chargeTime * _damageMultiplier;
        damage = Mathf.Max(damage, _minDamage);
        _enemyHP = (_enemyHP - (int)damage);
        _playTheSEManager.PlayEnemyDamageSound();
        if (_enemyHP <= 0)
        {
            StartCoroutine(DeathProtocol(chargeTime));
        }
    }
    public override void SetTakeDamege(float chargeTime, PlayerState state)
    {
        _damageAnimator.SetTrigger("Damage");
        _hitFlash.DoFlash();
        //_bossAnimator.SetTrigger("IsHit");
        if (!_isInvincible)
        {
            _hPGageAnimeCon.HitGageAnime();
            if (state == PlayerState.Ultimate)
            {
                float damage = _ultMultiplier;
                _enemyHP = (_enemyHP - (int)damage);

                if (_stateManagement._currentState != BossStateManagement.BossState.JumpAtack
            && _stateManagement._currentState != BossStateManagement.BossState.Punch)
                {
                    canDieState = true;
                }

                if (_enemyHP <= 0 && canDieState)
                {
                    DeadBossProcess();
                }
                //if (_enemyHP <= 0)
                //{
                //    DeactivateBoss();
                //    _collider.isTrigger = true;
                //    _deathEffects.SetActive(true);
                //    _shadow.SetActive(false);
                //    //StartCoroutine(DeathProtocol(chargeTime));
                //}
            }
            else
            {
                float damage = chargeTime * _damageMultiplier;
                damage = Mathf.Max(damage, _minDamage);
                _enemyHP = (_enemyHP - (int)damage);

                if (_stateManagement._currentState != BossStateManagement.BossState.JumpAtack
            && _stateManagement._currentState != BossStateManagement.BossState.Punch)
                {
                    canDieState = true;
                }

                if (_enemyHP <= 0 && canDieState)
                {
                    DeadBossProcess();
                }
                //if (_enemyHP <= 0)
                //{
                //    DeactivateBoss();
                //    _collider.isTrigger = true;
                //    _deathEffects.SetActive(true);
                //    _shadow.SetActive(false);
                //    //StartCoroutine(DeathProtocol(chargeTime));
                //}
            }
        }

    }

    public override void FallDamage()
    {
        _collider.isTrigger = true;
        _enemyMove.EnemyState = EnemyState.fall;
        _enemyHP -= _fallDamage;
        if (this.gameObject.activeInHierarchy)
        {
            _playTheSEManager.PlayDropSound();
            StartCoroutine(ReturnStage());
        }
    }

    private IEnumerator ReturnStage()
    {
        yield return new WaitForSeconds(2);
        _collider.isTrigger = false;
        _enemyMove.EnemyState = EnemyState.move;
    }

    public override void SetExplosionDamgage(float chargeTime)
    {
        float damage = _explosionMultiplier;
        _enemyHP = (_enemyHP - (int)damage);

        if (_stateManagement._currentState != BossStateManagement.BossState.JumpAtack
            && _stateManagement._currentState != BossStateManagement.BossState.Punch)
        {
            canDieState = true;
        }

        if (_enemyHP <= 0 && canDieState)
        {
            DeadBossProcess();
        }
        //if (_enemyHP <= 0)
        //{
        //    DeactivateBoss();
        //    _collider.isTrigger = true;
        //    _deathEffects.SetActive(true);
        //    _shadow.SetActive(false);
        //    //StartCoroutine(DeathProtocol(1));
        //}

    }


    public override IEnumerator DeathProtocol(float chargeTime)
    {
        float timeLeftUntilDeath = chargeTime / _deathTimeMultiplier;
        yield return new WaitForSeconds(timeLeftUntilDeath);
        _playTheSEManager.PlayBossDeathSound();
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
        _deathExplosion.Explosion(this.transform.position);
        Destroy(this.gameObject);

    }


    public override void ContactStoneMethod()
    {
        float damage = _stoneDamage;
        _enemyHP = (_enemyHP - (int)damage);
        _playTheSEManager.PlayRoadKill();

    }

    private void DeactivateBoss()
    {
        _stateManagement.enabled = false;
    }

    private void DeadBossProcess()
    {
        DeactivateBoss();
        _collider.isTrigger = true;
        _deathEffects.SetActive(true);
        _shadow.SetActive(false);
        //StartCoroutine(DeathProtocol(chargeTime));
    }
}
