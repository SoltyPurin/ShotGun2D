using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [Header("移動速度を下げるために小数点を乗算")]
    [SerializeField] private float _playerMoveSpeedMultipler = 0.3f;
    private Gamepad _gamePad;//コントローラーの変数

    private void Start()
    {
        if(Gamepad.current == null)//早期リターン
        {
            return;
        }
        _gamePad = Gamepad.current;//変数に代入
    }

    private void FixedUpdate()
    {
        Move();//移動メソッドを呼び出す
    }

    private void Move()
    {
        //左スティックの入力値を代入
        Vector2 input = _gamePad.leftStick.ReadValue();
        //移動方向に先ほどの入力値を代入
        Vector3 moveDirection = new Vector3(input.x, input.y, 0f);
        //移動方向に速度制限を乗算して時間を乗算する
        transform.position += moveDirection * _playerMoveSpeedMultipler * Time.fixedDeltaTime;
    }
}
