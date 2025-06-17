using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChargeAnimation : MonoBehaviour
{
    [SerializeField, Header("プレイヤーのチャージ値を取得するスクリプト")]
    private InputPlayerShot _inputPlayerShot = default;
    [SerializeField, Header("アニメーターを登録")]
    private Animator _animator = default;
    private float _chargeTime = 0;  
    private bool _isChargeMax = false;
    private bool _isCharging = false;   
    private void Update()
    {
        bool canPlayinganimation = _inputPlayerShot.IsPushShotButton && !_inputPlayerShot.IsDecCharge && !_inputPlayerShot.HasShotUltimate && !_isCharging;
        Debug.Log(canPlayinganimation);
        if (canPlayinganimation)
        {
            _animator.SetTrigger("Charge");
            _isCharging = true;
        }else if(!_inputPlayerShot.IsPushShotButton)
        {
            _animator.SetTrigger("Wait");
            _isCharging = false;
            _isChargeMax = false;
            _chargeTime = 0;
        }

        if (_isCharging)
        {
            _chargeTime += Time.deltaTime;
            if(_chargeTime >= 2 && !_isChargeMax)
            {
                _animator.SetTrigger("MAX");
                _isChargeMax = true;
            }
        }
    }
}
