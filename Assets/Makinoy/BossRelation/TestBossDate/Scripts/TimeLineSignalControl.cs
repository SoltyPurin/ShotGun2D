using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeLineSignalControl : MonoBehaviour
{
    private GameObject _camera = default;
    private BossJumpAtackShake _jumpAtackShake;
    private void Start()
    {
        _camera = GameObject.FindGameObjectWithTag("MainCamera");
        _jumpAtackShake = _camera.GetComponent<BossJumpAtackShake>();
    }
    public void TimeLineCameraShake()
    {
        _jumpAtackShake.ShakeStart();
    }

    public void EndTimeLineCameraShake()
    {
        _jumpAtackShake.ShakeEnd();
    }
}
