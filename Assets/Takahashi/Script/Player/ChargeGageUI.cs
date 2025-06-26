using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChargeGageUI : MonoBehaviour
{
    private enum Direction
    {
        Right,
        Left,
    }
    private Direction _state = Direction.Right;

    [SerializeField, Header("変化するゲージの画像")]
    private Image _image = default;

    [SerializeField, Header("プレイヤースクリプト")]
    private InputPlayerShot _inputPlayerShot = default;
    [SerializeField]
    private PlayerAiming _playerAiming = default;

    [SerializeField, Header("アニメーション")]
    private Animator _animator = default;

    [SerializeField, Header("反転させたいオブジェクト")]
    private GameObject _gageObj = default;

    private Vector3 _pos;
    private Vector3 _minusPos;

    private void Start()
    {
        _pos = _gageObj.transform.localPosition;
        float _posX = -_pos.x;
        _minusPos = new Vector3(_posX, _pos.y, _pos.z);
    }

    private void FixedUpdate()
    {
        float direction = Mathf.Sign(_playerAiming.Direction.x);
        _image.fillAmount = Mathf.Clamp01(_inputPlayerShot.ChargeValue / 2f);
        if(_inputPlayerShot.ChargeValue >= 2)
        {
            _animator.SetBool("Max", true);
        }
        else
        {
            _animator.SetBool("Max", false);
        }

        switch (_state)
        {
            case Direction.Right:
                if (direction < 0)
                {
                    Left();
                }
                break;
            case Direction.Left:
                if (direction > 0)
                {
                    Right();
                }
                break;
        }
    }

    private void Left()
    {
        _gageObj.transform.localPosition = _minusPos;
        _state = Direction.Left;
    }

    private void Right()
    {
        _gageObj.transform.localPosition = _pos;
        _state = Direction.Right;
    }
}
