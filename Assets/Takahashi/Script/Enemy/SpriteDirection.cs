using UnityEngine;

/// <summary>
/// プレイヤースプライトを、右スティックの入力によって変更する用のクラス
/// </summary>
public class SpriteDirection : MonoBehaviour
{
    //右向きか、左向きかを保存するenum
    private enum Direction
    {
        Right,
        Left,
    }

    //回転軸をどうするか
    private enum Shaft
    {
        X,
        Y,
    }

    [SerializeField, Header("取得系")]
    private PlayerAiming _playerAiming = default;

    [SerializeField, Header("反転させたいオブジェクト")]
    private GameObject _sprite = default;

    private Direction _state = Direction.Right;
    [SerializeField]
    private Shaft _shaft = Shaft.Y;

    private Vector3 _rotation = Vector3.zero;
    private Vector3 _rotationRe = Vector3.zero;
    void Start()
    {
        //回転軸の変更
        switch (_shaft)
        {
            case Shaft.X:
                _rotationRe = new Vector3(180f, 0f, 0f);
                break;
            case Shaft.Y:
                _rotationRe = new Vector3(0, 180f, 0f);
                break;
        }
    }

    private void FixedUpdate()
    {
        //エイム方向を取得
        float direction = Mathf.Sign(_playerAiming.Direction.x);

        //エイム方向が現在と反対を向いた時のみスプライトを反転する。
        switch (_state)
        {
            case Direction.Right:
                if(direction < 0)
                {
                    TurnLeft();
                }
                break;
            case Direction.Left:
                if(direction > 0)
                {
                    TurnRight();
                }
                break;
        }
    }

    /// <summary>
    /// 右を向く用のメソッド
    /// </summary>
    private void TurnRight()
    {
        _sprite.transform.localRotation = Quaternion.Euler(_rotation);
        _state = Direction.Right;
    }

    /// <summary>
    /// 左を向く用のメソッド
    /// </summary>
    private void TurnLeft()
    {
        _sprite.transform.localRotation = Quaternion.Euler(_rotationRe);
        _state = Direction.Left;
    }
}
