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

    private enum FrontBack
    {
        Front,
        Back
    }

    //回転軸をどうするか
    private enum Shaft
    {
        X,
        Y,
    }

    [SerializeField, Header("取得系")]
    private PlayerAiming _playerAiming = default;

    [SerializeField, Header("正面")]
    private GameObject _frontSprite = default;

    [SerializeField, Header("背面")]
    private GameObject _backSprite = default;

    private Direction _horizontalState = Direction.Right;

    private FrontBack _verticalState = FrontBack.Front;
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
        float verticalDirection = Mathf.Sign(_playerAiming.Direction.y);

        //エイム方向が現在と反対を向いた時のみスプライトを反転する。
        switch (_verticalState)
        {
            case FrontBack.Front:
                if (verticalDirection > 0)
                {
                    TurnFront();
                }
                
                break;
            case FrontBack.Back:
                if (verticalDirection < 0)
                {
                    TurnBack();
                }
                break;
        }
        switch (_horizontalState)
        {
            case Direction.Right:
                if (direction < 0)
                {
                    TurnFrontLeft();
                }
                break;
            case Direction.Left:
                if (direction > 0)
                {
                    TurnFrontRight();
                }
                break;
        }
    }

    private void TurnBack()
    {
        _frontSprite.SetActive(false);
        _backSprite.SetActive(true);
        _verticalState = FrontBack.Front;

    }

    private void TurnFront()
    {
        _frontSprite.SetActive(true);
        _backSprite.SetActive(false);
        _verticalState = FrontBack.Front;
    }

    /// <summary>
    /// 右を向く用のメソッド
    /// </summary>
    private void TurnFrontRight()
    {
        _frontSprite.transform.localRotation = Quaternion.Euler(_rotation);
        _horizontalState = Direction.Right;
    }

    /// <summary>
    /// 左を向く用のメソッド
    /// </summary>
    private void TurnFrontLeft()
    {
        _frontSprite.transform.localRotation = Quaternion.Euler(_rotationRe);
        _horizontalState = Direction.Left;
    }
}
