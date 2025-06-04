using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    //実装確定している敵：ゆっくり近づいてくる敵と弾を撃ってくる敵
    //みんな移動速度は遅め、弾を撃ってくる敵は、プレイヤーと一定の距離感を維持しようとする。

    private GameObject _playerObject = default; //プレイヤーのオブジェクト用の変数
    private readonly string PLAYERTAGNAME = "Player";//プレイヤーのタグの名前の変数

    [SerializeField]protected float _moveSpeed = 5;//移動速度

    [SerializeField] protected float _knockBackValue = 1;//吹き飛ぶ値
    public float KnockBackValue
    {
        get { return _knockBackValue; }//ノックバック値を参照できるようにする
    }

    private void Start()
    {
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);//プレイヤーのオブジェクトを探索して代入
    }

    private void FixedUpdate()
    {
        Moving();//移動のメソッド呼び出し
    }

    private void Moving()
    {
        //プレイヤーの座標から自分の座標を引くことで方向を取得
        Vector2 direction = (_playerObject.transform.position - transform.position).normalized;
        //移動方向に速度と時間を掛けて移動させる
        transform.position += (Vector3)direction * _moveSpeed * Time.fixedDeltaTime;
    }
}
