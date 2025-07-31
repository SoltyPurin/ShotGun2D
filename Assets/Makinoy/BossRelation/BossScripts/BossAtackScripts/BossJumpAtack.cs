using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BossJumpAtack : BossColliderTriggerSW
{
    [SerializeField, Header("衝撃波のオブジェクト")]
    protected GameObject _shockWave;
    [SerializeField, Header("地割れ")]
    protected GameObject _shockHole;
    [SerializeField]
    private GameObject _jumpAtackArea = default;
    [SerializeField]
    private Sprite _bulletSprite;
    [SerializeField]
    private BossStateManagement _stateManagement = default;

    protected float[] _shockLangeList = { 0, 45, 90, 135, 180, -45, -90, -135 };
    private float _speed = 1.0f;
    protected Vector2 _jumpAtackWaveDirection;
    public void JumpAtackToPlayer()
    {
        _bossCollider.isTrigger = true;
        MoveToSpecialPosition();
    }

    public void JumpLand()//着地時の当たり判定発生
    {
        _jumpAtackArea.SetActive(true);
        Vector3 shockHolePos = new Vector3(transform.position.x, transform.position.y - 2, 0);
        Instantiate(_shockHole, shockHolePos, Quaternion.identity);

        _jumpAtackArea.SetActive(false);
        for (int i = 0; i < _shockLangeList.Length; i++)
        {
            _jumpAtackWaveDirection = (_stateManagement.Player.transform.position - transform.position).normalized;
            Vector2 rotatedDir = Quaternion.AngleAxis(_shockLangeList[i], Vector3.forward) * _jumpAtackWaveDirection;
            EnemyShotBullet shotBullet = Instantiate(_shockWave, transform.position, Quaternion.identity).GetComponent<EnemyShotBullet>();
            shotBullet.transform.localScale = new Vector3(3, 3, 1);
            SpriteRenderer shotRenderer = shotBullet.GetComponent<SpriteRenderer>();
            shotRenderer.sprite = _bulletSprite;
            shotBullet.DirectionSetting(rotatedDir);
        }
        _bossCollider.isTrigger = false;
    }

    public void JumpAttackEnd()
    {
        _stateManagement._currentState = BossStateManagement.BossState.Cooldown;
    }

    public void MoveToSpecialPosition()
    {
        float step = _speed * Time.deltaTime;
        Vector2 targetPos = new Vector2(18, 600);
        transform.position = Vector2.MoveTowards(transform.position, targetPos, step);
    }
}
