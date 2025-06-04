using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeepDistanceMove : EnemyMove
{
    public override void Moving()
    {
        //プレイヤーとの距離を計算する
        float distance = Vector2.Distance(_playerObject.transform.position, this.transform.position);
        if(distance > _keepDistance)//keepDistance以上であればプレイヤーの方に移動
        {
            //プレイヤーの座標から自分の座標を引くことで方向を取得
            Vector2 direction = (_playerObject.transform.position - transform.position).normalized;
            //移動方向に速度と時間を掛けて移動させる
            transform.position += (Vector3)direction * _moveSpeed * Time.fixedDeltaTime;
        }
        else
        {
            return;
        }
    }
}
