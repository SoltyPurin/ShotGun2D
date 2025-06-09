using UnityEngine;

public class Holefall : MonoBehaviour
{
    [SerializeField]private Animator _animator;
    [SerializeField] private CoinKeep _coinKeep = default;
    private readonly string HOLETAGNAME = "Hole";
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == HOLETAGNAME)
        {
            _animator.SetBool("_fallOut",true);
            _coinKeep.ReduceCoin();
        }
    }
}
