using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum StoneState
{
    Normal,
    KnockBack
}
public class SetKnockBackStone : EnemyKnockBack
{
    [SerializeField] private float _forceDivision = 0.6f;
    private StoneState _state = StoneState.Normal;
    public StoneState State
    {
        get { return _state; }
    }
    public override void KnockBackMethod()
    {
        if (_force > 0)
        {
            _state = StoneState.KnockBack;
            _force -= _forceDivision;
        }
        else
        {
            _state = StoneState.Normal;
            _force = 0;
        }
        transform.position += (Vector3)_blowAwayDirection * _force * Time.fixedDeltaTime;
    }
}
