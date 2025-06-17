using System.Runtime.CompilerServices;
using UnityEngine;

public class SpriteDirection : MonoBehaviour
{
    private enum Direction
    {
        Right,
        Left,
    }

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
        if(_playerAiming == null)
        {
            Debug.LogError("PlayerAimingが取得されていません");
        }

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
        float direction = Mathf.Sign(_playerAiming.Direction.x);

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

    private void TurnRight()
    {
        Debug.Log("右向いた");
        _sprite.transform.localRotation = Quaternion.Euler(_rotation);
        _state = Direction.Right;
    }

    private void TurnLeft()
    {
        Debug.Log("左向いた");
        _sprite.transform.localRotation = Quaternion.Euler(_rotationRe);
        _state = Direction.Left;
    }
}
