using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDebugLog : MonoBehaviour
{
    [SerializeField]
    private SlowEnemyMove _a = default;
    //[SerializeField]
    //private BossHP _bossHP = default;
    //[SerializeField]
    //BossStateManagement _stateManagement = default;
    private void FixedUpdate()
    {
        print(_a.MoveSpeed);
        //print(_stateManagement._currentState);
        //print(_stateManagement._hasDecidedNextAction);
    }
}
