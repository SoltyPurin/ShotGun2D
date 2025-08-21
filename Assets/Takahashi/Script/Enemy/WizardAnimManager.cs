using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WizardAnimManager : MonoBehaviour
{
    [SerializeField, Header("スプライト自身のアニメーター")]
    private Animator _animator = default;

    [SerializeField, Header("スクリプト取得")]
    private KeepDistanceMove _keepDistanceMove = default;

    private void Start()
    {
        _animator.SetBool("Move", false);
        _animator.SetBool("KnockBack", false);
    }

    private void FixedUpdate()
    {
        switch(_keepDistanceMove.EnemyState)
        {
            case EnemyState.move:
                AnimChange();
                break;

            case EnemyState.knockback:
                _animator.SetBool("KnockBack", true);
                _animator.SetBool("Move", false);
                break;

            case EnemyState.fall:
                _animator.SetBool("KnockBack", true);
                _animator.SetBool("Move", false);
                break;

            case EnemyState.Wait:
                _animator.SetBool("Move", false);
                _animator.SetBool("KnockBack", false);
                break;
        }
    }

    private void AnimChange()
    {
        switch (_keepDistanceMove.InitState)
        {
            case MoveState.Stop:
                _animator.SetBool("Move", false);
                _animator.SetBool("KnockBack", false);
                break;

            case MoveState.Approach:
                _animator.SetBool("Move", true);
                _animator.SetBool("KnockBack", false);
                break;

            case MoveState.Leave:
                _animator.SetBool("Move", true);
                _animator.SetBool("KnockBack", false);
                break;
        }
    }
}
