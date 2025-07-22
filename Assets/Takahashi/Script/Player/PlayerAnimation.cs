using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField, Header("正面のアニメーター")]
    private Animator _frontAnim = default;

    [SerializeField, Header("背面のアニメーター")]
    private Animator _backAnim = default;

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
}
