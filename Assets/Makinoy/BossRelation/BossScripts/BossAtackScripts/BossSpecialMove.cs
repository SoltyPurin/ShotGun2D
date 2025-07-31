using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpecialMove : BossColliderTriggerSW
{
    [SerializeField]
    private BossStateManagement _stateManagement;
    [SerializeField, Header("ïKéEãZÇÃèeíe")]
    protected GameObject _specialMoveBullet;
    [SerializeField, Header("BossÇÃÉXÉvÉâÉCÉg")]
    protected GameObject _bossSprite;
    protected Vector2 _specialShotDirection;
    public void SpecialMoveToPlayer()
    {
        _bossCollider.isTrigger = true;
        _stateManagement._bossHPIntsNum++;
    }

    public void SpecialShot()//ïKéEãZî≠éÀ
    {
        Vector2 bossSpecialBulletPotision = new Vector2(_bossSprite.transform.position.x,
            _bossSprite.transform.position.y + 10);

        EnemyShotBullet shotBullet = Instantiate(_specialMoveBullet,
            bossSpecialBulletPotision,
            Quaternion.identity).GetComponent<EnemyShotBullet>();

        _specialShotDirection = (_stateManagement.Player.transform.position - _bossSprite.transform.position).normalized;
        shotBullet.transform.localScale = new Vector3(20, 20, 1);
        SpriteRenderer renderer = shotBullet.GetComponent<SpriteRenderer>();
        renderer.color = Color.red; // ê‘Ç…Ç∑ÇÈ
        shotBullet.DirectionSetting(_specialShotDirection);
        print(_stateManagement.Player.transform.position);
    }
    public void SpecialMoveEnd()
    {
        _bossCollider.isTrigger = false;
        _stateManagement._currentState = BossStateManagement.BossState.Cooldown;
    }

}
