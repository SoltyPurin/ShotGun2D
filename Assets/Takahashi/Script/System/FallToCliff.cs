using UnityEngine;

public class FallToCliff : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision == null) return;

        EntityFall entityFall = collision.GetComponent<EntityFall>();
        if (entityFall == null) return;

        if (collision.CompareTag("Enemy") || collision.CompareTag("Boss") || collision.CompareTag("MediumArmor"))
        {
            EnemyTakeDamage enemyTakeDamage = collision.GetComponent<EnemyTakeDamage>();
            EnemyMove enemyMove = collision.GetComponent<EnemyMove>();
            if (enemyTakeDamage == null || enemyTakeDamage.EnemyHP < 0 || enemyMove.EnemyState != EnemyState.fall) return;
            entityFall.Fall();
        }
        else if (collision.CompareTag("Player"))
        {
            PlayerDamageKnockBack damage = collision.GetComponent<PlayerDamageKnockBack>();
            if(damage != null && damage.gameObject.activeInHierarchy)
            {
                damage.StartCoroutine("DamagePerformance");
            }
            entityFall.Fall();
        }

    }
}
