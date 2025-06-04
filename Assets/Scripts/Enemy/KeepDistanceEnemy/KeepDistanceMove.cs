using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeepDistanceMove : EnemyMove
{
    //止まるときは次第に減速する感じで

    //距離を取った後、また一定距離離れるまで動かない
    private bool _isKeepDistance = true;
    [Header("また動き出せるまでの距離")]
    [SerializeField] private float _reStartDistance = 7;

    private float _stoppingTime = 0.0f; //止まってるときに銃弾を撃つため、止まってる時間を測る
    [Header("止まってる時に撃つための間隔")]
    [SerializeField] private float _timeUntilNextShot = 2.0f;
    [Header("弾を撃つスクリプト")]
    [SerializeField] private EnemyShotBullet _enemyShotBullet = default;

    [Header("銃弾のオブジェクト")]
    [SerializeField] private GameObject _bulletObject = default;


    private Vector2 _direction = default;
    public override void Moving()
    {
        //プレイヤーとの距離を計算する
        float distance = Vector2.Distance(_playerObject.transform.position, this.transform.position);
        if (_isKeepDistance)
        {
            if (distance > _keepDistance)//keepDistance以上であればプレイヤーの方に移動
            {
                //プレイヤーの座標から自分の座標を引くことで方向を取得
                _direction = (_playerObject.transform.position - transform.position).normalized;
                //移動方向に速度と時間を掛けて移動させる
                transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;
            }
            else
            {
                //距離のしきい値まで来たのでストップ
                _isKeepDistance = false; 
            }
        }
        else
        {
            _stoppingTime += Time.fixedDeltaTime;
            if(_stoppingTime >= _timeUntilNextShot)
            {
                GameObject bullet = Instantiate(_bulletObject, transform.position,Quaternion.identity);
                _stoppingTime = 0.0f;
            }
            //プレイヤーとの距離が一定以上離れたら再始動
            if(distance > _reStartDistance)
            {
                _isKeepDistance = true;
            }
        }
    }
}
