using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetAndDisplayScores : MonoBehaviour
{
    private ScoreData _scoreData = default;

    private readonly string SCOREDATA = "WaveScore";

    [SerializeField,Header("ウェーブのテキストを入れる配列")]
    private List<Text> _waveScores = new List<Text>();

    private void Start()
    {
        _scoreData = GameObject.FindWithTag(SCOREDATA).GetComponent<ScoreData>();
        for(int i =0; i < _waveScores.Count; i++)
        {
            if (_scoreData.ScoreList[i] >= 7)
            {
                _waveScores[i].text = "S";
            }
            else if (_scoreData.ScoreList[i] >= 5)
            {
                _waveScores[i].text = "A";
            }
            else
            {
                _waveScores[i].text = "B";
            }
        }
    }
}
