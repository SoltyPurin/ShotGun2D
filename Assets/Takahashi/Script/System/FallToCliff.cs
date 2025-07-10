using UnityEngine;

public class FallToCliff : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision == null) return;

        EntityFall entityFall = collision.GetComponent<EntityFall>();
        if (entityFall == null) return;

        if (collision.CompareTag("Enemy") && collision.CompareTag("Boss") && collision.CompareTag("MediumArmor"))
        {
            EnemyTakeDamage enemyTakeDamage = collision.GetComponent<EnemyTakeDamage>();
            if (enemyTakeDamage == null || enemyTakeDamage.EnemyHP <= 0) return;
        }

        entityFall.Fall();
    }
}
