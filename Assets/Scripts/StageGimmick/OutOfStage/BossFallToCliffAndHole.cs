using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossFallToCliffAndHole : EnemyFallToCliff
{

    /// <summary>
    /// 落下処理を行う
    /// </summary>

    public override void FallMethod()
    {
        _seManager.PlayDropSound();
        _animator.SetTrigger("Fall");
        _enemyTakeDamage.FallDamage();
    }

    /// <summary>
    /// 落とし穴に落ちた後エフェクトを再生するメソッド
    /// </summary>
    /// <returns></returns>
    public IEnumerator HoleFallMethod()
    {
        yield return new WaitForSeconds(2);
        _animator.SetTrigger("IsFall");
        _bombEffect.BombEffect(this.transform.position);

    }

}
