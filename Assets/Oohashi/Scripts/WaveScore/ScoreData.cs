using NUnit.Framework.Api;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ScoreData : MonoBehaviour
{
    private ScoreData _scoreData = default;

    private int _total = 0;
    [SerializeField, Header("uiのマネージャー")]
    private ScoreUIManager _ui = default;

    [SerializeField, Header("スコアのUI")]
    private ScoreUIManager _scoreUIManager = default;

    [SerializeField,Header("ウェーブマネージャー")]
    private WaveManager _waveManager = default;

    [SerializeField, Header("合計Sランクの点数")]
    private int _sRankValue = 7;
    [SerializeField, Header("合計Aランクの点数")]
    private int _aRankValue = 5;


    private int[] _scoreList = new int[0];
    public int[] ScoreList
    {
        get {  return _scoreList; }
    }

    private string[] _scoreCharList = new string[0];
    public string[] ScoreCharList
    {
        get { return _scoreCharList; }
    }

    private int _initListIndex = 0;

    private int _maxCombo = 0;
    public int MaxCombo
    {
        get { return _maxCombo; }
    }

    private int _damageTakenCount = 0;
    public int DamageTakenCount
    {
        get { return _damageTakenCount;}
    }

    private void Awake()
    {
        if(_scoreData == null)
        {
            _scoreData = new ScoreData();
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    private void Start()
    {
        _scoreList = new int[_waveManager.WaveList.Count];
        _scoreCharList = new string[_waveManager.WaveList.Count];
    }

    public void SaveMaxCombo(int maxCombo)
    {
        _maxCombo = maxCombo;
    }

    public void TakeDamageCountPlus()
    {
        _damageTakenCount++;
    }

    public void SetScore(int timeScore, int hitCount, int combo)
    {

        _total = timeScore + hitCount + combo;

        if(_total >= _sRankValue)
        {
            _scoreCharList[_initListIndex] = "S";
        }
        else if(_total >= _aRankValue)
        {
            _scoreCharList[_initListIndex] = "A";
        }
        else
        {
            _scoreCharList[_initListIndex] = "B";
        }

        _scoreList[_initListIndex] = _total;

        _scoreUIManager.PopText(timeScore, hitCount, combo, _scoreCharList[_initListIndex]);


        _initListIndex++;

        _total = 0;

    }
}
