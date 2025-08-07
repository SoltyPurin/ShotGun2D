using UnityEngine;

/// <summary>
/// ボスの近接攻撃がアニメーションで管理されてたのでそれに対応させるためだけのクラス
/// （アニメーターがついてるオブジェクトに付けてね）
/// </summary>
public class BossAttackFunction : MonoBehaviour
{
    [SerializeField, Header("BossのStateを取得")]
    private BossStateManagement _stateManagement = default;
    [SerializeField, Header("JumpAtackを取得")]
    private BossJumpAtack _jumpAtack = default;
    [SerializeField, Header("SpecialMoveを取得")]
    private BossSpecialMove _specialMove = default;
    [SerializeField, Header("MachPunchを取得")]
    private BossMachPunch _machPunch = default;
    [SerializeField, Header("ToBeStunを取得")]
    private ToBeStun _beStun = default;
    [SerializeField, Header("Bossのコライダー取得")]
    private Collider2D _bossCollider = default;

    /// <summary>
    /// 近接攻撃全体を終了させるメソッド
    /// </summary>
    public void AttackEnd()
    {
        if (_stateManagement._currentState == BossStateManagement.BossState.JumpAtack)
            _jumpAtack.JumpAttackEnd();
        else if(_stateManagement._currentState==BossStateManagement.BossState.Punch)
            _machPunch.PunchEnd();
        else if (_stateManagement._currentState == BossStateManagement.BossState.SpecialMove)
            _specialMove.SpecialMoveEnd();
        else if (_stateManagement._currentState == BossStateManagement.BossState.Stun)
            _beStun.BeStun();
    }
    /// <summary>
    /// プレイヤーへの攻撃判定を出現させるメソッド
    /// </summary>

    public void JumpAtackAreaPop()
    {
        _jumpAtack.JumpLand();
    }

    public void JumpAimStart()
    {
        _jumpAtack.AimStart();
    }
    public void JumpAimEnd()
    {
        _jumpAtack.AimEnd();
    }

    public void StartPunch()
    {
        _machPunch.MachPunch();
    }
    public void EndPunchTargeting()
    {
        _machPunch.EndTargrting();
    }
    public void SpecialShot()
    {
        _specialMove.SpecialShot();
    }
}
