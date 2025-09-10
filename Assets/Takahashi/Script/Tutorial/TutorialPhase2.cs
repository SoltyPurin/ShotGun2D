using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class TutorialPhase2 : TutorialCountUpper
{
    private enum Phase3State
    {
        Wait,
        First,
        Second,
        Active,
    }
    private Phase3State _state = Phase3State.Wait;

    [SerializeField, Header("フェーズ2のキャンバス")]
    private GameObject _phase2Canvas = default;

    [SerializeField, Header("敵を倒した後に表示するキャンバス")]
    private GameObject _phase2Canvas2 = default;

    [SerializeField, Header("デコイ")]
    private GameObject _phase2Decoy = default;

    [SerializeField, Header("矢印")]
    private GameObject _phase2Arrow = default;

    [SerializeField, Header("壁")]
    private GameObject _wall = default;

    [SerializeField, Header("次へのボックス")]
    private GameObject _nextBox = default;

    [SerializeField, Header("テキストその１")]
    private GameObject _textBox = default;

    [SerializeField, Header("テキストその２")]
    private GameObject _textBox2 = default;

    [SerializeField, Header("敵の数")]
    private int _enemyCount = 0;

    [SerializeField, Header("待つ時間")]
    private float _waitTime = 5;

    private float _timer = 0.0f;
    private int _counter = 0;
    private bool _canNext = false;
    private Gamepad _gamePad = default;
    private InputPause _inputPause = default;

    private void Start()
    {
        //コントローラーがない場合はリターン
        if (Gamepad.current == null)
        {
            return;
        }

        _gamePad = Gamepad.current;

        _timer = 0;
        _counter = _enemyCount;

        _inputPause = GameObject.FindWithTag("Player").GetComponent<InputPause>();
    }

    private void Update()
    {
        switch (_state)
        {
            case Phase3State.First:

                BoxActiveTimer();

                if (_canNext 
                        && Gamepad.current.aButton.wasPressedThisFrame
                        && !_inputPause.IsPauseing)
                {
                    _canNext = false;
                    _textBox.SetActive(false);
                    _textBox2.SetActive(true);
                    _nextBox.SetActive(false);
                    _state = Phase3State.Second;
                }

                break;

            case Phase3State.Second:

                BoxActiveTimer();

                if (_canNext 
                        && Gamepad.current.aButton.wasPressedThisFrame
                        && !_inputPause.IsPauseing)
                {
                    _phase2Canvas.SetActive(true);
                    _phase2Canvas2.SetActive(false);
                    _canNext = false;
                    Time.timeScale = 1;
                    _inputPause.CanChangeTimeScale = true;
                    _state = Phase3State.Active;
                }

                break;
        }
    }

    public void StartPhase()
    {
        _phase2Canvas.SetActive(true);
    }

    public override void CountDown()
    {
        _counter--;

        if(_counter <= 0)
        {
            _wall.SetActive(false);
            _phase2Arrow.SetActive(true);
            _phase2Canvas.SetActive(false);
            _phase2Canvas2.SetActive(true);
            _state = Phase3State.First;
            _inputPause.CanChangeTimeScale = false;
            Time.timeScale = 0;
        }
    }

    private void BoxActiveTimer()
    {
        if (_timer >= _waitTime)
        {
            _canNext = true;
            _nextBox.SetActive(true);
            _timer = 0;
            return;
        }

        _timer += Time.unscaledDeltaTime;
    }

    public void HideCanvas()
    {
        _phase2Canvas.SetActive(false);
    }

    public bool EndPhase()
    {
        if (_phase2Decoy != null)
        {
            return false;
        }

        Debug.Log("フェーズ2終了");
        return true;
    }
}
