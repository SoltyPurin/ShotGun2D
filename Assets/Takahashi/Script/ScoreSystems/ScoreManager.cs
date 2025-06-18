using Palmmedia.ReportGenerator.Core.Reporting.Builders;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;


public class ScoreManager : MonoBehaviour
{
    [SerializeField, Header("取得系")]
    private WaveManager _waveManager = default;
    [SerializeField]
    private CoinKeep _coinKeep = default;
    [SerializeField]
    private Text _timeText = default;

    [SerializeField, Header("テキストの透明度")]
    private float _textAlpha = 0.5f;

    [HideInInspector]
    public float _scoreTimer = 0;

    private const int SCORE_MULTIPLE = 30;
    private float _minute = 0;
    private float _second = 0;
    private float _oldSecond = 0;

    [SerializeField, Header("タイム計測する？")]
    private bool _timerActive = true;

    #region シングルトン化
    [HideInInspector]
    public static ScoreManager _instance;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    private void Start()
    {
        //初期化
        _scoreTimer = 0;
        _minute = 0;
        _second = 0;
        _oldSecond = 0;

        if (!_timerActive)
        {
            _timeText.text = "";
        }
    }

    private void FixedUpdate()
    {
        if (_timerActive)
        {
            TimerChange();
        }
    }

    /// <summary>
    /// 時間計測&テキスト変更メソッド
    /// </summary>
    private void TimerChange()
    {
        //ウェーブ遷移中でない、もしくはウェーブが終わっていない間は時間を計測しテキストを変更
        if (_waveManager._canTransition && !_waveManager._listEnd)
        {
            _scoreTimer += Time.deltaTime;
            _second = _scoreTimer;

            if (_second >= 60.0f)
            {
                _minute++;
                _second = 0.0f;
            }

            if ((int)_second != (int)_oldSecond)
            {
                _timeText.text = _minute.ToString("00") + ":" + ((int)_second).ToString("00");
            }

            _oldSecond = _second;
        }
    }

    /// <summary>
    /// タイマーテキストの透明度を変えるメソッド
    /// </summary>
    /// <param name="cleanness">trueなら設定した透明度に変更、falseなら透明度をもとに戻す。</param>
    public void TextAlpha(bool cleanness)
    {
        if (!_timerActive)
        {
            return;
        }

        Color color = _timeText.color;

        if (cleanness)
        {
            color.a = _textAlpha;
            _timeText.color = color;
        }
        else
        {
            color.a = 1;
            _timeText.color = color;
        }
    }

    public float ScoreCalculation()
    {
        float score = Mathf.FloorToInt(_scoreTimer);
        return score;
    }
}
