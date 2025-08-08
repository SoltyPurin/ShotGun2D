using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RollingShot : MonoBehaviour
{
    [SerializeField, Header("‰½•b‚Éˆê‰ñ‰ñ“]UŒ‚‚·‚é‚©")]
    private float _rollingTimeing = 2f;

    [SerializeField, Header("e’e‚ÌƒIƒuƒWƒFƒNƒg")]
    private GameObject _bulletObj = default;

    [SerializeField, Header("‰½“x‚Ý‚É’e‚ðo‚·‚©")]
    private int _carveValue = 30;

    private float _rollingAngle = 360;

    private float _initRollingWaitTime = 0;

    private void Update()
    {
        if( _initRollingWaitTime > _rollingTimeing)
        {
            _initRollingWaitTime = 0;
            for(int i =0;i < _rollingAngle; i+=_carveValue)
            {
                float angleDeg = i;
                float angleRad = angleDeg * Mathf.Deg2Rad; // ƒ‰ƒWƒAƒ“‚É•ÏŠ·
                Vector2 bulletDirection = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
                GameObject obj = Instantiate(_bulletObj,transform.position, Quaternion.identity);
                EnemyShotBullet eBullut = obj.GetComponent<EnemyShotBullet>();
                eBullut.DirectionSetting(bulletDirection);
            }
        }
        else
        {
            _initRollingWaitTime += Time.deltaTime;
        }
    }
}
