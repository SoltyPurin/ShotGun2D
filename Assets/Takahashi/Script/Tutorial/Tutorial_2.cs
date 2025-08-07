using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 二番目のチュートリアル用のスクリプト
/// </summary>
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

    private CreateGround _createGround = default;

    private float _timer = 0.0f;
    private Gamepad _gamepad = default;


    void Start()
    {
        //ゲームパッドを取得
        if (Gamepad.current != null)
        {
            _gamepad = Gamepad.current;
        }
        _createGround = GetComponent<CreateGround>();
        //各種数値を初期化
        _timer = 0.0f;
        _slider.maxValue = _checkInputTime;
        _check.SetActive(false);
    }

    void Update()
    {
        //ゲームパッドが取得されていない場合はまた取得
        if (_gamepad == null)
        {
            _gamepad = Gamepad.current;
            return;
        }

        //switchで状態を管理
        switch (_state)
        {
            case State.Tutorial:
                //スティックの入力がある間だけタイマーを加算し、マックスになったら次のチュートリアルに遷移
                if (StickInput())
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

    /// <summary>
    /// スティックの入力がある場合はtrueを返すスクリプト
    /// </summary>
    /// <returns>スティックの入力があるならtrue,ないならfalse</returns>
    private bool StickInput()
    {
        if (_gamepad.leftStick.ReadValue() != Vector2.zero)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// タスククリア後次のチュートリアルに遷移するまでを管理するメソッド
    /// </summary>
    private void Transition()
    {
        if (_timer >= _transitionTime)
        {
            _timer = 0.0f;
            _createGround.GenerateGroundTile();
            StartCoroutine(DecoyDestroy());
            return;
        }

        _timer += Time.deltaTime;
    }

    private IEnumerator DecoyDestroy()
    {
        yield return new WaitForSeconds(0.1f);
        Destroy(_decoy);
    }
}
