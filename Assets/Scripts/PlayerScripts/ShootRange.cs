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

    private float _maxAngle = default;
    public float MaxAngle
    {
        get { return _maxAngle; }
    }

    private float _chargeTime = 0f;
    private float _radius = 0;
    private float _t = 0;

    [SerializeField,Header("最大チャージの時の振れ幅、15に足す数字")]
    private float _swingWidth = 15;

    [SerializeField, Header("最大チャージの時の揺れる速度")]
    private float _swingTime = 10;

    [SerializeField, Header("弾が消えるエフェクト")]
    private GameObject _destroyEffect = default;

    public float CalcChargeAngle(float chargeTime)
    {
        _chargeTime = chargeTime;
        _t = Mathf.Clamp01(chargeTime / 2f);
        _radius = Mathf.Lerp(7f, _maxRange, _t); //最大距離
        if(chargeTime < 2)
        {
            _maxAngle = Mathf.Lerp(90f, 15f, _t); //最大角
        }
        else
        {
            float pingpong = 15 +Mathf.PingPong(Time.time * _swingTime, _swingWidth);
            float blend = Mathf.InverseLerp(1.8f, 2f, chargeTime);
            float lerpValue = Mathf.Lerp(15, pingpong, blend);
            _maxAngle = lerpValue;
        }
        return _maxAngle;
    }

    public void ShotgunHitCheck(float chargeTime)
    {

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _radius);

        foreach (Collider2D hit in hits)
        {
            Vector2 directionToTarget = (hit.transform.position - transform.position).normalized;
            Vector2 forward = _playerAiming.Direction;
            float angle = Vector2.Angle(forward, directionToTarget);
            if (angle <= _maxAngle / 2)
            {
                GameObject hitObject = hit.gameObject;
                if (hitObject.CompareTag("Stone"))
                {
                    StoneBlowAway(hitObject, chargeTime);
                }
                else if (hitObject.CompareTag("Armor") || hitObject.CompareTag("MediumArmor"))
                {
                    ArmorHitObject(hitObject, chargeTime);
                }
                else if (hitObject.CompareTag("Boss"))
                {
                    BossHitObject(hitObject, chargeTime);
                }
                else if (hitObject.CompareTag("EnemyBullet"))
                {
                    MirrorTheBullet(hitObject);
                }
                else
                {
                    NormalHitObject(hitObject, chargeTime);
                }
            }
        }
        _maxAngle = 15;
    }

    private void MirrorTheBullet(GameObject hitObject)
    {
        EnemyMirrorBullet mirror = hitObject.GetComponent<EnemyMirrorBullet>();
        if(mirror != null)
        {
            mirror.Mirror(_chargeTime, _playerAiming.Direction);
        }
        else
        {
                Instantiate(_destroyEffect, hitObject.transform.position, Quaternion.identity);
                Destroy(hitObject);
        }
    }
    private void StoneBlowAway(GameObject hitObject, float chargeTime)
    {
        SetKnockBackStone stoneBlowAway = hitObject.GetComponent<SetKnockBackStone>();
        if(stoneBlowAway != null)
        {
            stoneBlowAway.SetDirectionAndForce((Vector2)transform.position, chargeTime);
        }
    }

    private void BossHitObject(GameObject hitObject, float chargeTime)
    {
        BossHP bossHP = hitObject.GetComponent<BossHP>();
        BossKnockBack knockback = hitObject.GetComponent<BossKnockBack>();
        if (knockback != null)
        {
            knockback.SetDirectionAndForce((Vector2)transform.position, chargeTime);
            bossHP.SetTakeDamege(chargeTime, _stateManager.PlayerState);
        }
    }
    private void ArmorHitObject(GameObject hitObject, float chargeTime)
    {
        ArmorKnockBack armorKnockback = hitObject.GetComponent<ArmorKnockBack>();
        ArmorTakeDamage armorTakeDamage = hitObject.GetComponent<ArmorTakeDamage>();
        if(armorKnockback != null)
        {
            armorKnockback.SetDirectionAndForce((Vector2)transform.position, chargeTime, PlayerState.Normal);
            armorTakeDamage.SetTakeDamege(chargeTime, _stateManager.PlayerState);
        }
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
        int segments = 30; // 扇形を何分割するか（多いほど滑らか）

                Gizmos.color = new Color(1, 0, 0, 0.4f); // 赤、透明

                Vector3 prevPoint = origin;

                for (int i = 0; i <= segments; i++)
                {
                    float angle = -_maxAngle / 2 + (_maxAngle / segments) * i;
                    Quaternion rot = Quaternion.AngleAxis(angle, Vector3.forward);
                    Vector3 dir = rot * forward;
                    Vector3 point = origin + dir.normalized * _radius;

                    // 線を描く
                    if (i > 0)
                    {
                        Gizmos.DrawLine(prevPoint, point);
                    }

                    prevPoint = point;
                }

                // 中心から両端にも線を引く
                Vector3 left = Quaternion.Euler(0, 0, -_maxAngle / 2) * forward * _radius;
                Vector3 right = Quaternion.Euler(0, 0, _maxAngle / 2) * forward * _radius;
                Gizmos.DrawLine(origin, origin + left);
                Gizmos.DrawLine(origin, origin + right);
            }
        }

