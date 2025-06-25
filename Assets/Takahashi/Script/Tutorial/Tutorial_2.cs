using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Tutorial_2 : MonoBehaviour
{
    private enum State
    {
        Tutorial,
        Transition,
    }
    private State _state = State.Tutorial;

    [SerializeField, Header("デコイ")]
    private GameObject _decoy = default;

    [SerializeField, Header("スライダー")]
    private Slider _slider = default;

    [SerializeField, Header("チェックマーク")]
    private GameObject _check = default;

    [SerializeField, Header("入力時間")]
    private float _checkInputTime = 2.0f;

    [SerializeField, Header("達成から遷移にかかる時間")]
    private float _transitionTime = 2.0f;

    private float _timer = 0.0f;
    private Gamepad _gamepad = default;
    private bool _isInputStick = false;


    void Start()
    {
        if (Gamepad.current != null)
        {
            _gamepad = Gamepad.current;
        }

        _timer = 0.0f;
        _slider.maxValue = _checkInputTime;
        _check.SetActive(false);
    }

    void Update()
    {
        if (_gamepad == null)
        {
            return;
        }

        switch (_state)
        {
            case State.Tutorial:
                StickInput();
                if (_isInputStick)
                {
                    _timer += Time.deltaTime;
                    _slider.value = _timer;
                }
                if (_timer >= _checkInputTime)
                {
                    _timer = 0.0f;
                    _check.SetActive(true);
                    _state = State.Transition;
                }
                break;

            case State.Transition:
                Transition();
                break;
        }
    }

    private void StickInput()
    {
        if (_gamepad.leftStick.ReadValue() != Vector2.zero)
        {
            _isInputStick = true;
        }
        else
        {
            _isInputStick = false;
        }
    }

    private void Transition()
    {
        if (_timer >= _transitionTime)
        {
            _timer = 0.0f;
            Destroy(_decoy);
            return;
        }

        _timer += Time.deltaTime;
    }
}
