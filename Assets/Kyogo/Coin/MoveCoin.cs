using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCoin : MonoBehaviour
{
    private float _xDirection = 0;
    private float _yDirection = 0;

    [SerializeField, Header("プラス方向への最大移動量")]
    private float _movePlusLimit = 10;

    [SerializeField,Header("マイナス方向への最大移動量")]
    private float _moveMinusLimit = -10;

    [SerializeField, Header("スピード減算に用いる値の最低値")]
    private float _speedDecMinLimit = 0.1f;

    [SerializeField, Header("スピード減算に用いる値の最大値")]
    private float _speedDecMaxLimit = 1.0f;

    private float _speedDecValue = 0;

    private void Start()
    {
        _xDirection = Random.Range(_moveMinusLimit, _movePlusLimit);
        _yDirection = Random.Range(_moveMinusLimit, _movePlusLimit);
        _speedDecValue = Random.Range(_speedDecMinLimit, _speedDecMaxLimit);
    }

    private void FixedUpdate()
    {
        Vector2 initDirection = transform.position;

        if(_xDirection >0 ||  _yDirection > 0)
        {
            initDirection.x += _xDirection;
            initDirection.y += _yDirection;
            transform.position = initDirection;

            _xDirection -= _speedDecValue;
            _yDirection -= _speedDecValue;
        }
    }
}
