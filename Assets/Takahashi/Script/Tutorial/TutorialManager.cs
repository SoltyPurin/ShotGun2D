using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    private enum TutorialState
    {
        Phase1,
        Phase2,
        Phase3,
    }
    private TutorialState _state = TutorialState.Phase1;

    [SerializeField, Header("チュートリアルを終わらせるためのデコイ")]
    private GameObject _tutorialDecoy = default;

    //チュートリアルのフェーズ管理スクリプト
    private TutorialPhase1 _phase1 = default;
    private TutorialPhase2 _phase2 = default;

    private void Start()
    {
        _phase1 = GetComponent<TutorialPhase1>();
        _phase2 = GetComponent<TutorialPhase2>();
    }

    void FixedUpdate()
    {
        switch (_state)
        {
            case TutorialState.Phase1:

                if (_phase1.EndPhase())
                {
                    _phase2.StartPhase();
                    _state = TutorialState.Phase2;
                }

                break;

            case TutorialState.Phase2:

                if (_phase2.EndPhase())
                {
                    _phase2.HideCanvas();
                    _state = TutorialState.Phase3;
                }

                break;

            case TutorialState.Phase3:
                break;
        }
    }
}
