using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ボスの行動管理用のスクリプト
/// お触り厳禁
/// </summary>
public class BossStateManagement : EnemyMove
{
    #region
    public enum BossState
    {
        Stop,//次の行動を思考
        Approach,//プレイヤーに接近
        Punch,//遠距離攻撃
        JumpAtack,//近距離攻撃
        SpecialMove,//必殺技
        Cooldown,//攻撃後の後隙
        Stun,//スタン状態
        Drop //落下中
    }
    internal BossState _currentState = BossState.Stop;
    public BossState CurrentState
    {
        get { return _currentState; }
    }

    [SerializeField, Header("ボスが接近を行う距離")]
    protected float _needApproachDistance = 7;
    [SerializeField, Header("各アクション後の隙")]
    protected float _actionCoolTime = 1.0f;
    [SerializeField, Header("ボスがJumpAtackを行う距離")]
    protected float _jumpAtackDistance = 7;
    [SerializeField] private Animator _bossAnimator;

    protected float _actionCoolTimer = 0;
    protected int[] _bossHPInts = { 10000, 6000, 2000, -10000 };
    internal float _enemyToPlayerDistance = 0;
    internal int _bossHPIntsNum = 0;
    private bool _hasTriggeredFall = false;
    internal bool _aimFall = true;
    internal bool _isPunch = true;
    private bool _hasTriggeredSpecialMove = false;
    internal bool _changed = false;
    internal bool _hasDecidedNextAction = false;
    private float _randamRange = 0;
    private BossHP _bossHP = default;
    private BossAnimeManager _bossAtackAnimeManager = default;
    private BossJumpAtack _jumpAtack = default;
    private BossSpecialMove _specialMove = default;
    private BossMachPunch _machPunch = default;
    private BossStateStop _stateStop = default;
    private ToBeStun _toBeStun = default;
    private GameObject _mainCamera = default;
    private BossJumpAtackShake _mainCameraShake = default;
    private SecondFormStart _changeSecondForm = default;

    public GameObject Player
    {
        get { return _playerObject; }
    }

    #endregion

    public override void Start()
    {
        base.Start();

        _bossHP = gameObject.GetComponent<BossHP>();

        //agentにNavMeshAgent2Dを取得
        _agent = GetComponent<NavMesh2DAgent>();
        //カメラ取得
        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        _mainCameraShake = _mainCamera.GetComponent<BossJumpAtackShake>();

        //Bossの攻撃用Animationを取得
        _bossAtackAnimeManager = GetComponent<BossAnimeManager>();

        //Stop処理のスクリプトを取得
        _stateStop = GetComponent<BossStateStop>();
        //JumpAtack処理のスクリプトを取得
        _jumpAtack = GetComponent<BossJumpAtack>();
        //MachPunch処理のスクリプトを取得
        _machPunch = GetComponent<BossMachPunch>();
        //SpecialMove処理のスクリプトを取得
        _specialMove = GetComponent<BossSpecialMove>();
        //Stun処理のスクリプトを取得
        _toBeStun = GetComponent<ToBeStun>();
        //第二形態移行時処理のスクリプトを取得
        _changeSecondForm = GetComponent<SecondFormStart>();
    }
    public void FixedUpdate()
    {

        _enemyToPlayerDistance = Vector2.Distance(_playerObject.transform.position,
           this.transform.position);
        BossStateChange();
        //Debug.Log(_hasDecidedNextAction);
        if (_bossHP._secondForm && !_changed)
        {
            _changed = true;
            _changeSecondForm.ToBESecondForm();
        }
    }

    protected void BossStateChange()
    {

        switch (_currentState)
        {
            //初期状態
            case BossState.Stop:
                if (!_hasDecidedNextAction)
                {
                    RandamAtackLange();

                    //if (_bossHP.BossHPVariable <= _bossHPInts[_bossHPIntsNum])
                    //{
                    //    _bossAtackAnimeManager.PlaySpecialMove();
                    //    _currentState = BossState.SpecialMove;
                    //}
                    /*else*/ if (_enemyToPlayerDistance > _needApproachDistance)
                    {
                        _hasDecidedNextAction = true;
                        _bossAtackAnimeManager.PlayWalk();
                        _currentState = BossState.Approach;
                    }
                    else if (_enemyToPlayerDistance <= _jumpAtackDistance)
                    {

                        if (_randamRange < 0.5f)
                        {
                            _hasDecidedNextAction = true;
                            _bossAtackAnimeManager.PlayJumpAtack();
                            _currentState = BossState.JumpAtack;
                        }
                        else
                        {
                            _hasDecidedNextAction = true;
                            _bossAtackAnimeManager.PlayMachPunch();
                            _currentState = BossState.Punch;
                        }
                    }


                    //_hasDecidedNextAction = true;
                }

                break;

            //接近
            case BossState.Approach:
                Moving();

                if (_enemyToPlayerDistance <= _jumpAtackDistance)
                {

                    if (_randamRange < 0.5f)
                    {
                        _bossAtackAnimeManager.StopWalk();
                        _bossAtackAnimeManager.PlayJumpAtack();
                        _currentState = BossState.JumpAtack;
                    }
                    else
                    {
                        _bossAtackAnimeManager.StopWalk();
                        _bossAtackAnimeManager.PlayMachPunch();
                        _currentState = BossState.Punch;
                    }
                }

                break;

            //遠距離攻撃
            case BossState.Punch:
                if (_isPunch)
                {
                    _machPunch.PunchToPlayer();
                }
                break;

            //近距離攻撃
            case BossState.JumpAtack:
                if (!_aimFall)
                    _jumpAtack.MoveToJumpAtackPosition();
                if (!_hasTriggeredFall)
                {
                    _jumpAtack.JumpAtackToPlayer();
                    _hasTriggeredFall = true;
                }

                break;

            //必殺技
            case BossState.SpecialMove:

                if (!_hasTriggeredSpecialMove)
                {
                    _specialMove.SpecialMoveToPlayer();
                    _hasTriggeredSpecialMove = true;
                }

                break;
            case BossState.Cooldown:
                if (_mainCameraShake._beShake != false)
                {
                    _mainCameraShake._beShake = false;
                }


                if (_hasTriggeredFall)
                {
                    _hasTriggeredFall = false;
                }

                if (_hasTriggeredSpecialMove)
                {
                    _hasTriggeredSpecialMove = false;
                }
                //アクション後の後隙時間計測
                _actionCoolTimer += Time.fixedDeltaTime;

                if (_actionCoolTimer > _actionCoolTime)
                {
                    //アクション後の後隙時間リセット
                    _actionCoolTimer = 0;
                    _hasDecidedNextAction = false;
                    _currentState = BossState.Stop;
                }

                break;

            case BossState.Stun:

                _bossAtackAnimeManager.PlayStun();
                _toBeStun.BeStun();

                break;
        }
    }

    private void RandamAtackLange()
    {
        _randamRange = Random.value;
    }
}
