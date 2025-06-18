using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFallToCliff : MonoBehaviour
{
    //落とし穴に落ちたら操作不可能＋初期地点(0,0)に移動
    [SerializeField] private Animator _animator;
    [SerializeField] private EnemyTakeDamage _enemyTakeDamage = default;
    private readonly string CLIFFTAGNAME = "Cliff";
    //[SerializeField, Header("リジッドボディを取得")]
    //private Rigidbody2D _rigidbody2D = default;
    private SEManager _seManager = default;

    private void Start()
    {
        _seManager = GameObject.FindWithTag("SEManager").GetComponent<SEManager>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == CLIFFTAGNAME)
        {
            //_rigidbody2D.simulated = false;
            _seManager.PlayDropSound();
            _animator.SetTrigger("Fall");
            _enemyTakeDamage.FallDamage();
        }
    }
}
