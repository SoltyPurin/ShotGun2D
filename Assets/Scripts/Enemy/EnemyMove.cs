using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState
{
    move,
    fall,
    knockback
}

public class EnemyMove : MonoBehaviour
{
    //実装確定している敵：ゆっくり近づいてくる敵と弾を撃ってくる敵
    //みんな移動速度は遅め、弾を撃ってくる敵は、プレイヤーと一定の距離感を維持しようとする。

    //変数はインスペクターから書き換えるためあえて子オブジェクトでは記述しない

    protected GameObject _playerObject = default; //プレイヤーのオブジェクト用の変数
    protected  readonly string PLAYERTAGNAME = "Player";//プレイヤーのタグの名前の変数
    private PlayerStateManager _playerStateManager;
    [Header("移動速度")]
    [SerializeField]protected float _moveSpeed = 5;//移動速度
    [Header("プレイヤーと取る距離")]
    [SerializeField] protected float _keepDistance = 0;//プレイヤーと取る距離
    protected bool _cantMove = false;
    protected EnemyState _enemyState = EnemyState.move;
    protected Vector2 _direction = default;
    public Vector2 Direction
    {
        get { return _direction; }
    }
    public EnemyState EnemyState
    {
        get { return _enemyState; }
        set { _enemyState = value; }
    }

    public virtual void Start()
    {
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);//プレイヤーのオブジェクトを探索して代入
        _playerStateManager = _playerObject.GetComponent<PlayerStateManager>();
    }

    private void FixedUpdate()
    {
        _cantMove = _enemyState == EnemyState.knockback || _enemyState == EnemyState.fall;
        if (_cantMove) //ノックバック中または落下中は移動しないようにする
        {
            return;
        }
        if(_playerStateManager.PlayerState == PlayerState.Fall)
        {
            return;
        }
        Moving();//移動のメソッド呼び出し
    }

    public virtual void Moving()
    {
        //プレイヤーの座標から自分の座標を引くことで方向を取得
        _direction = (_playerObject.transform.position - transform.position).normalized;
        //移動方向に速度と時間を掛けて移動させる
        transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;
    }
}
