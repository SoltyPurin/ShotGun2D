using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreUIManager : MonoBehaviour
{
    [SerializeField, Header("ウェーブマネージャー")]
    private WaveManager _waveManager = default;

    [SerializeField,Header("合計スコア表示テキスト")]
    private Text _totalScoreText = default;

    [SerializeField, Header("スコア表示UI")]
    private GameObject _scorePrefab = default;

    [SerializeField,Header("項目用テキスト")]
    private Text[] _itemText = new Text[3];

    [SerializeField, Header("スコア用テキスト、上からタイム、緋弾、コンボ")]
    private Text[] _scoreText = new Text[3];

    [SerializeField,Header("項目の中身")]
    private string[] _itemTextContent = new string[3] { "Time...", "Hits Taken...", "MaxCombo..." };

    //タイムライン
    private PlayableDirector _scoreTimeLine = default;


    private void Start()
    {
        //for(int i = 0; i < _itemText.Length; i++)
        //{
        //    _itemText[i].text = " ";
        //}
        //_totalScoreText.text = " ";

        _scoreTimeLine = _scorePrefab.GetComponent<PlayableDirector>();

        _scorePrefab.SetActive(false);
    }

    /// <summary>
    /// ウェーブごとのスコア表示する
    /// </summary>
    /// <param name="time">時間のランク</param>
    /// <param name="damage">緋弾のランク</param>
    /// <param name="combo">コンボのランク</param>
    /// <param name="total">合計のランク</param>
    public void PopText(int time,int damage,int combo,string total)
    {
        if(_itemText == null)
        {
            return;
        }
        //for (int i = 0; i < _itemText.Length; i++)
        //{
        //    _itemText[i].text = _itemTextContent[i];
        //}
        _scoreText[0].text = CalcRank(time);
        _scoreText[1].text = CalcRank(damage);
        _scoreText[2].text = CalcRank(combo);
        _totalScoreText.text = total;

        _scorePrefab.SetActive(true);
        _scoreTimeLine.Play();
    }

    private string CalcRank(int score)
    {
        if (score >= 3)
        {
            return "S";
        }
        else if (score >= 2)
        {
            return "A";
        }
        else
        {
            return "B";
        }
    }

    public void HiddenText()
    {
        _scorePrefab.SetActive(false);
    }
}
