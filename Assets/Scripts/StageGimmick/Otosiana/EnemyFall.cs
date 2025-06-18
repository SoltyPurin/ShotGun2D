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
            FallMethod(collision.gameObject);
        }
    }

    private void FallMethod(GameObject collision)
    {
        EnemyKnockBack enKnockback = collision.gameObject.GetComponent<EnemyKnockBack>();
        if (enKnockback.CanKnockBack)
        {
            Debug.Log(collision.name);
            enKnockback.Fall();
            collision.gameObject.transform.position = this.gameObject.transform.position;
            Animator animator = collision.gameObject.GetComponent<Animator>();
            animator.enabled = true;
            animator.SetTrigger("Fall");
            if (collision.gameObject.CompareTag("Stone"))
            {
                StartCoroutine(StoneDestroy(collision.gameObject));
            }
            else
            {
                EnemyTakeDamage takeDamage = collision.gameObject.GetComponent<EnemyTakeDamage>();
                takeDamage.FallDamage();
            }
        }
    }

    private IEnumerator StoneDestroy(GameObject hitObject)
    {
        yield return new WaitForSecondsRealtime(1);
        Destroy(hitObject.gameObject);
    }
}
