using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum StoneState
{
    Normal,
    KnockBack
}
public class SetKnockBackStone : EnemyKnockBack
{
    //以下の編集者 清水 09/08----------------------------------------
    [SerializeField, Header("アニメータ")]
    private Animator animator = default;
    //------------------------------------------------------------

    [SerializeField] private float _forceDivision = 0.6f;
    private StoneState _state = StoneState.Normal;
    public StoneState State
    {
        get { return _state; }
    }
    public override void KnockBackMethod()
    {
        if (_force > 0)
        {
            _state = StoneState.KnockBack;
            _force -= _forceDivision;
        }
        else
        {
            _state = StoneState.Normal;
            _force = 0;
        }
        transform.position += (Vector3)_blowAwayDirection * _force * Time.fixedDeltaTime;
    }

    //以下の編集者 清水 09/08
    void Update()
    {
        print("飛んでった");
        if (_state == StoneState.KnockBack)
        {
            //清水 09/08 左右に分けたい
            animator.SetBool("Run_Right", true);
            //animator.SetBool("Run_Left", true);
        }
        else
        {
            animator.SetBool("Run_Right", false);
            //animator.SetBool("Run_Left", false);
        }
    }
}
