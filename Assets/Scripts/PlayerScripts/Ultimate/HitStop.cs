using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    //必殺技の時に視覚的にもっとわかりやすく
    //例、SF6のSA打つときのようにキャラクターに
    //この極端に短い停止時間の中に効果音を入れる
    private float _hitStopTimeScale = 0.0f;
    private float _returnTimeScaleTime = 0.1f;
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
