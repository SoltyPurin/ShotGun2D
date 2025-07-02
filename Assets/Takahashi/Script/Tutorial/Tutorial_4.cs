using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 四番目のチュートリアル用のスクリプト
/// </summary>
public class Tutorial_4 : TutorialCountUpper
{
    private enum State
    {
        Tutorial,
        Transition,
    }
    private State _state = State.Tutorial;

    [SerializeField, Header("コイン増量サービス")]
    private CoinKeep _coinKeep = default;

    [SerializeField, Header("敵の数")]
    private int _enemyCount = 0;

    [SerializeField, Header("デコイ")]
    private GameObject _decoy = default;

    [SerializeField, Header("Slider")]
    private Slider _slider = default;

    [SerializeField, Header("チェックマーク")]
    private GameObject _check = default;

    [SerializeField, Header("達成から遷移にかかる時間")]
    private float _transitionTime = 2.0f;

    private float _timer = 0.0f;
    private int _enemyCounter = 0;

    void Start()
    {
        //各種数値の初期化＋スクリプトの取得
        _coinKeep = GameObject.FindGameObjectWithTag("Player").GetComponent<CoinKeep>();
        _enemyCounter = _enemyCount;
        _timer = 0.0f;
        _slider.maxValue = _enemyCounter;
        _check.SetActive(false);
    }

    private void FixedUpdate()
    {
        //switchで状態を管理
        switch (_state)
        {
            case State.Tutorial:
                if(_coinKeep.UsefullCoin < 10)
                {
                    _coinKeep.AdditionCoin();
                }
                break;

            case State.Transition:
                Transition();
                break;
        }
    }

    /// <summary>
    /// 敵が死んだ時に値を増やし、スライダーを調整するメソッド
    /// </summary>
    public override void CountDown()
    {
        _enemyCounter--;
        _slider.value++;

        if (_enemyCounter <= 0)
        {
            _check.SetActive(true);
            _state = State.Transition;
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
            Destroy(_decoy);
            return;
        }

        _timer += Time.deltaTime;
    }
}
