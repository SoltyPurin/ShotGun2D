using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    //実装確定している敵：ゆっくり近づいてくる敵と弾を撃ってくる敵
    //みんな移動速度は遅め、弾を撃ってくる敵は、プレイヤーと一定の距離感を維持しようとする。

    private GameObject _playerObject = default;
    private readonly string PLAYERTAGNAME = "Player";

    private void Start()
    {
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);
    }

    private void FixedUpdate()
    {
        Moving();
    }

    private void Moving()
    {
        //移動処理を書く
    }
}
