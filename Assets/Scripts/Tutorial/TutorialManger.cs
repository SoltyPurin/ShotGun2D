using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public enum TutorialState
{
    Shoot,
    Move,
    Charge,
    Ultimate,
    End,
    Transition,
}

public class TutorialManger : MonoBehaviour
{
    private TutorialState _state = TutorialState.Shoot;
    private TutorialState _nextState = TutorialState.Shoot;
    public TutorialState State
    {
        get { return _state; }
    }

    [SerializeField, Header("ステート変化までの時間")]
    private float _transitionTime = 2.0f;

    private Gamepad _gamepad = default;
    private const float INPUTLIMITTIME = 2;
    private float _leftStickInputTime = default;
    private float _timer = 0.0f;
    private bool _isInputLeftStick = false; 
    private float _rightStickInputTime = default;
    private bool _isInputRightStick = false;
    private readonly string DECOYENEMYTAGNAME = "Decoy";
    private readonly string ENEMYTAGNAME = "Enemy";
    private bool _hasFoundChargeEnemy = false; // 一度でも敵を見つけたか？
    private bool _hasFoundUltEnemy = false; // 一度でもウルトをぶち込まれる敵を見つけたか
    private void Start()
    {
        if(Gamepad.current != null)
        {
            _gamepad = Gamepad.current;
        }

        _timer = 0.0f;
    }
    private void Update()
    {

        if (_gamepad == null)
        {
            return;
        }
        switch (_state)
        {
            case TutorialState.Shoot:
                GameObject shootdecoy = GameObject.FindWithTag(DECOYENEMYTAGNAME);
                GameObject check = GameObject.Find("Check");
                Slider stickSliderValue = GameObject.FindGameObjectWithTag("Slider").GetComponent<Slider>();
                stickSliderValue.maxValue = INPUTLIMITTIME;
                if (_gamepad.rightStick.ReadValue() != Vector2.zero)
                {
                    _isInputRightStick = true;
                }
                else
                {
                    _isInputRightStick = false;
                }
                if (_isInputRightStick)
                {
                    _rightStickInputTime += Time.deltaTime;
                    stickSliderValue.value = _rightStickInputTime;
                }

                if (_rightStickInputTime > INPUTLIMITTIME)
                {
                    _state = TutorialState.Transition;
                    Destroy(shootdecoy.gameObject);
                }
                break;


            case TutorialState.Move:
                GameObject decoy = GameObject.FindWithTag(DECOYENEMYTAGNAME);
                if (_gamepad.leftStick.ReadValue() != Vector2.zero)
                {
                    _isInputLeftStick = true;
                }
                else
                {
                    _isInputLeftStick = false;
                }
                if (_isInputLeftStick)
                {
                    _leftStickInputTime += Time.deltaTime;
                }
                if(_leftStickInputTime > INPUTLIMITTIME)
                {
                    _state = TutorialState.Charge;     
                    Destroy(decoy.gameObject);
                }
                break;


            case TutorialState.Charge:
                GameObject chargeEnemy = GameObject.FindWithTag(ENEMYTAGNAME);
                if (chargeEnemy != null)
                {
                    _hasFoundChargeEnemy = true; // 一度でも見つけた
                }
                else if (_hasFoundChargeEnemy)
                {
                    _state = TutorialState.Ultimate; // 一度見つけた後にnullになった＝倒された
                }
                break;

            case TutorialState.Ultimate:
                GameObject ultEnemy = GameObject.FindWithTag(ENEMYTAGNAME);
                if (ultEnemy != null)
                {
                    _hasFoundUltEnemy = true;
                }else if (_hasFoundUltEnemy)
                {
                    _state= TutorialState.End;
                }
                break;

            case TutorialState.Transition:
                break;
        }
    }

    private void Transition(TutorialState state)
    {
        if(_timer >= _transitionTime)
        {
            _timer = 0;
            _state = state;
            return;
        }

        _timer += Time.deltaTime;
    }
}
