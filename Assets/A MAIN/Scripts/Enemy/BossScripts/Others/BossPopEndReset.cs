using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossPopEndReset : MonoBehaviour
{
    [SerializeField]
    private BossStateManagement _stateManagement = default;
    [SerializeField]
    private BossHP _bossHP = default;
    private GameObject _player = default;
    private PlayerStateManager _playerStateManager = default;

    private GameObject _camera = default;
    private FollowingCameraToBurrel _cameraMove = default;


    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _playerStateManager = _player.GetComponent<PlayerStateManager>();

        _camera = GameObject.FindGameObjectWithTag("MainCamera");
        _cameraMove = _camera.GetComponent<FollowingCameraToBurrel>();
    }

    public void PopEndReset()
    {
        _bossHP._isInvincible = false;
        _stateManagement.enabled = true;
        //_playerStateManager.NormalState();
        _cameraMove._isMovie = false;
    }
}
