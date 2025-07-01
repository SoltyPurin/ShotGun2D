using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum ShootState
{
    CanShoot, //射撃可能
    OverHeat//オーバーヒート
}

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
    [SerializeField]private PlayerSEControlScript _seScript = default;
    [SerializeField, Header("オーバーヒートのスクリプト")]
    private OverHeat _overHeat = default;
    [Header("プレイヤーのオブジェクト登録")]
    [SerializeField] private GameObject _playerObject;

    [SerializeField, Header("マズルフラッシュのスクリプト登録")]
    private MuzzleFlash _muzzleFlashAnimation = default;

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
    public bool HasShotUltimate
    {
        get { return _hasShotUltimate; }
    }
    private bool _isPushShootButton = false; 
    public bool IsPushShotButton
    {
        get { return _isPushShootButton; }
    }

    private ShootState _shootState = ShootState.CanShoot;
    public ShootState ShootState
    {
        set { _shootState = value; } //オーバーヒートのスクリプトから変更
        get { return _shootState; } //SE再生のスクリプトから参照
    }

    //チャージ時間に乗算する値、ご褒美中はこの値が増加する
    private float _bonusMultiplier = 1.0f; 
    public float BonusMultiplier
    {
        get { return _bonusMultiplier; }
    }


    private void Update()
    {
        //落下中は早期リターンする
        if (_stateManager.PlayerState == PlayerState.Fall) return;
        //右トリガーから値を取得
        float rightTriggerValue = Gamepad.current.rightTrigger.ReadValue();
        //入力が0.9以上であれば実行判定に移す
        bool isrightTriggerInput = rightTriggerValue >= 0.9f;
        switch (_stateManager.PlayerState)
        {
            case PlayerState.Normal:
                //入力はUpdateで管理する
                //撃つボタンを押しており、チャージ減算中でなく、ステートが射撃可能な時に撃つ
                _isPushShootButton = (isrightTriggerInput || Input.GetButton(FIREBUTTONNAME)) && !_isDecChargeTime && _shootState == ShootState.CanShoot;
                if (_isPushShootButton)
                {
                    //チャージ時間に加算
                    _chargeTime += Time.deltaTime * _bonusMultiplier;
                    //チャージ時間は最大2秒なのでその中に収まるようにする
                    _chargeTime = Mathf.Clamp(_chargeTime, 0, 2);
                    //チャージしてる判定にする
                    _isCharge = true;
                    //当たり判定の計算メソッドを実行
                    _fan.CalcChargeAngle(_chargeTime);

                }
                //撃つボタンを離して、なおかつ現在チャージ中でなく落下中でなかったら解放可能
                else if (!_isPushShootButton && _isCharge && _stateManager.PlayerState != PlayerState.Fall)
                {
                    //オーバーヒートの値を加算するメソッド実行
                    _overHeat.ShotCountPlus();
                    //チャージしてる判定を切る
                    _isCharge = false;
                    //ノックバックのスクリプトに現在向いてる方向を渡す
                    _knockBackScriput.SetDirection(_playerAiming.Direction, _chargeTime);
                    //当たり判定上の敵にダメージを与えるメソッドを実行
                    _fan.ShotgunHitCheck(_chargeTime);
                    //レバブルにチャージ時間を渡して震えさせるメソッドを実行
                    _vibe.ViblationPortocol(_chargeTime);
                    //マズルフラッシュのアニメーション再生メソッドを実行
                    _muzzleFlashAnimation.PlayTheMuzzleFlash();
                    //銃弾(当たり判定無し)の表示
                    _bulletPool.ActiveBullet(_playerAiming.Direction, this.transform.position,_chargeTime);
                }
                break;

            case PlayerState.Ultimate:
                //ウルトの当たり判定を表示
                _shape.UltShape(_playerAiming.Direction);
                //撃つ判定を検知
                _isPushShootButton = (isrightTriggerInput || Input.GetButtonDown(FIREBUTTONNAME));
                //
                if (_isPushShootButton && !_hasShotUltimate)
                {
                    _hasShotUltimate = true;
                    StartCoroutine(UltProtocolWithDelay());
                    _muzzleFlashAnimation.PlayTheUltFlash();
                    _bulletPool.ActiveUltBullet(_playerAiming.Direction, this.transform.position);
                }

                break;

                case PlayerState.Fall:
                //落下中はなにもできない
                break;
        }
    }

    /// <summary>
    /// ウルトの判定メソッド及びレバブルメソッドを実行
    /// </summary>
    /// <returns>ウルトを撃ってる判定を解除、コイン減算メソッドを実行</returns>
    private IEnumerator UltProtocolWithDelay()
    {
        _vibe.StartCoroutine(_vibe.UltVibeProtocol());
        _ultShot.UltimateShotProtocol();
        yield return new WaitForSeconds(2.0f);
        _hasShotUltimate = false;
        _coinKeep.UseUltimate();

    }

    private void FixedUpdate()
    {
        if (_stateManager.PlayerState != PlayerState.Normal)
        {
            return; // ウルト中など、チャージを扱わないときは何もしない
        }
        //チャージ時間が0以上でチャージ中でない場合
        if (_chargeTime > 0 && !_isCharge)
        {
            ChargeTimeDecrease();
            _isDecChargeTime = true; //チャージ減算中のboolをtrueに
        }
        else
        {
            _isDecChargeTime = false;//チャージ減算終了
        }
    }
    /// <summary>
    /// 発射した後のチャージ時間減算、貯める時間よりも早く戻る
    /// </summary>
    private void ChargeTimeDecrease()
    {
        _chargeTime -= Time.fixedDeltaTime *1.5f;
    }

    /// <summary>
    /// コンボボーナスのチャージ時間短縮の乗算値を変更
    /// </summary>
    /// <param name="bonusValue">コンボスクリプトから渡されるご褒美の値</param>
    public void BonusSet(float bonusValue)
    {
        _bonusMultiplier = bonusValue;
    }

    /// <summary>
    /// チャージ時間の乗算値を元に戻す
    /// </summary>
    public void ResetBonusMultiplier()
    {
        _bonusMultiplier = 1.0f;
    }


}
