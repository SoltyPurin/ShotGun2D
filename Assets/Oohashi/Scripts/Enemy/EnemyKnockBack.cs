using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyKnockBack : MonoBehaviour
{
    [SerializeField] protected EnemyMove _enemyMove = default;
    protected bool _canKnockBack = false;
    public bool CanKnockBack
    {
        get { return _canKnockBack; }
    }
    protected float _powValue = default;
    protected float _force = default;
    [SerializeField, Header("吹っ飛ばしの最低値")]
    private float _minForce = 20;
    [SerializeField, Header("吹っ飛ばしの乗算値")]
    private float _forceMultiplier = 5;
    protected Vector2 _blowAwayDirection = default;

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

    private void FixedUpdate()
    {
        if (!_canKnockBack)
        {
            return;
        }
        KnockBackMethod();
    }

    public virtual void Fall()
    {
        _force = 0;
    }

    public virtual void KnockBackMethod()
    {
        if(_enemyMove.EnemyState != EnemyState.fall)
        {
            if (_force >= 0)
            {
                _force -= 0.5f;
                _enemyMove.EnemyState = EnemyState.knockback;
            }
            else
            {
                    _canKnockBack = false;
                    _enemyMove.EnemyState = EnemyState.move;
            }
        }
        else
        {
            _force=0;

        }
        transform.position += (Vector3)_blowAwayDirection * _force * Time.fixedDeltaTime;

    }
}
