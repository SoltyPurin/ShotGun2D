using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialPhase1 : MonoBehaviour
{
    [SerializeField, Header("デコイ")]
    private GameObject _phase1Decoy = default;

    [SerializeField, Header("キャンバスのアニメーター")]
    private Animator _phase1canvasAnim = default;

    public bool EndPhase()
    {
        if(_phase1Decoy != null)
        {
            return false;
        }

        Debug.Log("フェーズ1終了");
        _phase1canvasAnim.SetTrigger("Hide");

        return true;
    }
}
