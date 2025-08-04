using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private enum View
    {
        Front,
        Back,
    }

    [SerializeField, Header("正面のアニメーター")]
    private Animator _frontAnim = default;

    [SerializeField, Header("背面のアニメーター")]
    private Animator _backAnim = default;

    [SerializeField, Header("ソウルゲット時のエフェクト")]
    private Animator _soulGetEffect = default;

    private void Start()
    {
        _frontAnim.SetBool("KnockBack", false);
        _frontAnim.SetBool("Run", false);
        _frontAnim.SetBool("Wait", false);
        _backAnim.SetBool("KnockBack", false);
        _backAnim.SetBool("Run", false);
        _backAnim.SetBool("Wait", false);
    }

    public void Wait()
    {
        _frontAnim.SetBool("Run", false);
        _frontAnim.SetBool("KnockBack", false);
        _backAnim.SetBool("Run", false);
        _backAnim.SetBool("KnockBack", false);
    }

    public void Run(float Speed)
    {
        _frontAnim.SetBool("Run", true);
        _backAnim.SetBool("Run", true);
        _frontAnim.SetFloat("RunSpeed", Speed);
        _backAnim.SetFloat("RunSpeed", Speed);
    }

    public void KnockBack()
    {
        _frontAnim.SetBool("KnockBack", true);
        _backAnim.SetBool("KnockBack", true);
    }

    public void SoulGet()
    {
        _soulGetEffect.SetTrigger("Get");
        _frontAnim.SetTrigger("Damage");
        _backAnim.SetTrigger("Damage");
    }
}