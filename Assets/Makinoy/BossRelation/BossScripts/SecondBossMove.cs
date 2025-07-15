using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecondBossMove : BossMove
{
    private bool _isChangeFallAreaSize = false;
    protected float _secondActionCoolTime = 0.5f;
    [SerializeField, Header("e’e‚Ì•ûŒü‚É‰ÁŽZ‚·‚é”’l")]
    private float[] _attackAngle = new float[] { -30, -15, 0, 15, 30 };

    [SerializeField, Header("‘æ“ñŒ`‘Ô‚ð‚í‚©‚è‚â‚·‚­‚·‚é‚½‚ß‚Ì˜r")]
    private GameObject _musccleArm = default;
    protected override void Start()
    {
        base.Start();
        _langeList = _attackAngle;
        _musccleArm.SetActive(true);
    }
    private void FixedUpdate()
    {
        _enemyToPlayerDistance = Vector2.Distance(_playerObject.transform.position,
            this.transform.position);

        _actionCoolTimer += Time.fixedDeltaTime;//ƒAƒNƒVƒ‡ƒ“Œã‚ÌŒãŒ„ŽžŠÔŒv‘ª

        CoolTimeManegement();
        StateAction();

        #region
        ////  Å—Dæ‚ÅƒXƒ^ƒ“”»’è
        //if (_currentState == BossState.Stun)
        //{
        //    InStop();
        //    return;
        //}

        //_shotCoolTimer += Time.fixedDeltaTime;
        //_actionCoolTimer += Time.fixedDeltaTime;

        //if (_shotCoolTimer >= _shotCoolTime)
        //    _canShot = true;
        //else
        //    _canShot = false;

        //if (_actionCoolTimer >= _actionCoolTime)
        //    _canAction = true;
        //else
        //    _canAction = false;

        ////  ƒXƒ^ƒ“’†‚È‚çCheckSpecialMoveTrigger‚Íâ‘Î‚ÉŒÄ‚Î‚È‚¢
        //if (_currentState != BossState.Stun)
        //{
        //    CheckSpecialMoveTrigger();
        //}

        //if (_initBossForm == BossForm.Second)
        //{

        //    if (_actionCoolTime > _secondActionCoolTime)
        //    {
        //        _actionCoolTime = _secondActionCoolTime;
        //    }

        //    StateAction();

        //    if (!_isChangeFallAreaSize)
        //    {
        //        _isChangeFallAreaSize = true;
        //        _musccleArm.SetActive(true);

        //    }
        //}
        #endregion
    }
}
