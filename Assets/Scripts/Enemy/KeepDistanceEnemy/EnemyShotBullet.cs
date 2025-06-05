using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShotBullet : MonoBehaviour
{

    private Vector2 _direction = default;

    private bool _canMove = false;

    [SerializeField] private float _moveSpeed = 2;

    [SerializeField] private float _bulletLifeLimitTime = 3;

    private float _lifetime = 0.0f;

    private Vector2 _lastVelocity;

    //ƒvƒŒƒCƒ„[‚Ì‚¢‚é•ûŒü‚É”ò‚Î‚·‚½‚ß‚É‰ñ“]‚³‚¹‚é
    public void DirectionSetting(Vector2 bulletDirection)
    {
        _direction = bulletDirection;
        _canMove = true;
    }
    private void FixedUpdate()
    {
        if (_canMove)
        {
            transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;
            _lastVelocity = _direction * _moveSpeed; // Žè“®‚Å•ÛŽ
            _lifetime += Time.fixedDeltaTime;
            if(_lifetime >= _bulletLifeLimitTime)
            {
                Destroy(this.gameObject);
            }
        }
    }

    public float GetCurrentSpeed()
    {
        return _lastVelocity.magnitude;
    }
}
