using UnityEngine;

public class PlayerShot : MonoBehaviour
{
    [Header("スクリプト登録")]
    [SerializeField] private BulletPool _bulletPool = default;
    [SerializeField] private PlayerAiming _playerAiming = default;
    [SerializeField] private PlayerKnockBack _knockBackScriput = default;
    [SerializeField] private PlayerMove _playerMoveScript = default;
    [SerializeField] private ShootRange _fan = default;
    [SerializeField] private ShootShape _shape = default;
    [Header("プレイヤーのオブジェクト登録")]
    [SerializeField] private GameObject _playerObject;
    private float _chargeTime = 0.0f;//チャージしてる時間
    public float ChargeValue
    {
        get { return _chargeTime; }
    }
    private bool _isCharge = false;//チャージしてるかどうか
    private bool _isPlus = true;//銃弾の出る方向を変えるbool
    private const int ONESHOTBULLET = 10;//一回の射撃で出る銃弾の数
    private readonly string FIREBUTTONNAME = "Fire";//撃つボタンの名前

    //はじく理由付けが弱いのでそこらへんを考える

    private void Update()
    {
        //入力はUpdateで管理する
        //撃つボタンを押してるとき
        if (Input.GetButton(FIREBUTTONNAME))
        {
            _chargeTime += Time.deltaTime;//チャージ時間に加算
            //チャージ時間は最大2秒なのでその中に収まるようにする
            _chargeTime = Mathf.Clamp(_chargeTime, 0, 2);
            _isCharge = true;//チャージしてる判定にする
            _shape.FanShape(_playerAiming.Direction, _chargeTime);
        }
        //撃つボタンを離して、なおかつ現在チャージ中であれば実行
        else if(!Input.GetButton("Fire") && _isCharge)
        {
            Shot(_chargeTime);//撃つスクリプトにチャージ時間を渡す
            _isCharge = false;//チャージしてる判定を切る
            //ノックバックのスクリプトに現在向いてる方向を渡す
            _knockBackScriput.SetDirection(_playerAiming.Direction,_chargeTime);
            _fan.ShotgunHitCheck(_chargeTime);
        }
    }

    private void Shot(float chargeTime)
    {
        //一回の射撃で出る銃弾の量分forを回す
        for(int i = 0; i<=ONESHOTBULLET; i++)
        {
            //アクティブ化するメソッドに方向と現在地とチャージ時間と銃弾が飛ぶ方向のboolを渡す
            _bulletPool.ActiveBullet(_playerAiming.Direction, _playerObject.transform.position,chargeTime,_isPlus);
            _isPlus = !_isPlus;//飛ぶ方向を変えるboolを反対にする
        }
        Invoke("ChageTimeReset", 0.5f);
    }

    private void ChageTimeReset()
    {
        _chargeTime = 0;//チャージ時間をリセット
    }
}
