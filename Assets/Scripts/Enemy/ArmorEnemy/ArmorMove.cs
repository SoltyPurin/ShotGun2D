using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ArmorState
{
    Stop,
    Rush
}
public class ArmorMove : EnemyMove
{
    [SerializeField, Header("方向変換するスクリプト")]
    private ArmorRotation _armorRotation = default;
    private ArmorState _initState = ArmorState.Stop;
    private float _stopTime = 0;
    [Header("プレイヤーの方を向くまでの時間")]
    [SerializeField] private float _changeRotationTime = 5;
    [SerializeField, Header("突進する時間")]
    private float _rushTime = 2;
    private float _initRushTime = 0;
    private void FixedUpdate()
    {
        switch (_initState)
        {
            case ArmorState.Stop:
                _stopTime += Time.fixedDeltaTime;
                if(_stopTime >= _changeRotationTime)
                {
                    //プレイヤーの座標から自分の座標を引くことで方向を取得
                    _direction = (_playerObject.transform.position - transform.position).normalized;
                    _armorRotation.ChangeRotate(_direction);
                    _stopTime = 0;
                    _initState = ArmorState.Rush;
                }
                break;

            case ArmorState.Rush:
                _cantMove = _enemyState == EnemyState.knockback || _enemyState == EnemyState.fall;
                if (_cantMove) //ノックバック中または落下中は移動しないようにする
                {
                    return;
                }
                Moving();
                break;
        }
    }

    public override void Moving()
    {
        //移動方向に速度と時間を掛けて移動させる
        transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;
        _initRushTime += Time.fixedDeltaTime;
        if(_initRushTime>= _rushTime)
        {
            _initRushTime = 0;
            _initState = ArmorState.Stop;
        }
    }
}
