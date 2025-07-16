using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState
{
    move,
    fall,
    knockback,
    roadKill,
    Wait
}

public class EnemyMove : MonoBehaviour
{
    //実装確定している敵：ゆっくり近づいてくる敵と弾を撃ってくる敵
    //みんな移動速度は遅め、弾を撃ってくる敵は、プレイヤーと一定の距離感を維持しようとする。

    //変数はインスペクターから書き換えるためあえて子オブジェクトでは記述しない

    protected GameObject _playerObject = default; //プレイヤーのオブジェクト用の変数
    protected  readonly string PLAYERTAGNAME = "Player";//プレイヤーのタグの名前の変数
    //プレイヤー座標を入れるTransform
    protected Transform _target = default;
    protected NavMesh2DAgent _agent; //NavMeshAgent2Dを使用するための変数
    private PlayerStateManager _playerStateManager;
    [SerializeField, Header("盾持ち以外では変更しても意味ない")]
    protected float _moveSpeed = 5;//移動速度
    [SerializeField, Header("プレイヤーと取る距離、ロックオン以外が変えても意味ない")]
    protected float _keepDistance = 0;//プレイヤーと取る距離
    //移動不可能のフラグ
    protected bool _cantMove = false;
    //現在のステート
    protected EnemyState _enemyState = EnemyState.move;
    public EnemyState EnemyState
    {
        get { return _enemyState; }
        set { _enemyState = value; }//主にEnemyTakeDamageを継承したスクリプト達から書き換えてる
    }
    //向かう方向
    protected Vector2 _direction = default;

    public virtual void Start()
    {
        //プレイヤーのオブジェクトを探索して代入
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);
        _playerStateManager = _playerObject.GetComponent<PlayerStateManager>();
        _target = _playerObject.transform;
        print("test"+_target.name);//テスト用清水
        print("test2");
        _agent = GetComponent<NavMesh2DAgent>(); //agentにNavMeshAgent2Dを取得
    }

    public void RoadKill()
    {
        _enemyState = EnemyState.roadKill;
    }
    private void FixedUpdate()
    {
        Debug.Log(this.gameObject.name + "のステートは" + _enemyState);
        _cantMove = _enemyState == EnemyState.knockback || _enemyState == EnemyState.fall;
        if (_cantMove) //ノックバック中または落下中は移動しないようにする
        {
            return;
        }
        //プレイヤーが落下中はつられて落ちないように早期リターン
        if(_playerStateManager.PlayerState == PlayerState.Fall)
        {
            return;
        }
        Moving();//移動のメソッド呼び出し
    }

    public virtual void Moving()
    {
        if(_target == null)
        {
            return;
        }
        _agent.destination = _target.position; //agentの目的地をtargetの座標にする
        Debug.Log(_target.name);
        ////プレイヤーの座標から自分の座標を引くことで方向を取得
        //_direction = (_playerObject.transform.position - transform.position).normalized;
        ////移動方向に速度と時間を掛けて移動させる
        //transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;
    }
}
