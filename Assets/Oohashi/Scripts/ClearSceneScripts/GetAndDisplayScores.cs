using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetAndDisplayScores : MonoBehaviour
{
    //sランクを取るのに必要な点数、ウェーブ数から求める
    private int _sRankValue = 0;
    //aランクを取るのに必要な点数
    private int _aRankValue = 0;
    [SerializeField, Header("Sランクを取るのに必要な割合")]
    private float _sRankRatio = 7;
    [SerializeField,Header("Aランクを取るのに必要な割合")]
    private float _aRankRatio = 4;

    [SerializeField, Header("スコア表示をするテキスト")]
    private Text _totalScoreShowText = default;

    private int _maxPoint = 9;
    private ScoreData _scoreData = default;

    private readonly string SCOREDATA = "WaveScore";

    private int _scoreSize = 0;

    private int _totalScore = 0;

    private void Start()
    {
        _sRankRatio /= 0.1f;
        _scoreData = GameObject.FindWithTag(SCOREDATA).GetComponent<ScoreData>();
        _scoreSize = _scoreData.ScoreList.Length;
        _sRankValue = (int)Mathf.Floor(_scoreSize * _maxPoint * _sRankRatio);
        _aRankValue = (int)Mathf.Floor(_scoreSize * _maxPoint * _aRankRatio);
        for (int i =0; i < _scoreSize; i++)
        {
            _totalScore += _scoreData.ScoreList[i];
        }

        if(_totalScore >= _sRankValue)
        {
            _totalScoreShowText.text = "S";
        }
        else if( _totalScore >= _aRankValue)
        {
            _totalScoreShowText.text = "A";
        }
        else
        {
            _totalScoreShowText.text = "B";
        }
    }
}
