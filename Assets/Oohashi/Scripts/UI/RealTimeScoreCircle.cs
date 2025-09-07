using DG.Tweening;
using Palmmedia.ReportGenerator.Core.Parser.Analysis;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField, Header("ダメージのスクリプト")]
    private PlayerDamageKnockBack _playerDamage = default;

    private float _decSpeed = 1;

    private RankState _rankState = default;

    /// ゲージの上がり幅、1が最大で0が最低
    [SerializeField, Header("上がり幅")]
    private float _rankGage = 1;

    private float _decValue = 0;

    private bool progress;

    public Action OnFinish;

    private float _sRankTime = 0;
    private float _aRankTime = 0;

    private float _baseDamage = 0;
    private float _initDamageRank = 0;

    private float _initTimeRank = 3;

    public void SetValue(float sRankRatio, float aRankRatio, float baseDamageCount)
    {
        Debug.Log("sランクは" + sRankRatio + ",Aランクは" + aRankRatio);
        _rankText.text = "S";
        _sRankTime = sRankRatio;
        _aRankTime = aRankRatio - sRankRatio;
        _decSpeed = _sRankTime;
        _baseDamage = baseDamageCount;
        _initDamageRank = 0;
        _initTimeRank = 3;
        _rankState = RankState.S;
        CancelTimer();
        StartTimer();
    }

    public void TakeDamage()
    {

        if (_playerDamage.DamageCount <= _baseDamage)
        {
            if (_playerDamage.DamageCount == _baseDamage)
            {
                _initDamageRank = 2;
            }
            else
            {
                _initDamageRank = 3;
            }
        }
        else
        {
            _initDamageRank = 1;
        }

        UpdateRankByScore((int)_initTimeRank, (int)_initDamageRank);

    }

    async Task Update()
    {
        if (progress)
        {
            _progressRing.fillAmount -= 1 / _decSpeed * Time.deltaTime;
            if (0 >= _progressRing.fillAmount)
            {
                switch (_rankState)
                {
                    case RankState.S:
                        _initTimeRank--;
                        _progressRing.fillAmount = 1;
                        _rankState = RankState.A;
                        _decSpeed = _aRankTime;
                        UpdateRankByScore((int)_initTimeRank, (int)_initDamageRank);
                        await Task.Delay((int)(_finishDelay * 1000));
                        break;

                    case RankState.A:
                        _progressRing.fillAmount = 0;
                        _initTimeRank--;
                        _rankState = RankState.B;
                        _decSpeed = 1;
                        UpdateRankByScore((int)_initTimeRank, (int)_initDamageRank);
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

    public void UpdateRankByScore(int timeRank, int damageRank)
    {
        int totalScore = timeRank + damageRank;
        Debug.Log("時間のランクは" + timeRank+"、被弾のランクは" + damageRank);
        if (totalScore >= 5)
        {
            _rankText.text = "S";
        }
        else if (totalScore >= 3)
        {
            _rankText.text = "A";
        }
        else
        {
            _rankText.text = "B";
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
