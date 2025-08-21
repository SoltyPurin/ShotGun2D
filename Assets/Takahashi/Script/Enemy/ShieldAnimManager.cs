using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldAnimManager : MonoBehaviour
{
    [SerializeField, Header("スプライト自身のアニメーター")]
    private Animator _animator = default;

    [SerializeField, Header("スクリプト取得")]
    private ArmorMove _armorMove = default;

    private void Start()
    {
        _animator.SetBool("Charge", false);
        _animator.SetBool("Move", false);
        _animator.SetBool("KnockBack", false);
    }

    private void FixedUpdate()
    {
        switch (_armorMove.EnemyState)
        {
            case EnemyState.move:
                AnimChange();
                break;

            case EnemyState.knockback:
                _animator.SetBool("KnockBack", true);
                _animator.SetBool("Charge", false);
                _animator.SetBool("Move", false);
                break;

            case EnemyState.fall:
                _animator.SetBool("KnockBack", true);
                _animator.SetBool("Charge", false);
                _animator.SetBool("Move", false);
                break;

            case EnemyState.Wait:
                _animator.SetBool("Charge", false);
                _animator.SetBool("Move", false);
                _animator.SetBool("KnockBack", false);
                break;
        }
    }

    private void AnimChange()
    {
        switch(_armorMove.InitState)
        {
            case ArmorState.Stop:
                _animator.SetBool("Charge", false);
                _animator.SetBool("Move", false);
                _animator.SetBool("KnockBack", false);
                break;

            case ArmorState.Rush:
                _animator.SetBool("Move", true);
                _animator.SetBool("Charge", false);
                _animator.SetBool("KnockBack", false);
                break;

            case ArmorState.Rotate:
                _animator.SetBool("Charge", true);
                _animator.SetBool("Move", false);
                _animator.SetBool("KnockBack", false);
                break;

            case ArmorState.Reservoir:
                _animator.SetBool("Charge", false);
                _animator.SetBool("Move", false);
                _animator.SetBool("KnockBack", false);
                break;
        }
    }
}
