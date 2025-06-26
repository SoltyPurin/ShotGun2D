using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComboCounter : MonoBehaviour
{
    [SerializeField, Header("ƒRƒ“ƒ{‚ðˆêŽž’âŽ~‚·‚é‚½‚ß‚ÌƒEƒF[ƒuƒ}ƒl[ƒWƒƒ[")]
    private WaveManager _waveManager = default;

    [SerializeField, Header("ƒRƒ“ƒ{‚ª‘±‚­‚Ü‚Å‚ÌŽžŠÔ")]
    private float _comboLimitTime = 5;

    private float _initContituationTime = 0;

    private int _deathCounter = 0;

    private bool _isContituation = false;

    private int _interruptedCount = 0; //“rØ‚ê‚½‰ñ”

    [SerializeField, Header("‚²–J”ü‚ð—^‚¦‚Ä‚à‚¢‚¢“rØ‚ê‰ñ”")]
    private int _permissibleValue = 4;

    public void ComboPlus()
    {
        _deathCounter++;
        _isContituation = true;
    }

    private void FixedUpdate()
    {
        if (_isContituation && _waveManager.CanTransition)
        {
            _initContituationTime += Time.fixedDeltaTime;
            if (_initContituationTime>= _comboLimitTime)
            {
                _isContituation = false;
                _initContituationTime = 0;
                _deathCounter = 0;
                _interruptedCount++;
            }
        }

        if (!_waveManager.CanTransition)
        {
            if(_interruptedCount <= _permissibleValue)
            {
                Debug.Log("‚²–J”ü");
            }
            else
            {
                Debug.Log("Žc”O...");
            }
            _interruptedCount = 0;
            _deathCounter = 0;
        }

    }
}
