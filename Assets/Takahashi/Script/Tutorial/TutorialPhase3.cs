using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialPhase3 : MonoBehaviour
{
    private enum Phase3State
    {
        Wait,
        First,
        Second,
        Active,
    }
    private Phase3State _state = Phase3State.Wait;

    [SerializeField, Header("デコイ")]
    private GameObject _phase3Decoy = default;

    [SerializeField, Header("メインキャンバス")]
    private GameObject _mainCanvas = default;

    [SerializeField, Header("キャンバス")]
    private GameObject _phase3Canvas = default;

    [SerializeField, Header("キャンバスのアニメーター")]
    private Animator _canvasAnimator = default;

    [SerializeField, Header("次へのボックス")]
    private GameObject _nextBox = default;

    [SerializeField, Header("待つ時間")]
    private float _waitTime = 4;

    [SerializeField, Header("テキスト")]
    private GameObject _text = default;

    [SerializeField, Header("次のテキスト")]
    private GameObject _nextText = default;

    [SerializeField, Header("ソウルのスクリプト")]
    private SoulKeep _soulKeep = default;

    private bool _isNext = false;

    private float _timer = 0;

    private Gamepad _gamePad;

    private void Start()
    {
        //コントローラーがない場合はリターン
        if (Gamepad.current == null)
        {
            return;
        }

        _gamePad = Gamepad.current;

        _soulKeep = GameObject.FindWithTag("Player").GetComponent<SoulKeep>();

        _timer = 0;
    }

    private void Update()
    {
        if(_gamePad == null)
        {
            _gamePad = Gamepad.current;
            return;
        }

        switch (_state)
        {
            case Phase3State.First:
                BoxActiveTimer();
                if (_isNext && Gamepad.current.aButton.wasPressedThisFrame)
                {
                    _nextBox.SetActive(false);
                    _isNext = false;
                    _text.SetActive(false);
                    _nextText.SetActive(true);

                    _state = Phase3State.Second;
                }
                break;

            case Phase3State.Second:
                BoxActiveTimer();
                if (_isNext && Gamepad.current.aButton.wasPressedThisFrame)
                {
                    _phase3Canvas.SetActive(false);
                    _mainCanvas.SetActive(true);
                    Time.timeScale = 1;
                    _state = Phase3State.Active;
                }
                break;

            case Phase3State.Active:
                if(_soulKeep.VStock <= 0)
                {
                    _soulKeep.AdditionCoin();
                }
                break;
        }
    }

    public void PhaseStart()
    {
        _state = Phase3State.First;
        _phase3Canvas.SetActive(true);
        Time.timeScale = 0;
    }

    private void BoxActiveTimer()
    {
        if(_timer >= _waitTime)
        {
            _isNext = true;
            _nextBox.SetActive(true);
            _timer = 0;
            return;
        }

        _timer += Time.unscaledDeltaTime;
    }

    public bool EndPhase()
    {
        if (_phase3Decoy != null)
        {
            return false;
        }

        Debug.Log("フェーズ3終了");
        return true;
    }
}
