using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UltimateShot : MonoBehaviour
{
    [SerializeField] PlayerAiming _playerAiming = default;
    [SerializeField] private CoinKeep _coinKeep = default;
    [SerializeField] private PlayerStateManager _stateManager = default;
    public void UltimateShotProtocol()
    {
        _coinKeep.UseUltimate();
        float radius = 12f;       // 射程固定
        float maxAngle = 45f;     // 前方45度以内だけ
        float force = 2.5f;        // 高威力（吹き飛ばし力）

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            Vector2 directionToTarget = (hit.transform.position - transform.position).normalized;
            Vector2 forward = _playerAiming.Direction;
            float angle = Vector2.Angle(forward, directionToTarget);
            if (angle <= maxAngle / 2)
            {
                GameObject hitObject = hit.gameObject;
                if (!hitObject.CompareTag("Armor"))
                {
                    NormalHitObject(hitObject, force);
                }
                else
                {
                    ArmorHitObject(hitObject, force);
                }
            }
        }
    }

    private void NormalHitObject(GameObject hitObject, float force)
    {
        EnemyKnockBack knockback = hitObject.GetComponent<EnemyKnockBack>();
        EnemyTakeDamage takeDamage = hitObject.GetComponent<EnemyTakeDamage>();
        if (knockback != null)
        {
            knockback.SetDirectionAndForce((Vector2)transform.position, force);
            takeDamage.SetTakeDamege(force, PlayerState.Ultimate);
        }
    }

    private void ArmorHitObject(GameObject hitObject, float force)
    {
        ArmorKnockBack armorKnockback = hitObject.GetComponent<ArmorKnockBack>();
        ArmorTakeDamage armorTakeDamage = hitObject.GetComponent<ArmorTakeDamage>();
        armorKnockback.SetDirectionAndForce((Vector2)transform.position, force,PlayerState.Ultimate);
        armorTakeDamage.SetTakeDamege(force, _stateManager.PlayerState);
    }



}
