using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    private float _hitStopTimeScale = 0.1f;
    private float _returnTimeScaleTime = 0.5f;
    private float _hitStopMultiplier = 0.1f;
    public void HitStopMethod()
    {
        Time.timeScale = _hitStopTimeScale;
        StartCoroutine(ReturnTimeScale());
    }
    private IEnumerator ReturnTimeScale()
    {
        yield return new WaitForSecondsRealtime(_returnTimeScaleTime);
        Time.timeScale = 1;
    }
}
