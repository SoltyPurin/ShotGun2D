using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreUIManager : MonoBehaviour
{
    [SerializeField,Header("合計スコア表示テキスト")]
    private Text _totalScoreText = default;
    [SerializeField,Header("項目用テキスト")]
    private Text[] _itemText = new Text[3];

    [SerializeField, Header("スコア用テキスト、上からタイム、緋弾、コンボ")]
    private Text[] _scoreText = new Text[3];

    [SerializeField,Header("項目の中身")]
    private string[] _itemTextContent = new string[3] { "Time...", "Hits Taken...", "MaxCombo..." };

    [SerializeField,Header("スコアを表示する時間")]
    private float _scoreDisplayTime = 3.0f;


    [SerializeField, Header("合計Sランクの点数")]
    private int _sRankValue = 7;
    [SerializeField, Header("合計Aランクの点数")]
    private int _aRankValue = 5;




    private void Start()
    {
        for(int i = 0; i < _itemText.Length; i++)
        {
            _itemText[i].text = " ";
        }
        _totalScoreText.text = " ";
    }

    /// <summary>
    /// ウェーブごとのスコア表示する
    /// </summary>
    /// <param name="time">時間のランク</param>
    /// <param name="damage">緋弾のランク</param>
    /// <param name="combo">コンボのランク</param>
    /// <param name="total">合計のランク</param>
    public void PopText(int time,int damage,int combo,int total)
    {
        if(_itemText == null)
        {
            return;
        }
        for (int i = 0; i < _itemText.Length; i++)
        {
            _itemText[i].text = _itemTextContent[i];
        }
        _scoreText[0].text = CalcRank(time);
        _scoreText[1].text = CalcRank(damage);
        _scoreText[2].text = CalcRank(combo);
        _totalScoreText.text = CalcTotal(total);

        StartCoroutine(HiddenText());
    }

    private string CalcTotal(int total)
    {
        if(total >= _sRankValue)
        {
            return "S";
        }else if (total >= _aRankValue)
        {
            return "A";
        }
        else
        {
            return "B";
        }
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
    public IEnumerator HiddenText()
    {
        yield return new WaitForSeconds(_scoreDisplayTime);
        for (int i = 0; i < _itemText.Length; i++)
        {
            _itemText[i].text = " ";
            _scoreText[i].text = " ";
        }
        _totalScoreText.text = " ";
    }
}
