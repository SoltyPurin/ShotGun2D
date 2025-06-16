using UnityEngine;
using UnityEngine.InputSystem;

public enum TutorialState
{
    Shoot,
    Move,
    Charge,
    Ultimate,
    End
}

public class TutorialManger : MonoBehaviour
{
    private TutorialState _state = TutorialState.Shoot;
    public TutorialState State
    {
        get { return _state; }
    }
    private Gamepad _gamepad = default;
    private const float INPUTLIMITTIME = 2;
    private float _leftStickInputTime = default;
    private bool _isInputLeftStick = false; 
    private float _rightStickInputTime = default;
    private bool _isInputRightStick = false;
    private float _rbInputTime = default;
    private bool _isPushLB = false;
    private readonly string FIREBUTTONNAME = "Fire";//撃つボタンの名前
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
                Debug.Log(shootdecoy.name);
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
                }

                if (_rightStickInputTime > INPUTLIMITTIME)
                {
                    _state = TutorialState.Move;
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
        }
    }
}
