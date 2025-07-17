using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreData : MonoBehaviour
{
    private int _total = 0;
    [SerializeField, Header("uiのマネージャー")]
    private WaveUIManager _ui = default;

    [SerializeField, Header("Sランクの点数")]
    private int _sRankValue = 7;
    [SerializeField, Header("Aランクの点数")]
    private int _aRankValue = 5;

    public void SetScore(int timeScore, int hitCount, int combo)
    {

        _total = timeScore + hitCount + combo;

        if(_total >= _sRankValue)
        {
            _ui.PopRank("S");
            //Sランク
        }
        else if(_total >= _aRankValue)
        {
            _ui.PopRank("A");
            //Aランク
        }
        else
        {
            _ui.PopRank("B");
            //Bランク
        }
    }
}
