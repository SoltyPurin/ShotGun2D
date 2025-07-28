using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHoleFall : EntityFall
{
    //落とし穴に落ちたら操作不可能＋初期地点(0,0)に移動
    [SerializeField] private Animator _animator;
    [SerializeField] private SoulKeep _coinKeep = default;
    [SerializeField] private PlayerStateManager _playerStateManager = default;
    [SerializeField] private GameObject _playerObject = default;
    [SerializeField] private GameObject _playerImage = default;
    [SerializeField] private GameObject _dropCoinObject = default;
    [SerializeField, Header("リジッドボディを取得")]
    private Rigidbody2D _rigidbody2D = default;
    [SerializeField, Header("ショットガンの吹き飛び")]
    private PlayerKnockBack _knockBack = default;
    [SerializeField, Header("ダメージの吹き飛び")]
    private PlayerDamageKnockBack _damageKnockBack = default;
    [SerializeField, Header("SEマネージャー")]
    private SEManager _seManager = default;
    [SerializeField, Header("リスポーンのスクリプト")]
    private PlayerRespawn _respawn = default;

    //---アニメーターのトリガー---//
    private readonly string FALLTRIGGER = "Fall";



    /// <summary>
    /// リスポーン座標に移動するコルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator MoveToRespawnPoint()
    {
        transform.SetParent(null);
        yield return new WaitForSeconds(1.8f);
        _rigidbody2D.simulated = true;
        _damageKnockBack.ResetForce();
        _respawn.Respawn();
        _playerStateManager.NormalState();
    }

    /// <summary>
    /// 落下メソッド
    /// </summary>
    public override void Fall()
    {
        _rigidbody2D.simulated = false;
        _seManager.PlayDropSound();
        _knockBack.Fall();
        _damageKnockBack.Fall();
        _animator.SetTrigger(FALLTRIGGER);
        _coinKeep.ReduceCoin();
        _playerStateManager.FallState();
        StartCoroutine(MoveToRespawnPoint());
        int dropCoin = _coinKeep.UseFullSoul;
        if (_coinKeep.VStock >= 1)
        {
            dropCoin = 10;
            Debug.Log("コイン落ちた" + "枚");
        }
        for (int i = 0; i < dropCoin; i++)
        {
            GameObject coin = Instantiate(_dropCoinObject, transform.position, Quaternion.identity);
            coin.GetComponent<BoxCollider2D>().enabled = false;
            MoveCoin moveCoin = coin.GetComponent<MoveCoin>();
            if (moveCoin != null)
            {
                moveCoin.MoveStart();
            }
        }

    }
}
