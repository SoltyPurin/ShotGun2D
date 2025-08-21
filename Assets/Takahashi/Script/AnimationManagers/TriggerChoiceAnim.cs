using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerChoiceAnim : MonoBehaviour
{
    [SerializeField, Header("親のアニメーター")]
    private Animator _parentAnimator = default;

    public void TriggerToChoice1()
    {
        _parentAnimator.SetTrigger("1");
    }

    public void TriggerToChoice2()
    {
        _parentAnimator.SetTrigger("2");
    }

    public void TriggerToChoice3()
    {
        _parentAnimator.SetTrigger("3");
    }
}
