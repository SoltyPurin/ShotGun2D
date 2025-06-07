using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombKnockBack : EnemyKnockBack
{
    [SerializeField] private BombProtocol _bombProtocol = default;


    public override void KnockBackMethod()
    {
        transform.position += (Vector3)_blowAwayDirection * _force * Time.fixedDeltaTime;
        _enemyMove.IsKnockBacking = true;
        _bombProtocol.IsBlowing = true;
        Debug.Log("”š’e‚«”ò‚Ñ");

        if (_force >= 0)
        {
            _force -= 0.5f;
        }
        else
        {
            _enemyMove.IsKnockBacking = false;
            _bombProtocol.IsBlowing = false;
            Debug.Log("‚È‚ñ‚à‚È‚¢");
        }

    }
}
