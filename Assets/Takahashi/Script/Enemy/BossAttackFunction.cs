using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAttackFunction : MonoBehaviour
{
    [SerializeField, Header("BossMoveを取得")]
    private BossMove _bossMove = default;

    [SerializeField, Header("Bossのコライダー取得")]
    private Collider2D _bossCollider = default;
    
    public void AttackEnd()
    {
        _bossMove.OnAttackEnd();
    }

    public void AttackToPlayer()
    {
        _bossMove.JumpAtackToPlayer();
    }

    public void BossDontMove()
    {
        _bossMove.EnemyState = EnemyState.knockback;
        _bossCollider.isTrigger = true;
    }

    public void BossCanMove()
    {
        _bossMove.EnemyState = EnemyState.move;
        _bossCollider.isTrigger = false;
    }
}
