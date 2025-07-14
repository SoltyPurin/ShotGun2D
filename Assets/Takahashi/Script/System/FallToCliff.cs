using UnityEngine;

public class FallToCliff : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision == null) return;

        EntityFall entityFall = collision.GetComponent<EntityFall>();
        if (entityFall == null) return;

        //6î‘ÇÕEnemyÇÃÉåÉCÉÑÅ[î‘çÜ
        if (collision.gameObject.layer == 6)
        {
            Debug.Log("óéâ∫");
            EnemyTakeDamage enemyTakeDamage = collision.GetComponent<EnemyTakeDamage>();
            EnemyMove enemyMove = collision.GetComponent<EnemyMove>();
            //|| enemyMove.EnemyState != EnemyState.fall
            if (enemyTakeDamage == null || enemyTakeDamage.EnemyHP <= 0 ) return;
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
