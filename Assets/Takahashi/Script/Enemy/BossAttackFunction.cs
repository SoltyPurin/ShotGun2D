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
    
    /// <summary>
    /// 近接攻撃全体を終了させるメソッド
    /// </summary>
    public void AttackEnd()
    {
        _bossMove.OnAttackEnd();
        _secondBossMove.OnAttackEnd();
    }

    /// <summary>
    /// プレイヤーへの攻撃判定を出現させるメソッド
    /// </summary>
    public void AttackToPlayer()
    {
        _bossMove.JumpAtackToPlayer();
        _secondBossMove.JumpAtackToPlayer();
    }

    public void ShowAttackArea()
    {
        _bossMove.ShowAttackArea();
        _secondBossMove.ShowAttackArea();
    }

    /// <summary>
    /// ボスを移動させなくするメソッド
    /// </summary>
    public void BossDontMove()
    {
        _bossMove.EnemyState = EnemyState.knockback;
    }

    /// <summary>
    /// ボスが移動できるようにするメソッド
    /// </summary>
    public void BossCanMove()
    {
        _bossMove.EnemyState = EnemyState.move;
    }
}
