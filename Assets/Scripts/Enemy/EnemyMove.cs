using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState
{
    move,
    fall,
    avoidance,
    knockback
}

public class EnemyMove : MonoBehaviour
{
    //実装確定している敵：ゆっくり近づいてくる敵と弾を撃ってくる敵
    //みんな移動速度は遅め、弾を撃ってくる敵は、プレイヤーと一定の距離感を維持しようとする。

    //変数はインスペクターから書き換えるためあえて子オブジェクトでは記述しない

    protected GameObject _playerObject = default; //プレイヤーのオブジェクト用の変数
    protected private readonly string PLAYERTAGNAME = "Player";//プレイヤーのタグの名前の変数
    [SerializeField, Header("回避する時間")] private float _avoidanceTime = 3;
    private float _initAvoidanceTime = 0;
    [Header("移動速度")]
    [SerializeField]protected float _moveSpeed = 5;//移動速度
    [Header("プレイヤーと取る距離")]
    [SerializeField] protected float _keepDistance = 0;//プレイヤーと取る距離
    protected EnemyState _enemyState = EnemyState.move;
    public EnemyState EnemyState
    {
        set { _enemyState = value; }
    }

    private void Start()
    {
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);//プレイヤーのオブジェクトを探索して代入
    }

    private void FixedUpdate()
    {
        bool cantMove = _enemyState == EnemyState.knockback || _enemyState == EnemyState.fall;
        if (cantMove) //ノックバック中または落下中は移動しないようにする
        {
            return;
        }
        if (_enemyState == EnemyState.avoidance)
        {
            HoleAvoidance();
        }
        Moving();//移動のメソッド呼び出し
    }

    public virtual void Moving()
    {
        //プレイヤーの座標から自分の座標を引くことで方向を取得
        Vector2 direction = (_playerObject.transform.position - transform.position).normalized;
        //移動方向に速度と時間を掛けて移動させる
        transform.position += (Vector3)direction * _moveSpeed * Time.fixedDeltaTime;
    }
    public virtual void HoleAvoidance()
    {
        _initAvoidanceTime += Time.fixedDeltaTime;
        //プレイヤーの座標から自分の座標を引くことで方向を取得
        Vector2 direction = (_playerObject.transform.position - transform.position).normalized;
        Vector2 rightAvoidDir = new Vector2(direction.y, -direction.x); // 90度回転ベクトル
        transform.position += (Vector3)rightAvoidDir * _moveSpeed * Time.fixedDeltaTime;
        if(_initAvoidanceTime >= _avoidanceTime)
        {
            _enemyState = EnemyState.move;
            _initAvoidanceTime = 0;
        }
    }

}
