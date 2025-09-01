using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDebugLog : MonoBehaviour
{
    [SerializeField]
    private NavMesh2DAgent _a = default;
    //[SerializeField]
    //private BossHP _bossHP = default;
    //[SerializeField]
    //BossStateManagement _stateManagement = default;
    private void FixedUpdate()
    {
        print(_a._moveSpeed);
        //print(_stateManagement._currentState);
        //print(_stateManagement._hasDecidedNextAction);
    }
}
