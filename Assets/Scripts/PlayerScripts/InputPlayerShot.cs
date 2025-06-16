using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputPlayerShot : MonoBehaviour
{
    [Header("スクリプト登録")]
    [SerializeField] private PlayerAiming _playerAiming = default;
    [SerializeField] private PlayerKnockBack _knockBackScriput = default;
    [SerializeField] private PlayerMove _playerMoveScript = default;
    [SerializeField] private ShootRange _fan = default;
    [SerializeField] private ShootShape _shape = default;
    [SerializeField] private ControllerVibelation _vibe = default;
    [SerializeField] private UltimateShot _ultShot = default;
    [SerializeField] private CoinKeep _coinKeep = default;
    [SerializeField] private PlayerStateManager _stateManager = default;
    [SerializeField] private BulletPool _bulletPool = default;
    [Header("プレイヤーのオブジェクト登録")]
    [SerializeField] private GameObject _playerObject;

    [SerializeField, Header("マズルフラッシュのスクリプト登録")]
    private MuzzleFlash _muzzleFlashAnimation = default;
    [SerializeField, Header("ウルトのマズルフラッシュ")]
    private GameObject _ultMuzzleFlash = default;
    [SerializeField,Header("弾の軌跡描写スクリプト")]
    private BulletShape _bulletShape = default;

    private float _chargeTime = 0.0f;//チャージしてる時間
    public float ChargeValue
    {
        get { return _chargeTime; }
    }
    private bool _isCharge = false;//チャージしてるかどうか
    private bool _isDecChargeTime = false; //チャージを減算中かどうか
    public bool IsDecCharge
    {
        get { return _isDecChargeTime; }
    }
    private readonly string FIREBUTTONNAME = "Fire";//撃つボタンの名前
    private bool _hasShotUltimate = false; //ウルトを発動可能か
    private bool _isPushShootButton = false; 
    public bool IsPushShootButton
    {
        get { return _isPushShootButton; }
    }
    private bool _isPlus = false;

    //はじく理由付けが弱いのでそこらへんを考える

    private void Start()
    {
        _ultMuzzleFlash.SetActive(false);
    }
    private void Update()
    {
        float rightTriggerValue = Gamepad.current.rightTrigger.ReadValue();
        bool isrightTriggerInput = rightTriggerValue >= 0.9f;
        switch (_stateManager.PlayerState)
        {
            case PlayerState.Normal:
                //入力はUpdateで管理する
                //撃つボタンを押してるとき
                _isPushShootButton = (isrightTriggerInput || Input.GetButton(FIREBUTTONNAME)) && !_isDecChargeTime;
                if (_isPushShootButton)
                {
                    _chargeTime += Time.deltaTime;//チャージ時間に加算
                                                  //チャージ時間は最大2秒なのでその中に収まるようにする
                    _chargeTime = Mathf.Clamp(_chargeTime, 0, 2);
                    _isCharge = true;//チャージしてる判定にする
                    _shape.FanShape(_playerAiming.Direction, _chargeTime);
                }
                //撃つボタンを離して、なおかつ現在チャージ中であれば実行
                else if (!_isPushShootButton && _isCharge)
                {
                    _isCharge = false;//チャージしてる判定を切る
                                      //ノックバックのスクリプトに現在向いてる方向を渡す
                    _knockBackScriput.SetDirection(_playerAiming.Direction, _chargeTime);
                    _fan.ShotgunHitCheck(_chargeTime);
                    _vibe.ViblationPortocol(_chargeTime);//レバブルの命令を実行
                    _muzzleFlashAnimation.PlayTheMuzzleFlash();
                    _bulletShape.BulletShapeMethod(_playerAiming.Direction, _chargeTime);
                    _bulletPool.ActiveBullet(_playerAiming.Direction, this.transform.position,_chargeTime);
                }
                break;

            case PlayerState.Ultimate:
                _shape.UltShape(_playerAiming.Direction);
                _isPushShootButton = (isrightTriggerInput || Input.GetButtonDown(FIREBUTTONNAME));

                if (_isPushShootButton && !_hasShotUltimate)
                {
                    _ultMuzzleFlash.SetActive(true);
                    _hasShotUltimate = true;
                    StartCoroutine(UltProtocolWithDelay());
                }

                // 入力を離したらリセットして再発動を可能に
                if (!isrightTriggerInput && !Input.GetButton(FIREBUTTONNAME))
                {
                    _hasShotUltimate = false;
                }
                break;

                case PlayerState.Fall:
                break;
        }
    }

    private IEnumerator UltProtocolWithDelay()
    {
        _vibe.StartCoroutine(_vibe.UltVibeProtocol());
        _ultShot.UltimateShotProtocol();
        yield return new WaitForSeconds(2.0f);
        _ultMuzzleFlash.SetActive(false);
        Debug.Log("コイン減少");
        _coinKeep.UseUltimate();

    }

    private void FixedUpdate()
    {
        if (_stateManager.PlayerState != PlayerState.Normal)
        {
            return; // ウルト中など、チャージを扱わないときは何もしない
        }
        if (_chargeTime >= 0 && !_isCharge)
        {
            ChargeTimeDecrease();
            _isDecChargeTime = true; //チャージ減算中のboolをtrueに
        }
        else
        {
            _isDecChargeTime = false;//チャージ減算終了
        }
    }

    private void ChargeTimeDecrease()
    {
        //チャージタイムを貯めるより早く減算する
        _chargeTime -= Time.fixedDeltaTime * 1.5f;
    }
}
