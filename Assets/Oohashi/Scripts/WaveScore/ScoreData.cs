using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreData : MonoBehaviour
{
    private int _time = 0;
    private int _hitCount = 0;
    private int _combo = 0;

    public ScoreData(int timeScore, int hitCount, int combo)
    {
        _time = timeScore;
        _hitCount = hitCount;
        _combo = combo;
    }

    public void CalcScore()
    {

    }
}
