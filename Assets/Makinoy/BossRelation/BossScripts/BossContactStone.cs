using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossContactStone : EnemyContactStone
{
    private PlayTheBombEffect _playTheBombEffect = default;

    private void Start()
    {
        GameObject effectManager = GameObject.FindWithTag("EffectManager");
        _playTheBombEffect = effectManager.GetComponent<PlayTheBombEffect>();
    }
    public override void ContactStoneMethod(GameObject collision)
    {
        SetKnockBackStone stoneKnockBack = collision.GetComponent<SetKnockBackStone>();
        if (stoneKnockBack.State == StoneState.KnockBack)
        {
            Debug.Log("ê⁄êG");
            _enemyKnockBack.SetDirectionAndForce(collision.transform.position, 2);
            _takeDamage.ContactStoneMethod();
            _playTheBombEffect.BreakEffect(transform.position);
            Destroy(collision.gameObject);
        }
    }
}
