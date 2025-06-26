using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ArmorState
{
    Stop,
    Rush,
    Rotate
}
public class ArmorMove : EnemyMove
{
    [SerializeField, Header("方向変換するスクリプト")]
    private ArmorRotation _armorRotation = default;
    private ArmorState _initState = ArmorState.Stop;
    [Header("突進後の後隙")]
    [SerializeField] private float _recoveryTime = 5;
    [SerializeField, Header("突進する時間")]
    private float _rushTime = 2;
    [SerializeField, Header("突撃するまでの待機時間")]
    private float _waitLimitTime = 5;
    //突撃の経過時間
    private float _initRushTime = 0;
    //回転の経過時間
    private float _initWaitTime = 0;
    //後隙の経過時間
    private float _stopTime = 0;

    private void FixedUpdate()
    {
        switch (_initState)
        {
            case ArmorState.Stop:
                _stopTime += Time.fixedDeltaTime;
                if(_stopTime>= _recoveryTime)
                {
                    _initState = ArmorState.Rotate;
                    _stopTime = 0;
                }
                break;
            case ArmorState.Rotate:
                _initWaitTime += Time.fixedDeltaTime;
                    //プレイヤーの座標から自分の座標を引くことで方向を取得
                    _direction = (_playerObject.transform.position - transform.position).normalized;
                    _armorRotation.ChangeRotate(_direction);
                if(_initWaitTime>= _waitLimitTime)
                {
                    _initState = ArmorState.Rush;
                    _initWaitTime = 0;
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
