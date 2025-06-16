using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MoveState
{
    Approach,  // 近づく
    Stop,      // 攻撃
    Leave      // 離脱
}
public class KeepDistanceMove : EnemyMove
{
    private MoveState _initState = MoveState.Approach;
    //距離を取った後、また一定距離離れるまで動かない
    private bool _isKeepDistance = true;
    [Header("また動き出せるまでの距離")]
    [SerializeField] private float _reStartDistance = 7;

    [Header("どれくらい近づいたら離れるか")]
    [SerializeField] private float _leaveDistance = 3;

    [Header("どれくらい離れたら止まるか")]
    [SerializeField] private float _leaveStopDistance = 5;


    private float _stoppingTime = 0.0f; //止まってるときに銃弾を撃つため、止まってる時間を測る
    [Header("止まってる時に撃つための間隔")]
    [SerializeField] private float _timeUntilNextShot = 2.0f;

    [Header("銃弾のオブジェクト")]
    [SerializeField] private GameObject _bulletObject = default;

    private SEManager _seManager = default;

    private void Start()
    {
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);//プレイヤーのオブジェクトを探索して代入

        //最初にプレイヤーの方向を計算してみる
        _direction = (_playerObject.transform.position - transform.position).normalized;

        GameObject seManagerObject = GameObject.FindWithTag("SEManager");
        _seManager = seManagerObject.GetComponent<SEManager>();

    }
    public override void Moving()
    {
        float distance = Vector2.Distance(_playerObject.transform.position, this.transform.position);

        switch (_initState)
        {
            case MoveState.Approach:

                //プレイヤーの座標から自分の座標を引くことで方向を取得
                _direction = (_playerObject.transform.position - transform.position).normalized;
                //移動方向に速度と時間を掛けて移動させる
                transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;

                if (distance <= _keepDistance)
                {
                    _initState = MoveState.Stop;
                }
                    break;

            case MoveState.Stop:

                //止まってる時間を計測する
                _stoppingTime += Time.fixedDeltaTime;
                //止まってる時間がしきい値を超えたら弾を撃つ
                if (_stoppingTime >= _timeUntilNextShot)
                {
                    //銃弾を生成しつつGameObject型の変数に代入
                    GameObject bullet = Instantiate(_bulletObject, transform.position, Quaternion.identity);
                    //GameObject型の変数からスクリプトを取得する
                    EnemyShotBullet scriptOfBullet = bullet.GetComponent<EnemyShotBullet>();
                    //プレイヤーの座標から自分の座標を引くことで方向を取得
                    _direction = (_playerObject.transform.position - transform.position).normalized;
                    //さっき取ってきたスクリプトにdirectionの情報を渡してメソッドを実行
                    scriptOfBullet.DirectionSetting(_direction);
                    //射撃音再生
                    _seManager.PlayEnemyShotSound();
                    //止まってる時間をリセット
                    _stoppingTime = 0.0f;
                }

                //距離が追跡開始距離を上回ったとき追跡開始
                if (distance > _reStartDistance)
                {
                    _initState = MoveState.Approach;
                }

                //距離が離脱距離を下回ったときに離脱開始
                if(distance <= _leaveDistance)
                {
                    _initState = MoveState.Leave;
                }
                    break;

            case MoveState.Leave:

                _direction = (_playerObject.transform.position - transform.position).normalized * -1;
                transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;

                if (distance > _leaveStopDistance)
                {
                    _initState = MoveState.Stop;
                }

                break;
        }
        }
    }

//モブキャラはある程度動きの想像ができた方がいい
//モブキャラに2つのインプットをさせない
//近づいてくる時も離れるときも同じインプットにする
//モブ一体に対してそんなに考えさせるな
//楽にクリアできる所とうまくいかなくなる所をしっかりわける
//敵の動かし方もいくつかパターンを作っておいてそれをやっていくシステムとかでもいいかも？
//動きの種類をいくつか選べる基底クラスを作っておく
//そこは相談
//モブをあまり難しくしない
//序盤は学習させる
//王道的なプレイヤーのレベルを想定して通しのゲームを作る
//プロトタイプは分岐なしで作る。ただしレベルデザインには気を付ける
//こっちがこう遊んでほしいっていう形をやらせる
//分岐なしでもある程度広い範囲に通用するゲームデザインに


