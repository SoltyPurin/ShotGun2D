using UnityEngine;

public class Holefall : MonoBehaviour
{
    Animator _animator;
    GameObject _parent;
    private void Start()
    {
        _parent = gameObject.transform.parent.gameObject;
        _animator = _parent.GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Hole")
        {
            _animator.SetBool("_fallOut",true);
        }

    }
}
