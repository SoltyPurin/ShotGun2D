using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect : MonoBehaviour
{
    [SerializeField, Header("アニメーター")]
    private Animator _animator = default;

    public void StartAnim()
    {
        _animator.SetTrigger("Start");
    }

    public void DestroyThis()
    {
        Destroy(this.gameObject);
    }
}
