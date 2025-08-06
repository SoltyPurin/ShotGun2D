using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMachPunch : MonoBehaviour
{
    [SerializeField]
    private GameObject _punchArea = default;
    [SerializeField]
    private BossStateManagement _stateManagement = default;
    public void MachPunch()
    {
        _punchArea.SetActive(true);
    }

    public void PunchEnd()
    {
        _punchArea.SetActive(false);
        _stateManagement._currentState = BossStateManagement.BossState.Cooldown;
    }
}
