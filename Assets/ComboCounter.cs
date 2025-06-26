using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ComboCounter : MonoBehaviour
{
    [SerializeField, Header("コンボを一時停止するためのウェーブマネージャー")]
    private WaveManager _waveManager = default;

    [SerializeField, Header("コンボが続くまでの時間")]
    private float _comboLimitTime = 5;

    [SerializeField, Header("スライダー")]
    private Slider _timeSlider = default;

    [SerializeField, Header("敵のカウント")]
    private Text _contText = default;

    private float _originLimitTime = default;

    private int _deathCounter = 0;

    private bool _isContituation = false;

    private int _interruptedCount = 0; //途切れた回数

    [SerializeField, Header("ご褒美を与えてもいい途切れ回数")]
    private int _permissibleValue = 4;

    private void Start()
    {
        _originLimitTime = _comboLimitTime;
        _timeSlider.maxValue = _originLimitTime;
        _timeSlider.value = 0;
    }

    public void ComboPlus()
    {
        _comboLimitTime = _originLimitTime;
        _deathCounter++;
        _isContituation = true;
    }

    private void FixedUpdate()
    {
        _contText.text = _deathCounter.ToString();
        _timeSlider.value = _comboLimitTime;
        if (_isContituation && _waveManager.CanTransition)
        {
            _comboLimitTime -= Time.fixedDeltaTime;
            if (_comboLimitTime <=0)
            {
                _isContituation = false;
                _deathCounter = 0;
                _interruptedCount++;
            }
        }

        if (!_waveManager.CanTransition)
        {
            if(_interruptedCount <= _permissibleValue)
            {
                Debug.Log("ご褒美");
            }
            else
            {
                Debug.Log("残念...");
            }
            _interruptedCount = 0;
            _deathCounter = 0;
            _timeSlider.value = 0;
        }

    }
}
