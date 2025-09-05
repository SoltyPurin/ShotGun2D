using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;
using System.Threading.Tasks;

public class RealTimeScoreCircle : MonoBehaviour
{
    private enum RankState
    {
        S,
        A,
        B,
    }
    [SerializeField, Header("回転体のイメージ")]
    private Image _progressRing = default;
    [SerializeField, Header("終了時間のディレイ")]
    public float _finishDelay = 1.0f;
    [SerializeField, Header("ランク表示のテキスト")]
    private Text _rankText = default;

    private float _decSpeed = 1;

    private RankState _rankState =  default;

    /// ゲージの上がり幅、1が最大で0が最低
    [SerializeField, Header("上がり幅")]
    private float _rankGage = 1;

    private float _decValue = 0;

    private bool progress;

    public Action OnFinish;

    private float _sRankTime = 0;
    private float _aRankTime = 0;

    public void SetValue(float sRankRatio,float aRankRatio)
    {
        Debug.Log("sランクは" + sRankRatio + ",Aランクは" + aRankRatio);
        _rankText.text = "S";
        _sRankTime = sRankRatio;
        _aRankTime = aRankRatio- sRankRatio;
        _decSpeed = _sRankTime;
        _rankState = RankState.S;
        CancelTimer();
        StartTimer();
    }

    async Task Update()
    {
                if (progress)
                {
                    _progressRing.fillAmount -= 1 / _decSpeed * Time.deltaTime;
                    if (0 >= _progressRing.fillAmount)
                    {
                switch (_rankState )
                {
                    case RankState.S:
                        _progressRing.fillAmount = 1;
                        _rankState = RankState.A;
                        _decSpeed = _aRankTime;
                        _rankText.text = "A";
                        await Task.Delay((int)(_finishDelay * 1000));
                        break;

                    case RankState.A:
                        _progressRing.fillAmount = 0; 
                        _rankState = RankState.B;
                        _decSpeed = 1; 
                        _rankText.text = "B";
                        await Task.Delay((int)(_finishDelay * 1000));
                        progress = false;
                        OnFinish?.Invoke();
                        break;

                    default:
                        break;
                }
                    }

        }
    }

    public void StartTimer()
    {
        progress = true;
    }

    public void CancelTimer()
    {
        _progressRing.fillAmount = 1;
        progress = false;
    }

}
