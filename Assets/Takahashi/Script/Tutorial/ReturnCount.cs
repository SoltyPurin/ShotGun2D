using UnityEngine;

public class ReturnCount : MonoBehaviour
{
    [SerializeField, Header("Žæ“¾Œn")]
    public TutorialCountUpper _countUpper = default;

    private void OnDestroy()
    {
        _countUpper.CountDown();
    }
}
