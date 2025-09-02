using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMachPunch : MonoBehaviour
{
    [SerializeField]
    private GameObject _punchArea = default;
    [SerializeField]
    private GameObject _dustSprite = default;
    [SerializeField]
    private BossStateManagement _stateManagement = default;
    [SerializeField]
    private NavMesh2DAgent _agent = default;

    private float _previousSpeed = 0;
    private float _punchSpeed = 30;
    private bool _isTargeting = false;
    internal bool _lockRotate = false;
    private Vector3 _directionToPlayerNormalized = default;
    public void MachPunch()
    {
        Vector3 _directionToPlayer = _stateManagement.Player.transform.position - this.gameObject.transform.position;
        _directionToPlayerNormalized = _directionToPlayer.normalized;
        _isTargeting = true;
        _previousSpeed = _agent._moveSpeed;
        _punchArea.SetActive(true);
        _dustSprite.SetActive(true);
        _agent._moveSpeed = _punchSpeed;
        _lockRotate = true;
    }

    public void PunchEnd()
    {
        _agent._moveSpeed = _previousSpeed;
        _lockRotate = false;
        _punchArea.SetActive(false);
        _stateManagement._currentState = BossStateManagement.BossState.Cooldown;
    }

    public void PunchToPlayer()
    {
        if (_isTargeting)
        {
            transform.position += _directionToPlayerNormalized * _punchSpeed * Time.deltaTime;
        }

    }
    public void EndTargrting()
    {
        _isTargeting = false;
    }
}
