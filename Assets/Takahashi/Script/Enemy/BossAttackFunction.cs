using UnityEngine;

/// <summary>
/// ボスの近接攻撃がアニメーションで管理されてたのでそれに対応させるためだけのクラス
/// （アニメーターがついてるオブジェクトに付けてね）
/// </summary>
public class BossAttackFunction : MonoBehaviour
{
    [SerializeField, Header("BossMoveを取得")]
    private BossMove _bossMove = default;

    [SerializeField, Header("第二形態のBossMoveを取得")]
    private SecondBossMove _secondBossMove = default;

    [SerializeField, Header("Bossのコライダー取得")]
    private Collider2D _bossCollider = default;

    [SerializeField, Header("BossMoveを取得")]
    private BossAtackAnimeEnd _atackEnd = default;
    /// <summary>
    /// 近接攻撃全体を終了させるメソッド
    /// </summary>
    public void AttackEnd()
    {
        _atackEnd.JumpAttackEnd();
        //_bossMove.OnAttackEnd();
        //_secondBossMove.OnAttackEnd();
    }

    /// <summary>
    /// プレイヤーへの攻撃判定を出現させるメソッド
    /// </summary>
    public void AttackToPlayer()
    {
        _bossMove.JumpAtackToPlayer();
        _secondBossMove.JumpAtackToPlayer();
    }

    public void JumpAtackAreaPop()
    {
        _bossMove.JumpLand();
        _secondBossMove.JumpLand();
    }


    /// <summary>
    /// ボスを移動させなくするメソッド
    /// </summary>
    public void BossDontMove()
    {
        _bossMove.EnemyState = EnemyState.knockback;
    }

    public void ChargeReady()
    {
        _bossMove.SpecialChargeReady();
    }

}
