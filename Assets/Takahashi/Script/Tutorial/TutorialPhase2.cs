using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class TutorialPhase2 : TutorialCountUpper
{
    [SerializeField, Header("フェーズ2のキャンバス")]
    private GameObject _phase2Canvas = default;

    [SerializeField, Header("デコイ")]
    private GameObject _phase2Decoy = default;

    [SerializeField, Header("矢印")]
    private GameObject _phase2Arrow = default;

    [SerializeField, Header("壁")]
    private GameObject _wall = default;

    [SerializeField, Header("敵の数")]
    private int _enemyCount = 0;

    [SerializeField, Header("仮")]
    private GameObject _decoy = default;

    private void Start()
    {
        _phase2Arrow.SetActive(false);
    }

    public void StartPhase()
    {
        _phase2Canvas.SetActive(true);
    }

    public override void CountDown()
    {
        _enemyCount--;

        if(_enemyCount <= 0)
        {
            _wall.SetActive(false);
            _phase2Arrow.SetActive(true);
        }
    }

    public void HideCanvas()
    {
        _phase2Canvas.SetActive(false);
    }

    public bool EndPhase()
    {
        if (_phase2Decoy != null)
        {
            return false;
        }

        Debug.Log("フェーズ2終了");
        Destroy(_decoy);
        return true;
    }
}
