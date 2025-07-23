using NUnit.Framework.Api;
using System.Collections;
using System.Collections.Generic;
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

    private int[] _scoreList = new int[0];
    public int[] ScoreList
    {
        get {  return _scoreList; }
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
        Debug.Log(_scoreList.Length);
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

        _scoreUIManager.PopText(timeScore, hitCount, combo, _total);

        _scoreList[_initListIndex] = _total;

        _initListIndex++;

        _total = 0;

        for(int i = 0; i < _scoreList.Length; i++)
        {
            Debug.Log(_scoreList[i]);
        }

    }
}
