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
    [SerializeField, Header("パンチのスピード")]
    private float _punchSpeed = 80;
    [SerializeField,Header("パンチの減衰率")]
    private float _attenuationRate = 0.95f;

    private float _previousSpeed = 0;
    private float _previousPunchSpeed = 0;
    private bool _isTargeting = false;
    internal bool _lockRotate = false;
    private Vector3 _directionToPlayerNormalized = default;
    public void MachPunch()
    {

        Vector3 _directionToPlayer = _stateManagement.Player.transform.position - this.gameObject.transform.position;
        _directionToPlayerNormalized = _directionToPlayer.normalized;
        _isTargeting = true;
        _previousSpeed = _agent._moveSpeed;
        _previousPunchSpeed = _punchSpeed;

        _punchArea.SetActive(true);

        Instantiate(_dustSprite);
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
            _punchSpeed *= _attenuationRate;
            transform.position += _directionToPlayerNormalized * _punchSpeed * Time.deltaTime;
        }

    }
    public void EndTargrting()
    {
        _isTargeting = false;
        _punchSpeed = _previousPunchSpeed;
    }
}
