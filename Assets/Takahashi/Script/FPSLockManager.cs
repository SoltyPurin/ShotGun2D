using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPSLockManager : MonoBehaviour
{
    private void Awake()
    {
        // Vsync Count ‚ğ 0‚É‚·‚é‚±‚Æ‚É‚æ‚èAFPS ‚ğŒÅ’è‚Å‚«‚é‚æ‚¤‚É‚È‚é
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
}
