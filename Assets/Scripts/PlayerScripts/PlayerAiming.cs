using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAiming : MonoBehaviour
{
    //右スティックの入力値を代入するための変数
    private Vector2 _rightStickInput;
    //ゲームパッドの変数
    private Gamepad _gamePad;
    [Header("プレイヤーのオブジェクト取得")]
    [SerializeField] private GameObject _playerObject = default;
    //Raycast、使わないけど必要
    private RaycastHit _rayHit;
    //rayを飛ばす距離
    private const float RAYDISTANCE = 5f;
    //方向を代入する変数
    private Vector3 _direction = default;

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
        Aiming(); //エイムのメソッド呼び出し
    }

    private void Aiming()
    {
        //右スティックの値を代入
        _rightStickInput = _gamePad.rightStick.ReadValue();
        if (_rightStickInput.sqrMagnitude > 0.01f) // ゼロチェック（小さい揺れ無視）
        {
            //右スティックのベクトルを角度に変換する
            float angle = Mathf.Atan2(_rightStickInput.y, _rightStickInput.x) * Mathf.Rad2Deg;
            //オイラー角をクオータニオンに変換する
            Quaternion rotation = Quaternion.Euler(0, 0, angle);
            //プレイヤーを回転させる
            _playerObject.transform.rotation = rotation;
            //方向変数に右スティックの入力値を正規化して代入
            _direction = new Vector3(_rightStickInput.x, _rightStickInput.y,0).normalized;
            //Rayを描くために現在のポジションを変数に代入
            Vector3 initPos = _playerObject.transform.position;
            if(Physics.Raycast(initPos, _direction, out RaycastHit hit, RAYDISTANCE))
            {
                Debug.DrawRay(initPos, _direction, Color.red);
            }
            else
            {
                Debug.DrawRay(initPos, _direction, Color.green);

            }

        }
    }
}
