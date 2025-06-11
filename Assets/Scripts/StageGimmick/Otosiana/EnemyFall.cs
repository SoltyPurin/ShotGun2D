using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFall : MonoBehaviour
{
    private readonly string PLAYERTAGNAME = "Player";
    private readonly string ENEMYBULLETNAME = "EnemyBullet";
    private const float ANIMATIONPLAYTIME = 2;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        bool cantFallObject = collision.CompareTag(ENEMYBULLETNAME) || collision.CompareTag(PLAYERTAGNAME);
        if (!cantFallObject)
        {
            Animator animator = collision.GetComponent<Animator>();
            animator.SetBool("_fallOut", true);
            StartCoroutine(FallMethod(collision.gameObject));
        }
    }

    private IEnumerator FallMethod(GameObject collisionObject)
    {
        EnemyTakeDamage takeDamage = collisionObject.GetComponent<EnemyTakeDamage>();
        EnemyMove enemyMove = collisionObject.GetComponent<EnemyMove>();
        Animator enemyAnimator = collisionObject.GetComponent<Animator>();
        enemyAnimator.enabled = true;
        yield return new WaitForSeconds(ANIMATIONPLAYTIME);
        takeDamage.FallDamage();
        enemyMove.EnemyState = EnemyState.fall;
    }
}
