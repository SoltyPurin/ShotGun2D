using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyContactStone : MonoBehaviour
{
    [SerializeField] private EnemyKnockBack _enemyKnockBack = default;
    [SerializeField] private EnemyTakeDamage _takeDamage = default;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Stone"))
        {
            SetKnockBackStone stoneKnockBack = collision.gameObject.GetComponent<SetKnockBackStone>();
            if(stoneKnockBack.State == StoneState.KnockBack)
            {
                _enemyKnockBack.SetDirectionAndForce(collision.gameObject.transform.position, 2);
                _takeDamage.StartCoroutine("ContactStoneDeath");
            }
        }
    }
}
