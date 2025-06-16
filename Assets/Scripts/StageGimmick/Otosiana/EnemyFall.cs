using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFall : MonoBehaviour
{
    private readonly string PLAYERTAGNAME = "Player";
    private readonly string ENEMYBULLETNAME = "EnemyBullet";

    private void OnCollisionEnter2D(Collision2D collision)
    {
        bool cantFallObject = collision.gameObject.CompareTag(ENEMYBULLETNAME) || collision.gameObject.CompareTag(PLAYERTAGNAME);
        if (!cantFallObject)
        {
            EnemyKnockBack enKnockback = collision.gameObject.GetComponent<EnemyKnockBack>();
            if (enKnockback.CanKnockBack)
            {
                collision.gameObject.transform.position = this.transform.position;
                Animator animator = collision.gameObject.GetComponent<Animator>();
                animator.enabled = true;
                animator.SetBool("_fallOut", true);
                EnemyTakeDamage takeDamage = collision.gameObject.GetComponent<EnemyTakeDamage>();
                takeDamage.FallDamage();
            }

        }

    }

}
