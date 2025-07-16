using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreData : MonoBehaviour
{
    private float _time = 0;
    private int _hitCount = 0;
    private int _combo = 0;

    public ScoreData(float time, int hitCount, int combo)
    {
        _time = time;
        _hitCount = hitCount;
        _combo = combo;
    }
}
