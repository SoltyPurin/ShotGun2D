using System.Collections;
using UnityEngine;

public class Holefall : MonoBehaviour
{
    //落とし穴に落ちたら操作不可能＋初期地点(0,0)に移動
    [SerializeField]private Animator _animator;
    [SerializeField] private CoinKeep _coinKeep = default;
    [SerializeField] private PlayerStateManager _playerStateManager = default;
    [SerializeField] private GameObject _playerObject = default;
    [SerializeField] private GameObject _playerImage = default;
    private readonly string HOLETAGNAME = "Hole";
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == HOLETAGNAME)
        {
            _animator.SetBool("_fallOut", true);
            _coinKeep.ReduceCoin();
            _playerStateManager.FallState();
            StartCoroutine(MoveToRespawnPoint());
        }
    }

    private IEnumerator MoveToRespawnPoint()
    {
        yield return new WaitForSeconds(2);
        _animator.SetBool("_fallOut", false);
        transform.SetParent(null);
        _playerObject.transform.position = new Vector3(0, 0);
        _playerStateManager.NormalState();
    }
}
