using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStateManagement : EnemyMove
{
    public enum BossState
    {
        Stop,//次の行動を思考
        Approach,//プレイヤーに接近
        Shot,//遠距離攻撃
        JumpAtack,//近距離攻撃
        SpecialMove,//必殺技
        Cooldown,//攻撃後の後隙
        Stun,//スタン状態
        Drop //落下中
    }
    protected BossState _currentState = BossState.Cooldown;

    [SerializeField, Header("ボスが接近を行う距離")]
    protected float _needApproachDistance = 7;
    [SerializeField, Header("各アクション後の隙")]
    protected float _actionCoolTime = 1.0f;
    [SerializeField, Header("ボスがJumpAtackを行う距離")]
    protected float _jumpAtackDistance = 7;

    protected float _enemyToPlayerDistance = 0;
    protected float _actionCoolTimer = 0;
    protected int[] _bossHPInts = { 6000, 2000, -10000 };
    private int _bossHPIntsNum = 0;
    private bool _hasTriggeredFall = false;
    private BossHP _bossHP = default;

    public override void Start()
    {
        base.Start();
    }
    public void FixedUpdate()
    {
        switch (_currentState)
        {
            case BossState.Stop:

                if (_bossHP.BossHPVariable < _bossHPInts[_bossHPIntsNum])
                {
                    _currentState = BossState.SpecialMove;
                }
                else if (_enemyToPlayerDistance > _needApproachDistance)
                {
                    _currentState = BossState.Approach;
                }
                break;//初期状態

            case BossState.Approach:
                Moving();
                if (_enemyToPlayerDistance <= _jumpAtackDistance)
                {
                    _currentState = BossState.JumpAtack;
                }
                else
                {
                    return;
                }
                break;//接近

            case BossState.Shot:
                _currentState = BossState.Cooldown;
                break;//遠距離攻撃

            case BossState.JumpAtack:
                Moving();


                if (!_hasTriggeredFall)
                {
                    
                }
                break;//近距離攻撃

            case BossState.SpecialMove:
                Moving();
                break;//必殺技

            case BossState.Cooldown:
                _actionCoolTimer += Time.fixedDeltaTime;//アクション後の後隙時間計測
                if (_actionCoolTimer > _actionCoolTime)
                {
                    _actionCoolTimer = 0;//アクション後の後隙時間リセット
                    _currentState = BossState.Stop;
                }

                break;

            case BossState.Stun:
                break;
        }
    }
}
