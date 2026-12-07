using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAiming : MonoBehaviour
{
    [SerializeField, Header("減算中かどうかを取得する")]
    private InputPlayerShot _inputShot = default;
    //右スティックの入力値を代入するための変数
    private Vector2 _rightStickInput;
    //ゲームパッドの変数
    private Gamepad _gamePad;
    [Header("プレイヤーのオブジェクト取得")]
    [SerializeField] private GameObject _playerObject = default;
    [SerializeField, Header("Lerpの補正値")]
    private float _correctionValue = 1f;
    //方向を代入する変数
    private Vector3 _direction = default;

    public Vector3 Direction
    {
        get { return _direction; } //directionを取得できるようにする
    }
    [Header("撃ってないときの向いてる方向表示")]
    [SerializeField] private ShootShape _shape = default;
    //前見てた方向を保存
    private Vector3 _prevDirection = default;

    private PlayerStateManager _state;

    private bool _useMouseAim = false;
    private Vector2 _lastMousePosition;
    private bool _hasMousePositionInitialized = false;

    private const float StickDeadZoneSqr = 0.04f; // 0.2^2
    private const float MouseMoveThresholdSqr = 9f; // 3px以上動いたらマウス操作とみなす


    private void Awake()
    {
        ////コントローラーが接続されてなければ早期リターン
        //if(Gamepad.current == null || _playerObject == null) 
        //{
        //    return;
        //}
        _gamePad = Gamepad.current;//ゲームパッド型の変数に現在のコントローラーを代入
        //2つの変数に最初の方向を設定
        _direction = Vector3.right; 
        _prevDirection = Vector3.right;
        _state = GetComponent<PlayerStateManager>();
    }



    private void Update()
    {
        if (_state.PlayerState == PlayerState.Movie)
        {
            return;
        }
        if (!_inputShot.IsAlive)
        {
            return;
        }
        InputAiming(); //エイムのメソッド呼び出し
        UpdateLocalAimDirection();
        _direction = _prevDirection;
        ApplyAimVisuals(_prevDirection, immediate: true);
    }

    private void InputAiming()
    {
        Vector2 stickInput = _gamePad != null ? _gamePad.rightStick.ReadValue() : Vector2.zero;

        if (stickInput.sqrMagnitude > StickDeadZoneSqr)
        {
            _rightStickInput = stickInput;
            _lastMousePosition = _rightStickInput;
            _useMouseAim = false;
            SyncMousePosition();
            return;
        }

        _rightStickInput = Vector2.zero;

        // 左スティックやトリガー等のコントローラー操作があった場合もマウスエイムを解除する
        if (IsOtherGamepadInputActive(_gamePad))
        {
            _useMouseAim = false;
            SyncMousePosition();
            return;
        }
        // マウスが一定距離以上動いたときだけマウスエイムへ切り替える
        Vector2 currentMousePos = GetMousePosition();
        if (!_hasMousePositionInitialized)
        {
            _lastMousePosition = currentMousePos;
            _hasMousePositionInitialized = true;
            return;
        }

        if (!_useMouseAim)
        {
            if ((currentMousePos - _lastMousePosition).sqrMagnitude > MouseMoveThresholdSqr)
            {
                _useMouseAim = true;
                _lastMousePosition = currentMousePos;
            }
        }
        else
        {
            _lastMousePosition = currentMousePos;
        }
        //Debug.Log("")
        //右スティックの入力値がゼロチェック値よりでかければ実行
    }

    private Vector2 GetMousePosition()
    {
        return Mouse.current != null
            ? Mouse.current.position.ReadValue()
            : (Vector2)Input.mousePosition;
    }
    private bool IsOtherGamepadInputActive(Gamepad gamepad)
    {
        if (gamepad == null) return false;

        return gamepad.leftStick.ReadValue().sqrMagnitude > StickDeadZoneSqr
            || gamepad.rightTrigger.ReadValue() > 0.2f
            || gamepad.leftTrigger.ReadValue() > 0.2f
            || gamepad.rightShoulder.isPressed
            || gamepad.leftShoulder.isPressed
            || gamepad.buttonSouth.isPressed
            || gamepad.buttonEast.isPressed
            || gamepad.buttonWest.isPressed
            || gamepad.buttonNorth.isPressed;
    }

    private void SyncMousePosition()
    {
        _lastMousePosition = GetMousePosition();
        _hasMousePositionInitialized = true;
    }

    private void ApplyAimVisuals(Vector3 aimDir, bool immediate)
    {
        if (_playerObject == null || aimDir.sqrMagnitude <= 0.001f) return;

        _playerObject.transform.localPosition = Vector3.zero;
        float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        if (immediate)
        {
            _playerObject.transform.rotation = targetRotation;
        }
        else
        {
            float smoothRate = Mathf.Max(1f, _correctionValue) * 35f;
            float t = 1f - Mathf.Exp(-smoothRate * Time.deltaTime);
            _playerObject.transform.rotation = Quaternion.Slerp(_playerObject.transform.rotation, targetRotation, t);
        }

        if (_shape != null)
        {
            _shape.NotShootTimeDirection = aimDir;
        }
    }
    private void UpdateLocalAimDirection()
    {
        if (!_useMouseAim)
        {
            if (_rightStickInput.sqrMagnitude > StickDeadZoneSqr)
            {
                _prevDirection = new Vector3(_rightStickInput.x, _rightStickInput.y, 0f).normalized;
            }
            return;
        }

        if (Camera.main == null) return;

        Vector2 mousePos = GetMousePosition();
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, Mathf.Abs(Camera.main.transform.position.z - transform.position.z)));
        Vector3 diff = worldMousePos - transform.position;
        diff.z = 0f;
        if (diff.sqrMagnitude > 0.01f)
        {
            _prevDirection = diff.normalized;
        }
    }


    private void FixedUpdate()
    {
        //if (_rightStickInput.sqrMagnitude > 0.04f) // ゼロチェック（小さい揺れ無視）
        //{
        //    Quaternion pRotate = _playerObject.transform.rotation;
        //    //右スティックのベクトルを角度に変換する
        //    float angle = Mathf.Atan2(_rightStickInput.y, _rightStickInput.x) * Mathf.Rad2Deg;
        //    //オイラー角をクオータニオンに変換する
        //    Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        //    //Lerpで線形補正を行い滑らかに回転させる
        //    _playerObject.transform.rotation = Quaternion.Lerp(pRotate, targetRotation, _correctionValue);
        //    //方向変数に右スティックの入力値を正規化して代入
        //    _direction = new Vector3(_rightStickInput.x, _rightStickInput.y, 0).normalized;
        //    //前の見てる方向に現在の見てる方向を代入するs
        //    _prevDirection = _direction;
        //    //射撃方向の設定
        //    _shape.NotShootTimeDirection = _direction;
        //}
        //else
        //{
        //    //なにも入力してないときは前回の方向を設定
        //    _shape.NotShootTimeDirection = _prevDirection;
        //}

    }
}
