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
        Stop,
        Active,
    }
    private Phase3State _state = Phase3State.Active;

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

    [SerializeField, Header("敵の数")]
    private int _enemyCount = 0;

    [SerializeField, Header("待つ時間")]
    private float _waitTime = 5;

    private float _timer = default;
    private bool _canNext = false;
    private Gamepad _gamePad = default;

    private void Start()
    {
        //コントローラーがない場合はリターン
        if (Gamepad.current == null)
        {
            return;
        }

        _gamePad = Gamepad.current;

        _timer = 0;
    }

    private void Update()
    {
        switch (_state)
        {
            case Phase3State.Stop:

                BoxActiveTimer();

                if (_canNext && Gamepad.current.aButton.wasPressedThisFrame)
                {
                    _phase2Canvas2.SetActive(false);
                    _canNext = false;
                    Time.timeScale = 1;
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
        _enemyCount--;

        if(_enemyCount <= 0)
        {
            _wall.SetActive(false);
            _phase2Arrow.SetActive(true);
            _phase2Canvas2.SetActive(true);
            _state = Phase3State.Stop;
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
