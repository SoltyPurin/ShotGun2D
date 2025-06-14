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
    [Header("プレイヤーのオブジェクト登録")]
    [SerializeField] private GameObject _playerObject;
    [SerializeField,Header("ウルトのパーティクル登録")] 
    private ParticleSystem _genesis = default;
    [SerializeField, Header("マズルフラッシュ登録")]
    private GameObject _muzzleFlashObject = default;
    [SerializeField, Header("ウルトのマズルフラッシュ")]
    private GameObject _ultMuzzleFlash = default;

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

    //はじく理由付けが弱いのでそこらへんを考える

    private void Start()
    {
        _muzzleFlashObject.SetActive(false);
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
                bool canShooting = (isrightTriggerInput || Input.GetButton(FIREBUTTONNAME)) && !_isDecChargeTime;
                if (canShooting)
                {
                    _chargeTime += Time.deltaTime;//チャージ時間に加算
                                                  //チャージ時間は最大2秒なのでその中に収まるようにする
                    _chargeTime = Mathf.Clamp(_chargeTime, 0, 2);
                    _isCharge = true;//チャージしてる判定にする
                    _shape.FanShape(_playerAiming.Direction, _chargeTime);
                }
                //撃つボタンを離して、なおかつ現在チャージ中であれば実行
                else if (!canShooting && _isCharge)
                {
                    _isCharge = false;//チャージしてる判定を切る
                                      //ノックバックのスクリプトに現在向いてる方向を渡す
                    _knockBackScriput.SetDirection(_playerAiming.Direction, _chargeTime);
                    _fan.ShotgunHitCheck(_chargeTime);
                    _vibe.ViblationPortocol(_chargeTime);//レバブルの命令を実行
                    _muzzleFlashObject.SetActive(true);
                }
                break;

            case PlayerState.Ultimate:
                _shape.UltShape(_playerAiming.Direction);
                canShooting = (isrightTriggerInput || Input.GetButtonDown(FIREBUTTONNAME));

                if (canShooting && !_hasShotUltimate)
                {
                    _genesis.Play();
                    _ultMuzzleFlash.SetActive(true);
                    _hasShotUltimate = true;
                    //_vibe.StartCoroutine(_vibe.UltVibeProtocol());
                    //_ultShot.UltimateShotProtocol();
                    Debug.Log("コイン減少");
                    //_coinKeep.UseUltimate();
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
            _muzzleFlashObject.SetActive(false);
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
