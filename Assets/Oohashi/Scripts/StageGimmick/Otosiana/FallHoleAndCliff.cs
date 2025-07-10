using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallHoleAndCliff : EntityFall
{
    //落とし穴に落ちたら操作不可能＋初期地点(0,0)に移動
    [SerializeField] private Animator _animator;
    [SerializeField] private CoinKeep _coinKeep = default;
    [SerializeField] private PlayerStateManager _playerStateManager = default;
    [SerializeField] private GameObject _playerObject = default;
    [SerializeField] private GameObject _playerImage = default;
    private readonly string HOLETAGNAME = "Hole";
    private readonly string CLIFFTAGNAME = "Cliff";
    [SerializeField, Header("リジッドボディを取得")]
    private Rigidbody2D _rigidbody2D = default;
    [SerializeField, Header("ショットガンの吹き飛び")]
    private PlayerKnockBack _knockBack = default;
    [SerializeField, Header("ダメージの吹き飛び")]
    private PlayerDamageKnockBack _damageKnockBack = default;
    [SerializeField, Header("SEマネージャー")]
    private SEManager _seManager = default;

    //---アニメーターのトリガー---//
    private readonly string FALLTRIGGER = "Fall";
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == HOLETAGNAME)
        {
            _rigidbody2D.simulated = false;
            _seManager.PlayDropSound();
            _knockBack.Fall();
            _damageKnockBack.Fall();
            transform.position = collision.gameObject.transform.position;
            _animator.SetTrigger(FALLTRIGGER);
            _coinKeep.ReduceCoin();
            _playerStateManager.FallState();
            StartCoroutine(MoveToRespawnPoint());
        }
        //else if (collision.gameObject.tag == CLIFFTAGNAME)
        //{
        //    FallMethod();
        //}
    }

    /// <summary>
    /// 落下メソッド
    /// </summary>
    public void FallMethod()
    {
        _rigidbody2D.simulated = false;
        _seManager.PlayDropSound();
        _knockBack.Fall();
        _damageKnockBack.Fall();
        _animator.SetTrigger(FALLTRIGGER);
        _coinKeep.ReduceCoin();
        _playerStateManager.FallState();
        if (this.gameObject.activeInHierarchy)
        {
            StartCoroutine(MoveToRespawnPoint());
        }
    }


    /// <summary>
    /// リスポーン座標に移動するコルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator MoveToRespawnPoint()
    {
        transform.SetParent(null);
        yield return new WaitForSeconds(2);
        _rigidbody2D.simulated = true;
        _damageKnockBack.ResetForce();
        _playerObject.transform.position = new Vector3(0, 0);
        _playerStateManager.NormalState();
    }

    public override void Fall()
    {
        FallMethod();
    }
}
