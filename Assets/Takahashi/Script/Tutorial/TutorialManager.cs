using UnityEngine;

[System.Serializable]
class TutorialPhases
{
    [SerializeField] private TutorialPhase1 _phase1 = default;
    [SerializeField] private TutorialPhase2 _phase2 = default;
    [SerializeField] private TutorialPhase3 _phase3 = default;

    //参照用プロパティ
    public TutorialPhase1 Phase1 => _phase1;
    public TutorialPhase2 Phase2 => _phase2;
    public TutorialPhase3 Phase3 => _phase3;
}

public class TutorialManager : MonoBehaviour
{
    private enum TutorialState
    {
        Phase1,
        Phase2,
        Phase3,
        End,
    }
    private TutorialState _state = TutorialState.Phase1;

    [SerializeField, Header("終了用デコイ")]
    private GameObject _tutorialDecoy = default;

    [SerializeField, Header("チュートリアルのフェーズ")]
    private TutorialPhases Phases;

    void FixedUpdate()
    {
        switch (_state)
        {
            case TutorialState.Phase1:

                if (Phases.Phase1.EndPhase())
                {
                    Phases.Phase2.StartPhase();
                    _state = TutorialState.Phase2;
                }

                break;

            case TutorialState.Phase2:

                if (Phases.Phase2.EndPhase())
                {
                    Phases.Phase2.HideCanvas();
                    Phases.Phase3.PhaseStart();
                    _state = TutorialState.Phase3;
                }

                break;

            case TutorialState.Phase3:

                if (Phases.Phase3.EndPhase())
                {
                    Destroy(_tutorialDecoy);
                    _state = TutorialState.End;
                }

                break;

            case TutorialState.End:
                break;
        }
    }
}
