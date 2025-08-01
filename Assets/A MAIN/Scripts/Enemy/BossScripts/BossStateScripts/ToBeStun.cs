using UnityEngine;

public class ToBeStun : MonoBehaviour
{
    [SerializeField]
    BossStateManagement _stateManagement = default;
    public void BeStun()
    {
        _stateManagement._currentState = BossStateManagement.BossState.Stun;
    }
}
