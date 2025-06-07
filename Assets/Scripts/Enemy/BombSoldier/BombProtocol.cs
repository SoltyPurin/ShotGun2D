using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombProtocol : MonoBehaviour
{
    private bool _isBlowing = false;    //吹き飛び中か判定
    public bool IsBlowing
    {
        set { _isBlowing = value; } //ノックバックのスクリプトからいじる
    }

    [Header("爆発時にプレイヤーを吹き飛ばす力")]
    [SerializeField] private float _bombPower = 5f;
    [Header("爆発時に敵に与えるダメージ")]
    [SerializeField] private float _bombEnemyPower = 5f;

    private readonly string PLAYERTAGNAME = "Player";

    private readonly string ENEMYTAGNAME = "Enemy";

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(PLAYERTAGNAME))
        {
            PlayerDamageKnockBack knockback = collision.gameObject.GetComponent<PlayerDamageKnockBack>();
            if (knockback != null)
            {
                Vector3 direction = (this.transform.position - collision.transform.position).normalized;
                knockback.SetDirection(direction, _bombPower);
            }
        }

        bool canBomb = _isBlowing && collision.gameObject.CompareTag(ENEMYTAGNAME);
        if (canBomb)
        {
            Debug.Log("敵の爆発");
            BombCircleCheck();
        }
    }

    public void BombCircleCheck()
    {
        float t = Mathf.Clamp01(_bombEnemyPower / 2f);
        float radius = Mathf.Lerp(10f, 3f, t);
        float maxAngle = Mathf.Lerp(5f, 90f, t);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            Vector2 directionToTarget = (hit.transform.position - transform.position).normalized;
            Vector2 forward = Vector2.right;
            float angle = Vector2.Angle(forward, directionToTarget);
                GameObject hitObject = hit.gameObject;
                EnemyKnockBack knockback = hitObject.GetComponent<EnemyKnockBack>();
                EnemyTakeDamage takeDamage = hitObject.GetComponent<EnemyTakeDamage>();
                if (knockback != null)
                {
                    knockback.SetDirectionAndForce((Vector2)transform.position, _bombEnemyPower);
                    takeDamage.TakeDamege(_bombEnemyPower);
            }
        }
    }


    private void OnDrawGizmos()
    {
        float t = Mathf.Clamp01(_bombEnemyPower / 2f);
        float radius = Mathf.Lerp(10f, 3f, t);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);

    }

}
