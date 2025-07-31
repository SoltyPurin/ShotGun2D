using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShotBullet : MonoBehaviour
{

    protected Vector2 _direction = default;

    private bool _canMove = false;

    [SerializeField] protected float _moveSpeed = 2;

    [SerializeField] protected float _bulletLifeLimitTime = 3;

    private float _lifetime = 0.0f;

    [SerializeField, Header("e’e‚Ì‚Á”ò‚Ñ")]
    private float _bulletBlowAway = 2f;

    [SerializeField, Header("e’e‚ÌƒXƒvƒ‰ƒCƒg")]
    private GameObject _bullet = default;

    /// <summary>
    /// ƒvƒŒƒCƒ„[‚Ì‚¢‚é•ûŒü‚É”ò‚Î‚·‚½‚ß‚É‰ñ“]‚³‚¹‚é
    /// </summary>
    /// <param name="bulletDirection"></param>
    public void DirectionSetting(Vector2 bulletDirection)
    {
        _direction = bulletDirection;
        float angle = Mathf.Atan2(bulletDirection.y, bulletDirection.x) * Mathf.Rad2Deg;
        _bullet.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        _canMove = true;
    }
    public virtual void FixedUpdate()
    {
        if (_canMove)
        {
            transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;
            _lifetime += Time.fixedDeltaTime;
            if(_lifetime >= _bulletLifeLimitTime)
            {
                Destroy(this.gameObject);
            }
        }
    }

    public virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerDamageKnockBack damageKnockBack = collision.GetComponent<PlayerDamageKnockBack>();
            damageKnockBack.SetDirection(_direction, _bulletBlowAway, this.gameObject);
            Destroy(this.gameObject);
        }
    }

}
