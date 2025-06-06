using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDamageKnockBack : MonoBehaviour
{
    private Vector2 _contactNormal = default;

    [Header("吹き飛ぶ力")]
    [SerializeField] private float _force = 5; 
    private float _originForce = default;//吹き飛ぶ力を保存する

    private bool _isKnockBacking = false; //ノックバック中かを確認する

    private readonly string ENEMYBULLETTAGNAME = "EnemyBullet";//敵のタグの名前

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
