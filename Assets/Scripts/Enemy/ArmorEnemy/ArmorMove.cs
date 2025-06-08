using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmorMove : EnemyMove
{
    [Header("プレイヤーの方を向くまでの時間")]
    [SerializeField] private float _changeRotationTime = 5;
    private float _initRotateTime = 0; //その方向のまま経過した時間
    public override void Moving()
    {
        _initRotateTime += Time.fixedDeltaTime;
        Vector2 direction = (_playerObject.transform.position - transform.position).normalized;
        if (_initRotateTime >= _changeRotationTime)
        {
            //プレイヤーの座標から自分の座標を引くことで方向を取得
            float angle = Mathf.Atan2(direction.y, direction.x) *Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle-90);
            _initRotateTime = 0;
        }
        //移動方向に速度と時間を掛けて移動させる
        transform.position += (Vector3)direction * _moveSpeed * Time.fixedDeltaTime;
    }
}
