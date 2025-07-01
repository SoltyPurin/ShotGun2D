using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFallToCliff : MonoBehaviour
{
    //落とし穴に落ちたら操作不可能＋初期地点(0,0)に移動
    [SerializeField] protected Animator _animator;
    [SerializeField] protected EnemyTakeDamage _enemyTakeDamage = default;
    private readonly string CLIFFTAGNAME = "Cliff";
    //[SerializeField, Header("リジッドボディを取得")]
    //private Rigidbody2D _rigidbody2D = default;
    protected SEManager _seManager = default;
    protected PlayTheBombEffect _bombEffect = default; //爆発エフェクト


    private void Start()
    {
        _bombEffect = GameObject.FindWithTag("EffectManager").GetComponent<PlayTheBombEffect>();
        _seManager = GameObject.FindWithTag("SEManager").GetComponent<SEManager>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == CLIFFTAGNAME)
        {
            FallMethod();
            _animator.enabled = true;
        }
    }

    /// <summary>
    /// 死亡処理及びアニメーションとSE再生
    /// </summary>
    public virtual void FallMethod()
    {
        _seManager.PlayDropSound();
        _animator.SetTrigger("Fall");
        _enemyTakeDamage.FallDamage();
    }
}
