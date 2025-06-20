using UnityEngine;

public enum PlayerState
{
    Normal,
    KnockBack,
    Ultimate,
    Fall
}


public class PlayerStateManager : MonoBehaviour
{
    private PlayerState _playerState = PlayerState.Normal;

    private void Update()
    {
        Debug.Log(_playerState);
    }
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

    public void KnockBackingState()
    {
        _playerState = PlayerState.KnockBack;
    }
}
