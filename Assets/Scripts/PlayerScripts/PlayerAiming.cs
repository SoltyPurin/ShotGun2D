using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAiming : MonoBehaviour
{
    [SerializeField, Header("減算中かどうかを取得する")]
    private InputPlayerShot _inputShot = default;
    //右スティックの入力値を代入するための変数
    private Vector2 _rightStickInput;
    //ゲームパッドの変数
    private Gamepad _gamePad;
    [Header("プレイヤーのオブジェクト取得")]
    [SerializeField] private GameObject _playerObject = default;
    //方向を代入する変数
    private Vector3 _direction = default;
    [Header("撃ってないときの向いてる方向表示")]
    [SerializeField] private ShootShape _shape = default;
    private Vector3 _prevDirection = default;

    public Vector3 Direction
    {
        get { return _direction; } //directionを取得できるようにする
    }

    private void Awake()
    {
        //コントローラーが接続されてなければ早期リターン
        if(Gamepad.current == null || _playerObject == null) 
        {
            return;
        }
        _gamePad = Gamepad.current;//ゲームパッド型の変数に現在のコントローラーを代入
    }


    private void FixedUpdate()
    {
    }

    private void Update()
    {
        if (_inputShot.IsDecChargeTime)
        {
            return; //チャージ減算中はエイムがうごかないようにする
        }
        Aiming(); //エイムのメソッド呼び出し
        //反動がある間はエイムが動かないようにする

    }

    private void Aiming()
    {
        //右スティックの値を代入
        _rightStickInput = _gamePad.rightStick.ReadValue();
        if (_rightStickInput.sqrMagnitude > 0.04f) // ゼロチェック（小さい揺れ無視）
        {
            //右スティックのベクトルを角度に変換する
            float angle = Mathf.Atan2(_rightStickInput.y, _rightStickInput.x) * Mathf.Rad2Deg;
            //オイラー角をクオータニオンに変換する
            Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
            //Lerpで線形補正を行い滑らかに回転させる
            _playerObject.transform.rotation = Quaternion.Lerp(_playerObject.transform.rotation, targetRotation, 0.2f);
            //方向変数に右スティックの入力値を正規化して代入
            _direction = new Vector3(_rightStickInput.x, _rightStickInput.y,0).normalized;
            _prevDirection = _direction;
            _shape.NotShootTimeDirection = _direction;
        }
        else
        {
            _shape.NotShootTimeDirection = _prevDirection;
        }
    }
}
