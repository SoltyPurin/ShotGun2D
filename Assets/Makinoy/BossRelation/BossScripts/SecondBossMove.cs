using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecondBossMove : BossMove
{
    private void Start()
    {
        _langeList = new float[] { 0, 15, 30, 45, 60 };
    }
    private void FixedUpdate()
    {
        if(_initBossForm != BossForm.Second)
        {
            return; //第二形態じゃない場合は処理しない
        }

        float distance = Vector2.Distance(_playerObject.transform.position, this.transform.position);
        switch (_currentState)
        {
            case BossState.Stop:

                InStop();

                if (distance > _needApproachDistance)
                    _currentState = BossState.Approach;
                else if (distance <= _jumpAttackDistance)
                    _currentState = BossState.JumpAtack;
                else if (_canShot)
                    _currentState = BossState.Shot;

                _fallAttackArea.SetActive(false);
                _bossAnimator.ResetTrigger("IsFall");

                break;//初期状態

            case BossState.Approach:

                //Moving();

                if (_canShot)
                {
                    ShotToPlayer();
                }

                _currentState = BossState.Stop;
                break;//接近

            case BossState.Shot:

                if (_canShot)
                {
                    ShotToPlayer();
                }

                if (distance > _needApproachDistance)
                    _currentState = BossState.Approach;
                else
                    _currentState = BossState.Stop;
                break;//遠距離攻撃

            case BossState.JumpAtack:

                if (!_fallAttackArea.activeSelf)//当たり判定のポジション設定
                {
                    _fallAttackArea.transform.position = new Vector2(transform.position.x,
                        transform.position.y - 3);
                }
                _bossAnimator.SetTrigger("IsFall");

                break;//近距離攻撃

        }

    }
}
