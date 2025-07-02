using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyContactStone : MonoBehaviour
{
    [SerializeField] protected EnemyKnockBack _enemyKnockBack = default;
    [SerializeField] protected EnemyTakeDamage _takeDamage = default;
    protected ComboCounter _counter;
    private void Start()
    {
        _counter = GameObject.FindWithTag("ComboCounter").GetComponent<ComboCounter>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Stone"))
        {
            ContactStoneMethod(collision.gameObject);
        }
    }

    public virtual void ContactStoneMethod(GameObject collision)
    {
        SetKnockBackStone stoneKnockBack = collision.GetComponent<SetKnockBackStone>();
        if (stoneKnockBack.State == StoneState.KnockBack)
        {
            _enemyKnockBack.SetDirectionAndForce(collision.transform.position, 2);
            _takeDamage.ContactStoneMethod();
            _counter.ComboPlus();
        }

    }
}
