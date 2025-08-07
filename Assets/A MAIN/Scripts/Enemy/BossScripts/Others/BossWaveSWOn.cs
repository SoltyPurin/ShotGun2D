using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossWaveSWOn : MonoBehaviour
{
    private GameObject _camera = default;
    private FollowingCameraToBurrel _cameraMove = default;
    void Start()
    {
        _camera = GameObject.FindGameObjectWithTag("MainCamera");
        _cameraMove = _camera.GetComponent<FollowingCameraToBurrel>();
        _cameraMove._isBossWave = true;
    }
}
