using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossKnockBack : EnemyKnockBack
{
    [SerializeField, Header("ボスの現在のステートを取得するためのスクリプト")]
    private BossMove _firstBossMove = default;
    [SerializeField] private SecondBossMove _secondBossMove = default;
    public override void SetDirectionAndForce(Vector2 playerPos, float chargeTime)
    {
        bool cantKnockBack = _firstBossMove.CurrentState == BossMove.BossState.JumpAtack || _secondBossMove.CurrentState == BossMove.BossState.JumpAtack;
        if (cantKnockBack)
        {
            Debug.Log("ジャンプ中");
            return; //ジャンプ中とかだったら吹き飛ばしの処理をしない
        }
        Debug.Log("ジャンプしてない");
        _blowAwayDirection = ((playerPos - (Vector2)this.transform.position) * -1).normalized;
        //チャージ時間の乗を求める
        _powValue = Mathf.Pow(chargeTime, 5f);
        //最低3からpowValueまでの間で線形補正を行い、チャージ値ごとの吹き飛ばしをなめらかに
        _force = Mathf.Lerp(3, _powValue, 0.5f);
        //敵のノックバックは初速最速で瞬間的に最高速度から抵抗に負けて減速するみたいなシステムにする
        //長距離飛ぶわけではないけど沢山飛ぶわけではない
        //3つプレイヤーに気づかせることでプレイヤーは面白いと感じる
        //最後まで気づかれないのは絶対ダメ
        _canKnockBack = true;
    }
}
