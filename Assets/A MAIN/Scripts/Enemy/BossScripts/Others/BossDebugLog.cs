using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDebugLog : MonoBehaviour
{
    [SerializeField]
    private BossHP _bossHP = default;
    [SerializeField]
    BossStateManagement _stateManagement = default;
    private void FixedUpdate()
    {
        //print(_stateManagement._currentState);
        print(_stateManagement._hasDecidedNextAction);
    }
}
