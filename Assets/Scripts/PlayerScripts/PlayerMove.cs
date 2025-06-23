using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [Header("プレイヤーの移動速度")]
    [SerializeField] private float _playerMoveSpeed = 0.3f;
    private Gamepad _gamePad;//コントローラー取得

    [Header("rigidBody取得")]
    [SerializeField] private Rigidbody2D _rigidbody = default;

    [SerializeField] private PlayerKnockBack _playerKnockBack = default;

    [SerializeField] private PlayerStateManager _playerStateManger = default;
    private void Start()
    {
        if(Gamepad.current == null)//コントローラーがない場合はリターン
        {
            return;
        }
        _gamePad = Gamepad.current;//現在のコントローラーを代入
    }

    private void FixedUpdate()
    {
        bool isStateFall = _playerStateManger.PlayerState == PlayerState.Fall;
        bool isStateKnockBack = _playerStateManger.PlayerState == PlayerState.KnockBack;
        bool isStateDamageKnockBack = _playerStateManger.PlayerState == PlayerState.DamageKnockBack;
        if (isStateFall || isStateKnockBack ||isStateDamageKnockBack)
        {
            return ; //落下中は操作不可能にするため早期リターン
        }
        Move();//移動のメソッド呼び出し
    }

    private void Move()
    {
        //左スティック取得
        Vector2 input = _gamePad.leftStick.ReadValue();
        //Vector3型に変換
        Vector3 moveDirection = new Vector3(input.x, input.y, 0f);
        ////ベロシティを移動方向*スピードで直接変更
        _rigidbody.velocity = moveDirection * _playerMoveSpeed;
        if(input.x !=0 || input.y != 0)
        {
            _playerKnockBack.IsInputLeftStick = true;
        }
    }
}
