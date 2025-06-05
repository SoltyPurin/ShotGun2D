using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDamageKnockBack : MonoBehaviour
{
    private Vector2 _contactNormal = default;

    [Header("êÅÇ´îÚÇ‘óÕ")]
    [SerializeField] private float _force = 5;
    private float _originForce = default;

    private bool _isKnockBacking = false;

    private readonly string ENEMYBULLETTAGNAME = "EnemyBullet";

    private void Start()
    {
        _originForce = _force;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        _contactNormal = collision.contacts[0].normal;
        _isKnockBacking = true;
        if (collision.gameObject.CompareTag(ENEMYBULLETTAGNAME))
        {
            Destroy(collision.gameObject);
        }
    }

    private void FixedUpdate()
    {
        if (_isKnockBacking)
        {
            transform.position += (Vector3)_contactNormal * _force * Time.fixedDeltaTime;

            _force -= 0.05f;
            if(_force <= 0)
            {
                _force = _originForce;
                _isKnockBacking = false;
            }
        }
    }
}
