using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossFllToCliffAndFall : EnemyFallToCliff
{

    public override void FallMethod()
    {
        _seManager.PlayDropSound();
        _animator.SetTrigger("Fall");
        _enemyTakeDamage.FallDamage();
    }

   
}
