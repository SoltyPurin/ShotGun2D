using UnityEngine;

public class EnemyKnockBack : MonoBehaviour
{
    [SerializeField,Header("敵の移動スクリプト")]
    protected EnemyMove _enemyMove = default;
    //吹き飛び可能か
    protected bool _canKnockBack = false;
    public bool CanKnockBack
    {
        get { return _canKnockBack; }
    }
    //Powした値を保存
    protected float _powValue = default;
    //実際に吹き飛ぶ力
    protected float _force = default;
    [SerializeField, Header("吹っ飛ばしの最低値")]
    private float _minForce = 20;
    [SerializeField, Header("吹っ飛ばしの乗算値")]
    private float _forceMultiplier = 5;
    [SerializeField, Header("減速する値")]
    protected float _decelerationValue = 0.5f;
    //吹き飛ぶ方向
    protected Vector2 _blowAwayDirection = default;

    /// <summary>
    /// 吹き飛ぶ方向と加える力を設定するメソッド
    /// </summary>
    /// <param name="playerPos">プレイヤーの座標</param>
    /// <param name="chargeTime">チャージ時間</param>
    public virtual void SetDirectionAndForce(Vector2 playerPos,float chargeTime)
    {
        _blowAwayDirection = ((playerPos - (Vector2)this.transform.position) * -1).normalized;
        //チャージ時間の乗を求める
        _powValue = Mathf.Pow(chargeTime, _forceMultiplier);
        //最低6からpowValueまでの間で線形補正を行い、チャージ値ごとの吹き飛ばしをなめらかに
        _force = Mathf.Lerp(_minForce, _powValue, 0.5f);
        //敵のノックバックは初速最速で瞬間的に最高速度から抵抗に負けて減速するみたいなシステムにする
        //長距離飛ぶわけではないけど沢山飛ぶわけではない
        //3つプレイヤーに気づかせることでプレイヤーは面白いと感じる
        //最後まで気づかれないのは絶対ダメ
        _canKnockBack = true;
    }

    public void SetWarpDirection(Vector2 direction)
    {
        _blowAwayDirection = direction;
    }

    private void FixedUpdate()
    {
        //ノックバック中だったら処理しない
        if (!_canKnockBack)
        {
            return;
        }
        KnockBackMethod();
    }
    /// <summary>
    /// 落下したときに力をゼロにして落とし穴を超えないようにする
    /// </summary>
    public virtual void Fall()
    {
        _force = 0;
    }

    public void CollisionWall()
    {
        _force = 0;

    }

    /// <summary>
    /// ノックバックするメソッド
    /// </summary>
    public virtual void KnockBackMethod()
    {
        //落下中でなければ実行
        if(_enemyMove.EnemyState != EnemyState.fall)
        {
            //力が0以上だったら減速
            if (_force >= 0)
            {
                //吹き飛び力から減算
                _force -= _decelerationValue;
                //ノックバックのステートを継続
                _enemyMove.EnemyState = EnemyState.knockback;
            }
            else
            {
                //ノックバックのフラグをノックバックしてない判定にする
                    _canKnockBack = false;
                //現在のステートを移動ステートに切り替える
                    _enemyMove.EnemyState = EnemyState.move;
            }
        }
        else
        {
            //落下中だったらforceを0にする
            _force=0;

        }
        //実際に吹き飛ばす
        transform.position += (Vector3)_blowAwayDirection * _force * Time.fixedDeltaTime;

    }
}
