using UnityEngine;

public enum PlayerState
{
    Normal,
    Ultimate,
    Fall
}


public class PlayerStateManager : MonoBehaviour
{
    private PlayerState _playerState = PlayerState.Normal;

    public PlayerState PlayerState
    {
        get { return _playerState; }
    }

    public void UltimateState()
    {
        _playerState = PlayerState.Ultimate;
    }

    public void NormalState()
    {
        _playerState = PlayerState.Normal;
    }

    public void FallState()
    {
        _playerState = PlayerState.Fall;
    }
}
