using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenVibration : MonoBehaviour
{
    private bool _canShake = false;
    public bool CanShake
    {
        set { _canShake = value; }
    }
    private void FixedUpdate()
    {
        if (_canShake)
        {
            CameraShake();
        }
    }
    private void CameraShake()
    {
        float horizontalShakeValue = Random.Range(-1.5f, 1.5f);
        float verticalShakeValue = Random.Range(-1.5f, 1.5f);
        Vector3 initPos = this.transform.position;
        initPos.x += horizontalShakeValue;
        initPos.y += verticalShakeValue;
        this.transform.position = initPos;
    }
}
