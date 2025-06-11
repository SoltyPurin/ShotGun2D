using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombKnockBack : EnemyKnockBack
{
    [SerializeField] private BombProtocol _bombProtocol = default;


    public override void KnockBackMethod()
    {
        transform.position += (Vector3)_blowAwayDirection * _force * Time.fixedDeltaTime;
        _enemyMove.EnemyState = EnemyState.knockback;
        _bombProtocol.IsBlowing = true;

        if (_force >= 0)
        {
            _force -= 0.5f;
        }
        else
        {
            _enemyMove.EnemyState = EnemyState.move;
            _bombProtocol.IsBlowing = false;
        }

    }
}
