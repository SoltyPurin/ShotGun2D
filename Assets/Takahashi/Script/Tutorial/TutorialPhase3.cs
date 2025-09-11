using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
class Phase3UIs
{
    #region [変数]
    [SerializeField, Header("メインキャンバス")]
    private GameObject _mainCanvas = default;

    [SerializeField, Header("キャンバス")]
    private GameObject _phase3Canvas = default;

    [SerializeField, Header("キャンバスのアニメーター")]
    private Animator _canvasAnimator = default;

    [SerializeField, Header("次へのボックス")]
    private GameObject _nextBox = default;

    [SerializeField, Header("テキスト")]
    private GameObject _text = default;

    [SerializeField, Header("次のテキスト")]
    private GameObject _nextText = default;
    #endregion

    #region [プロパティ]
    public GameObject MainCanvas => _mainCanvas;
    public GameObject Phase3Canvas => _phase3Canvas;
    public Animator CanvasAnimator => _canvasAnimator;
    public GameObject NextBox => _nextBox;
    public GameObject Text => _text;
    public GameObject NextText => _nextText;
    #endregion
}

public class TutorialPhase3 : TutorialCountUpper
{
    private enum Phase3State
    {
        Wait,
        First,
        Second,
        Active,
    }
    private Phase3State _state = Phase3State.Wait;

    [SerializeField, Header("UI（キャンバスなど）")]
    private Phase3UIs UIs;

    [SerializeField, Header("フェーズ3のデコイ")]
    private GameObject _phase3Decoy = default;

    [SerializeField, Header("待つ時間")]
    private float _waitTime = 2;

    [SerializeField, Header("敵の数")]
    private int _enemyCount = 0;

    private bool _isNext = false;
    private float _timer = 0.0f;
    private int _counter = 0;
    private Gamepad _gamePad;
    private SoulKeep _soulKeep = default;
    private InputPause _inputPause = default;

    private void Start()
    {
        //コントローラーがない場合はリターン
        if (Gamepad.current == null)
        {
            return;
        }

        _gamePad = Gamepad.current;

        _soulKeep = GameObject.FindWithTag("Player").GetComponent<SoulKeep>();
        _inputPause = GameObject.FindWithTag("Player").GetComponent<InputPause>();

        _timer = 0;
        _counter = _enemyCount;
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

                if (_isNext 
                        && Gamepad.current.aButton.wasPressedThisFrame
                        && !_inputPause.IsPauseing)
                {
                    UIs.NextBox.SetActive(false);
                    _isNext = false;
                    UIs.Text.SetActive(false);
                    UIs.NextText.SetActive(true);

                    _state = Phase3State.Second;
                }

                break;

            case Phase3State.Second:

                BoxActiveTimer();

                if (_isNext 
                        && Gamepad.current.aButton.wasPressedThisFrame
                        && !_inputPause.IsPauseing)
                {
                    UIs.Phase3Canvas.SetActive(false);
                    UIs.MainCanvas.SetActive(true);
                    Time.timeScale = 1;
                    _inputPause.CanChangeTimeScale = true;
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
        UIs.Phase3Canvas.SetActive(true);
        _inputPause.CanChangeTimeScale = false;
        Time.timeScale = 0;
    }

    private void BoxActiveTimer()
    {
        if(_timer >= _waitTime)
        {
            _isNext = true;
            UIs.NextBox.SetActive(true);
            _timer = 0;
            return;
        }

        _timer += Time.unscaledDeltaTime;
    }

    public override void CountDown()
    {
        _counter--;

        if(_counter <= 0)
        {
            Destroy(_phase3Decoy);
        }
    }

    public bool EndPhase()
    {
        if (_phase3Decoy != null)
        {
            return false;
        }

        UIs.CanvasAnimator.SetTrigger("Hide");
        return true;
    }
}
