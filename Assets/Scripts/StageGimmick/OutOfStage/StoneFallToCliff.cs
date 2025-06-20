using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoneFallToCliff : EnemyFallToCliff
{
    public override void FallMethod()
    {
        _seManager.PlayDropSound();
        _animator.SetTrigger("Fall");
        StartCoroutine(DestroyStone());
    }

    private IEnumerator DestroyStone()
    {
        yield return new WaitForSeconds(2);
        Destroy(this.gameObject);
    }
}
