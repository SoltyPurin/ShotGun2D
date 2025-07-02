using UnityEngine;
using UnityEngine.UIElements;

public class ShootRange : MonoBehaviour
{
    [SerializeField] private PlayerAiming _playerAiming = default;
    [SerializeField] private PlayerStateManager _stateManager = default;

    [SerializeField] private int _segments = 60;


    [SerializeField, Header("最大射程")]
    private int _maxRange = 15;

    public int MaxRange
    {
        get { return _maxRange; }
    }

    [SerializeField, Header("最大チャージの最低射角")]
    private int _minAngle = 15;
    public int MinAngle
    {
        get { return _minAngle; }
    }

    private float _maxAngle = default;
    public float MaxAngle
    {
        get { return _maxAngle; }
    }
    private float _chargeTime = 0f;
    private float _radius = 0;
    private float _t = 0;

    //横幅
    private float _width = 0;


    [SerializeField, Header("最大チャージの時の振れ幅、15に足す数字")]
    private float _swingWidth = 5;
    public float SwingWidth
    {
        get { return _swingWidth; }
    }

    [SerializeField, Header("最大チャージの時の揺れる速度")]
    private float _swingTime = 10;
    public float SwingTime
    {
        get { return _swingTime; }
    }

    [SerializeField, Header("弾が消えるエフェクト")]
    private GameObject _destroyEffect = default;

    public float CalcChargeAngle(float chargeTime)
    {
        _chargeTime = chargeTime;
        _t = Mathf.Clamp01(chargeTime / 2f);
        _radius = Mathf.Lerp(7f, _maxRange, _t); //最大距離
        if (chargeTime < 2)
        {
            _maxAngle = Mathf.Lerp(90f, _minAngle, _t); //最大角
        }
        else
        {
            _maxAngle = _minAngle + Mathf.PingPong(Time.time * _swingTime, _swingWidth);
            //float blend = Mathf.InverseLerp(1.8f, 2f, chargeTime);
            //float lerpValue = Mathf.Lerp(15, pingpong, blend);
            //_maxAngle = lerpValue;
        }
        float halfAngleRad = Mathf.Deg2Rad * (_maxAngle / 2);
        _width = Mathf.Tan(halfAngleRad) * _radius;
        return _maxAngle;
    }

    public void ShotgunHitCheck(float chargeTime)
    {
        Vector2 center = (Vector3)transform.position + _playerAiming.Direction.normalized * (_radius / 2);
        Vector2 size = new Vector2(_width * 2, _radius);
        float angle = Mathf.Atan2(_playerAiming.Direction.y, _playerAiming.Direction.x) * Mathf.Rad2Deg - 90;

        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, angle);

        foreach (Collider2D hit in hits)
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
                else if (hitObject.CompareTag("EnemyBullet") || hitObject.CompareTag("MirrorBullet"))
                {
                    MirrorTheBullet(hitObject);
                }
                else
                {
                    NormalHitObject(hitObject, chargeTime);
                }
        }
        _maxAngle = 15;
    }

    private void MirrorTheBullet(GameObject hitObject)
    {
        EnemyMirrorBullet mirror = hitObject.GetComponent<EnemyMirrorBullet>();
        if (mirror != null)
        {
            mirror.DecBulletHP(_chargeTime, _playerAiming.Direction);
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
        if (stoneBlowAway != null)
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
        if (armorKnockback != null)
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

        Vector3 forward = new Vector3(_playerAiming.Direction.x, _playerAiming.Direction.y, 0).normalized;
        // プレイヤーの向き
        float halfAngleRad = Mathf.Deg2Rad * (_maxAngle / 2);

        Vector3 right = Quaternion.Euler(0, 0, 90) * forward; // プレイヤーの右方向

        // 四角形の各頂点
        Vector3 p1 = origin + right * _width;
        Vector3 p2 = origin - right * _width;
        Vector3 p3 = p2 + forward * _radius;
        Vector3 p4 = p1 + forward * _radius;

        Gizmos.color = new Color(1, 0, 0, 0.4f); // 赤色（半透明）

        // 四角形の線を描く
        Gizmos.DrawLine(p1, p4);
        Gizmos.DrawLine(p4, p3);
        Gizmos.DrawLine(p3, p2);
        Gizmos.DrawLine(p2, p1);
    }
}

