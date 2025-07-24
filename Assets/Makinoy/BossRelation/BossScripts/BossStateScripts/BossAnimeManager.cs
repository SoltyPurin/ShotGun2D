using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAnimeManager : MonoBehaviour
{
    [SerializeField] private Animator _bossAnimator;

    public void PlayWalk() => _bossAnimator.SetTrigger("IsWalk");
    public void PlayJumpAtack() => _bossAnimator.SetTrigger("IsFall");
    public void PlaySpecialMove() => _bossAnimator.SetTrigger("IsSpecialMove");
    public void PlayStun() => _bossAnimator.SetTrigger("IsStun");
    public void ResetAllTriggers()
    {
        _bossAnimator.SetTrigger("IsWalk");
        _bossAnimator.ResetTrigger("IsFall");
        _bossAnimator.ResetTrigger("IsSpecialMove");
        _bossAnimator.ResetTrigger("IsStun");
    }
}
