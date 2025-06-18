using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombKnockBack : EnemyKnockBack
{
    [SerializeField] private BombProtocol _bombProtocol = default;


    public override void KnockBackMethod()
    {
        Debug.Log(_enemyMove.EnemyState);

        if (_enemyMove.EnemyState != EnemyState.fall)
        {

            if (_force > 0)
            {
                _enemyMove.EnemyState = EnemyState.knockback;
                _bombProtocol.IsBlowing = true;
                _force -= 0.5f;
            }
            else
            {
                _canKnockBack = false;
                _bombProtocol.IsBlowing = false;
                _enemyMove.EnemyState = EnemyState.move;
            }
        }
        else
        {
            _force =0f;
            _bombProtocol.IsBlowing = false;
        }
        transform.position += (Vector3)_blowAwayDirection * _force * Time.fixedDeltaTime;

    }
}
