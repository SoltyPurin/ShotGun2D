using UnityEngine;

public class ShootRange : MonoBehaviour
{
    [SerializeField] private PlayerAiming _playerAiming = default;
    [SerializeField] private PlayerStateManager _stateManager = default;

    [SerializeField] private int _segments = 60;
    [SerializeField] private float _angle = 90;


    [SerializeField, Header("最大射程")]
    private int _maxRange = 15;
    public int MaxRange
    {
        get { return _maxRange; }
    }


    private float _chargeTime = 0f;

    public void ShotgunHitCheck(float chargeTime)
    {
        _chargeTime = chargeTime;
        float t = Mathf.Clamp01(chargeTime / 2f);
        float radius = Mathf.Lerp(_maxRange, 5f, t); //最大距離
        float maxAngle = Mathf.Lerp(15f, 90f, t); //最大角

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            Vector2 directionToTarget = (hit.transform.position - transform.position).normalized;
            Vector2 forward = _playerAiming.Direction;
            float angle = Vector2.Angle(forward, directionToTarget);
            if (angle <= maxAngle / 2)
            {
                GameObject hitObject = hit.gameObject;
                if (hitObject.CompareTag("Stone"))
                {
                    StoneBlowAway(hitObject, chargeTime);
                }
                else if (hitObject.CompareTag("Armor"))
                {
                    ArmorHitObject(hitObject, chargeTime);
                    if (hitObject.CompareTag("Armor"))
                    {
                        ArmorHitObject(hitObject, chargeTime);
                    }
                    else if (hitObject.CompareTag("Boss"))
                    {
                        BossHitObject(hitObject, chargeTime);
                    }
                    else
                    {
                        NormalHitObject(hitObject, chargeTime);
                    }
                }
                else if (hitObject.CompareTag("Boss"))
                {
                    BossHitObject(hitObject, chargeTime);
                }
                else
                {
                    NormalHitObject(hitObject, chargeTime);
                }
            }
        }
    }
    private void StoneBlowAway(GameObject hitObject, float chargeTime)
    {
        SetKnockBackStone stoneBlowAway = hitObject.GetComponent<SetKnockBackStone>();
        stoneBlowAway.SetDirectionAndForce((Vector2)transform.position, chargeTime);
    }

        private void BossHitObject(GameObject hitObject, float chargeTime)
        {
            BossHP bossHP = hitObject.GetComponent<BossHP>();
            bossHP.SetTakeDamege(chargeTime, _stateManager.PlayerState);
        }
        private void ArmorHitObject(GameObject hitObject, float chargeTime)
        {
            ArmorKnockBack armorKnockback = hitObject.GetComponent<ArmorKnockBack>();
            ArmorTakeDamage armorTakeDamage = hitObject.GetComponent<ArmorTakeDamage>();
            armorKnockback.SetDirectionAndForce((Vector2)transform.position, chargeTime, PlayerState.Normal);
            armorTakeDamage.SetTakeDamege(chargeTime, _stateManager.PlayerState);
        }

        private void NormalHitObject(GameObject hitObject, float chargeTime)
        {
            EnemyKnockBack knockback = hitObject.GetComponent<EnemyKnockBack>();
            EnemyTakeDamage takeDamage = hitObject.GetComponent<EnemyTakeDamage>();
            if (knockback != null)
            {
                knockback.SetDirectionAndForce((Vector2)transform.position, chargeTime);
                takeDamage.SetTakeDamege(chargeTime, _stateManager.PlayerState);
            }
        }
        private void OnDrawGizmos()
        {

            // プレイヤーの位置（このスクリプトがアタッチされてるオブジェクト）
            Vector3 origin = transform.position;

            // プレイヤーの向き
            Vector3 forward = transform.right; // 方向は場合によって変更
            float t = Mathf.Clamp01(_chargeTime / 2f);
            float radius = Mathf.Lerp(_maxRadius, 5f, t);       // radius = 射程距離
            float maxAngle = Mathf.Lerp(15f, 90f, t);     // maxAngle = 横方向の広がり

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
            private void BossHitObject(GameObject hitObject, float chargeTime)
            {
                BossHP bossHP = hitObject.GetComponent<BossHP>();
                bossHP.SetTakeDamege(chargeTime, _stateManager.PlayerState);
            }
            private void ArmorHitObject(GameObject hitObject, float chargeTime)
            {
                ArmorKnockBack armorKnockback = hitObject.GetComponent<ArmorKnockBack>();
                ArmorTakeDamage armorTakeDamage = hitObject.GetComponent<ArmorTakeDamage>();
                armorKnockback.SetDirectionAndForce((Vector2)transform.position, chargeTime, PlayerState.Normal);
                armorTakeDamage.SetTakeDamege(chargeTime, _stateManager.PlayerState);
            }

            private void NormalHitObject(GameObject hitObject, float chargeTime)
            {
                EnemyKnockBack knockback = hitObject.GetComponent<EnemyKnockBack>();
                EnemyTakeDamage takeDamage = hitObject.GetComponent<EnemyTakeDamage>();
                if (knockback != null)
                {
                    knockback.SetDirectionAndForce((Vector2)transform.position, chargeTime);
                    takeDamage.SetTakeDamege(chargeTime, _stateManager.PlayerState);
                }
            }

            private void OnDrawGizmos()
            {

                // プレイヤーの位置（このスクリプトがアタッチされてるオブジェクト）
                Vector3 origin = transform.position;

                // プレイヤーの向き
                Vector3 forward = transform.right; // 方向は場合によって変更
                float t = Mathf.Clamp01(_chargeTime / 2f);
                float radius = Mathf.Lerp(_maxRange, 5f, t);       // radius = 射程距離
                float maxAngle = Mathf.Lerp(15f, 90f, t);     // maxAngle = 横方向の広がり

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

