using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMachPunch : MonoBehaviour
{
    [SerializeField]
    private GameObject _punchArea = default;
    [SerializeField]
    private BossStateManagement _stateManagement = default;
    [SerializeField]
    private NavMesh2DAgent _agent = default;

    private float _previousSpeed = 0;
    private float _punchSpeed = 30;
    private bool _isTargeting = false;
    public void MachPunch()
    {
        _isTargeting = true;
        _previousSpeed = _agent._moveSpeed;
        _punchArea.SetActive(true);
        _agent._moveSpeed = _punchSpeed;
    }

    public void PunchEnd()
    {
        _agent._moveSpeed = _previousSpeed;
        _stateManagement._hasDecidedNextAction = false;
        _punchArea.SetActive(false);
        _stateManagement._currentState = BossStateManagement.BossState.Cooldown;
    }

    public void PunchToPlayer()
    {
        if (_isTargeting)
        {
            _stateManagement.Moving();
        }

    }
    public void EndTargrting()
    {
        _isTargeting = false;
    }
}
