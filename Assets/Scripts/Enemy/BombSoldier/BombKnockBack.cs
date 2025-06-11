using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombKnockBack : EnemyKnockBack
{
    [SerializeField] private BombProtocol _bombProtocol = default;


    public override void KnockBackMethod()
    {
        if (_enemyMove.EnemyState != EnemyState.fall)
        {

            if (_force >= 0)
            {
                _enemyMove.EnemyState = EnemyState.knockback;
                _force -= 0.5f;
            }
            else
            {

                _enemyMove.EnemyState = EnemyState.move;
            }
            _bombProtocol.IsBlowing = false;
        }
        else
        {
            _force =0f;

        }
        transform.position += (Vector3)_blowAwayDirection * _force * Time.fixedDeltaTime;
        _bombProtocol.IsBlowing = true;

    }
}
