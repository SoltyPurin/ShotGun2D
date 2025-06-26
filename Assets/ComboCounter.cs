using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComboCounter : MonoBehaviour
{
    [SerializeField, Header("ƒRƒ“ƒ{‚ª‘±‚­‚Ü‚Å‚ÌŽžŠÔ")]
    private float _comboLimitTime = 5;

    private float _initContituationTime = 0;

    private int _deathCounter = 0;

    private bool _isContituation = false;

    public void ComboPlus()
    {
        _deathCounter++;
        _isContituation = true;
    }

    private void FixedUpdate()
    {
        if (_isContituation)
        {
            _initContituationTime += Time.fixedDeltaTime;
            Debug.Log(_deathCounter);
            if (_initContituationTime>= _comboLimitTime)
            {
                _isContituation = false;
                _initContituationTime = 0;
                _deathCounter = 0;
            }
        }
    }
}
