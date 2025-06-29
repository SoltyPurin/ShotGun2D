using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDamageKnockBack : MonoBehaviour
{
    private Vector2 _contactNormal = default;

    [Header("吹き飛ぶ力")]
    [SerializeField] private float _force = 2;

    [SerializeField, Header("盾持ちに突撃されたときの吹き飛び")]
    private float _armorRushForce = 5;

    [SerializeField, Header("ボスのミラーバレットが当たったときの吹き飛び")]
    private float _bossMirrorBulletForce = 3;
    [SerializeField, Header("ボスのミラーバレットプレハブ")]
    private GameObject _bossMirrorBullet;

    [SerializeField, Header("スクリプト取得")]
    private PlayerStateManager _playerState = default;
    [SerializeField] 
    private ControllerVibelation _viblration = default;
    [SerializeField]
    private CoinKeep _coinKeep = default;

    [SerializeField, Header("コライダー登録")]
    private CircleCollider2D _collider = default;
    [SerializeField, Header("ダメージエフェクト")]
    private DamageVignett _damageVignette = default;
    [SerializeField, Header("無敵時間")]
    private float _invincibleTime = 0.5f;

    private bool _isInvincible = false;
    private float _originForce = default;//吹き飛ぶ力を保存する

    private bool _isKnockBacking = false; //ノックバック中かを確認する

    private readonly string ENEMYBULLETTAGNAME = "EnemyBullet";//敵のタグの名前
    private readonly string FALLHOLETAGNAME = "Hole";

    private SEManager _seManager = default;

    private PlayerState _oldState = default;

    private void Start()
    {
        _seManager = GameObject.FindWithTag("SEManager").GetComponent<SEManager>();
        _originForce = _force;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Stone"))
        {
            return;
        }
        else if (collision.gameObject.CompareTag("Bomb"))
        {
            return;
        }
        else if (collision.gameObject.CompareTag(FALLHOLETAGNAME))
        {
            transform.SetParent(collision.gameObject.transform);
            StartCoroutine(DamagePerformance());
            transform.localPosition = new Vector3(0, 0, 0);
        }
        else if(collision.gameObject == _bossMirrorBullet)
        {
            print(_bossMirrorBulletForce);
            SetDirection(_contactNormal, _bossMirrorBulletForce, collision.gameObject);
            _viblration.ViblartionSettingLeftAndRight((Vector2)collision.gameObject.transform.position);
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag(ENEMYBULLETTAGNAME))
        {
            SetDirection(_contactNormal, _force, collision.gameObject);
            _viblration.ViblartionSettingLeftAndRight((Vector2)collision.gameObject.transform.position);
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("MediumArmor"))
        {
            _contactNormal = collision.contacts[0].normal;
            SetDirection(_contactNormal, _armorRushForce, collision.gameObject);
            _viblration.ViblartionSettingLeftAndRight((Vector2)collision.gameObject.transform.position);
        }
        else
        {
            _contactNormal = collision.contacts[0].normal;
            SetDirection(_contactNormal, _force, collision.gameObject);
            _viblration.ViblartionSettingLeftAndRight((Vector2)collision.gameObject.transform.position);
        }
    }

    private IEnumerator DamagePerformance()
    {
        _seManager.PlayMoneyDropSound();
        _seManager.PlayEnemyDamageSound();
        _damageVignette.Damage();
        yield return new WaitForSecondsRealtime(_invincibleTime);
        _isInvincible = false;
    }

    /// <summary>
    /// 爆発でノックバックするスクリプト
    /// </summary>
    /// <param name="direction">吹き飛ぶ方向</param>
    /// <param name="power">吹き飛ぶ力</param>
    public void SetDirection(Vector3 direction, float power, GameObject collision)
    {
        if (_isInvincible)
        {
            return;
        }
        _isInvincible = true;
        StartCoroutine(DamagePerformance());
        _coinKeep.ReduceCoin();
        //ノックバック中でなければ処理
        if (!_isKnockBacking)
        {
            _oldState = _playerState.PlayerState;
            _isKnockBacking = true;
            //チャージ時間の乗を求める
            float powValue = Mathf.Pow(power, 5f);
            //最低1からpowValueまでの間で線形補正を行い、チャージ値ごとの吹き飛ばしをなめらかに
            _force = Mathf.Lerp(3, powValue, 0.5f);
            _contactNormal = direction;
            _viblration.ViblartionSettingLeftAndRight((Vector2)collision.gameObject.transform.position);
            //見てる方向と反対方向に力を加える
            //吹っ飛びが遅いためフワフワに見える
        }
        else
        {
            _oldState = _playerState.PlayerState;
            _isKnockBacking = true;
            _force = 1;
            Vector2 randomOffset = Random.insideUnitCircle.normalized * 0.2f;
            Vector2 newDirection = ((Vector2)direction + randomOffset).normalized;
            _contactNormal = newDirection;
        }
    }


    public void Fall()
    {
        _force = 0;
    }

    public void ResetForce()
    {
        _force = 2f;
    }

    private void FixedUpdate()
    {
        if (_playerState.PlayerState == PlayerState.Fall)
        {
            return;
        }
            if (_isKnockBacking)
        {
            transform.position += (Vector3)_contactNormal * _force * Time.fixedDeltaTime;
            _playerState.DamageKnockBackState();
            _force -= 0.5f;
            if (_force <= 0 )
            {
                _force = _originForce;
                _isKnockBacking = false;
                if(_oldState == PlayerState.Ultimate)
                {
                    if (_coinKeep.UsefullCoin < _coinKeep.NeedUseUltimateCoin)
                    {
                        _playerState.NormalState();
                    }
                    else
                    {
                        _playerState.UltimateState();
                    }
                }
                else
                {
                    _playerState.NormalState();
                }
            }
        }
    }
}
