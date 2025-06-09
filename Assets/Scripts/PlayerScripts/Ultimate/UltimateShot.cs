using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UltimateShot : MonoBehaviour
{
    [SerializeField] PlayerAiming _playerAiming = default;
    public void UltimateShotProtocol()
    {
        float t = Mathf.Clamp01(2 / 2f);
        float radius = Mathf.Lerp(10f, 3f, t);
        float maxAngle = Mathf.Lerp(5f, 90f, t);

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
                    NormalHitObject(hitObject, 10);
                }
                else
                {
                    ArmorHitObject(hitObject, 10);
                }
            }
        }
    }

    private void NormalHitObject(GameObject hitObject, float chargeTime)
    {
        EnemyKnockBack knockback = hitObject.GetComponent<EnemyKnockBack>();
        EnemyTakeDamage takeDamage = hitObject.GetComponent<EnemyTakeDamage>();
        if (knockback != null)
        {
            knockback.SetDirectionAndForce((Vector2)transform.position, chargeTime);
            takeDamage.SetTakeDamege(chargeTime);
        }
    }

    private void ArmorHitObject(GameObject hitObject, float chargeTime)
    {
        ArmorKnockBack armorKnockback = hitObject.GetComponent<ArmorKnockBack>();
        ArmorTakeDamage armorTakeDamage = hitObject.GetComponent<ArmorTakeDamage>();
        armorKnockback.SetDirectionAndForce((Vector2)transform.position, chargeTime);
        armorTakeDamage.SetTakeDamege(chargeTime);
    }



}
