using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreData : MonoBehaviour
{
    private int _total = 0;
    [SerializeField, Header("uiのマネージャー")]
    private ScoreUIManager _ui = default;

    [SerializeField, Header("スコアのUI")]
    private ScoreUIManager _scoreUIManager = default;

    public void SetScore(int timeScore, int hitCount, int combo)
    {

        _total = timeScore + hitCount + combo;

        _scoreUIManager.PopText(timeScore, hitCount, combo, _total);

    }
}
