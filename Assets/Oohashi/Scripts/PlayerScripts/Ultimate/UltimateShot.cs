using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UltimateShot : MonoBehaviour
{
    [SerializeField] private PlayerAiming _playerAiming = default;
    [SerializeField] private CoinKeep _coinKeep = default;
    [SerializeField] private PlayerStateManager _stateManager = default;
    [SerializeField] private HitStop _hitStop = default;
    [SerializeField] private ScreenVibration _shake = default;
    [SerializeField]private UltBloom _ultBloom = default;
    [SerializeField, Header("銃弾が消えるときのエフェクト")]
    private GameObject _destroyEffect = default;

    private bool _isHit = false;
    public bool IsHit
    {
        get { return _isHit; }
    }

    private int _hitEnemyCount = 0;
    public void UltimateShotProtocol()
    {
        _ultBloom.UseUltimate();
        float radius = 20;       // 射程固定
        float maxAngle = 90f;     // 前方90度以内だけ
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
                if (hitObject.CompareTag("Armor"))
                {
                    ArmorHitObject(hitObject, force);
                }
                else if(hitObject.CompareTag("Stone"))
                {
                    StoneHit(hitObject, force);
                }
                else if(hitObject.CompareTag("Boss"))
                {
                    BossHit(hitObject,force);
                }
                else if (hitObject.CompareTag("EnemyBullet") || hitObject.CompareTag("MirrorBullet"))
                {
                    MirrorTheBullet(hitObject);
                }
                else
                {
                    NormalHitObject(hitObject, force);
                }
                _isHit = true;
            }
            else
            {
                _isHit= false;
            }
        }
    }

    private void MirrorTheBullet(GameObject hitObject)
    {
        EnemyMirrorBullet mirror = hitObject.GetComponent<EnemyMirrorBullet>();
        if (mirror != null)
        {
            mirror.DecBulletHP(1.4f, _playerAiming.Direction);
        }
        else
        {
            Instantiate(_destroyEffect, hitObject.transform.position, Quaternion.identity);
            Destroy(hitObject);
        }
    }

    private void BossHit(GameObject hitObject, float force)
    {
        EnemyKnockBack knockback = hitObject.GetComponent<EnemyKnockBack>();
        EnemyTakeDamage takeDamage = hitObject.GetComponent<EnemyTakeDamage>();
        if (knockback != null)
        {
            knockback.SetDirectionAndForce((Vector2)transform.position, force-0.5f);
            takeDamage.SetTakeDamege(force, PlayerState.Ultimate);
            _hitStop.HitStopMethod();
            _shake.CanShake = true;
            StartCoroutine(ShakeStop());
        }
    }

    private void StoneHit(GameObject hitObject, float force)
    {
        SetKnockBackStone stoneKnockBack = hitObject.GetComponent<SetKnockBackStone>();
        if(stoneKnockBack != null)
        {
            stoneKnockBack.SetDirectionAndForce((Vector2)transform.position, force);
            _hitStop.HitStopMethod();
            _shake.CanShake = true;
            StartCoroutine(ShakeStop());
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
            _hitStop.HitStopMethod();
            _shake.CanShake = true;
            StartCoroutine(ShakeStop());
        }
    }

    private void ArmorHitObject(GameObject hitObject, float force)
    {
        ArmorKnockBack armorKnockback = hitObject.GetComponent<ArmorKnockBack>();
        ArmorTakeDamage armorTakeDamage = hitObject.GetComponent<ArmorTakeDamage>();
        armorKnockback.SetDirectionAndForce((Vector2)transform.position, force,PlayerState.Ultimate);
        armorTakeDamage.SetTakeDamege(force, _stateManager.PlayerState);
        _hitStop.HitStopMethod();
        _shake.CanShake = true;
        StartCoroutine(ShakeStop());
    }
    private IEnumerator ShakeStop()
    {
        yield return new WaitForSecondsRealtime(1f);
        _shake.CanShake = false;
    }

    private void OnDrawGizmos()
    {

        // プレイヤーの位置（このスクリプトがアタッチされてるオブジェクト）
        Vector3 origin = transform.position;

        // プレイヤーの向き
        Vector3 forward = transform.right; // 方向は場合によって変更
        float radius = 20;       // 射程固定
        float maxAngle = 90f;     // 前方90度以内だけ

        int segments = 30; // 扇形を何分割するか（多いほど滑らか）

        Gizmos.color = new Color(1, 0, 0, 0.4f); // 赤、透明

        Vector3 prevPoint = origin;

        for (int i = 0; i <= segments; i++)
        {
            float angle = -maxAngle / 2 + (maxAngle / segments) * i;
            Quaternion rot = Quaternion.AngleAxis(angle, Vector3.forward);
            Vector3 dir = rot * forward;
            Vector3 point = origin + dir.normalized * radius;

            // 線を描く
            if (i > 0)
            {
                Gizmos.DrawLine(prevPoint, point);
            }

            prevPoint = point;
        }

        // 中心から両端にも線を引く
        Vector3 left = Quaternion.Euler(0, 0, -maxAngle / 2) * forward * radius;
        Vector3 right = Quaternion.Euler(0, 0, maxAngle / 2) * forward * radius;
        Gizmos.DrawLine(origin, origin + left);
        Gizmos.DrawLine(origin, origin + right);
    }

}
