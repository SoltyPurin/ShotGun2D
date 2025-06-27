using System.Collections.Generic;
using UnityEngine;
public class BossMove : EnemyMove
{
    public enum BossForm
    {
        First,
        Second
    }
    public enum BossState
    {
        Stop,//次の行動を思考
        Approach,//プレイヤーに接近
        Shot,//遠距離攻撃
        JumpAtack,//近距離攻撃
        SpecialMove,//必殺技
        Drop //落下中
    }
    protected BossForm _initBossForm = BossForm.First;
    protected BossState _currentState = BossState.Stop;
    public BossState CurrentState
    {
        get { return _currentState; }
    }

    protected float _shotCoolTimer = 2.0f;
    protected float _actionCoolTimer = 2.0f;
    protected float _actionCoolTime = 2.0f;
    protected bool _isSpecialMovement = false;
    protected bool _canShot = false;
    protected bool _canAction = false;
    protected bool _isSecondForm = false;


    [SerializeField, Header("ボスの攻撃用アニメーター")]
    protected Animator _bossAnimator;

    [SerializeField, Header("ボスが接近を行う距離")]
    protected float _needApproachDistance = 7;

    [SerializeField, Header("近距離攻撃を行う距離")]
    protected float _jumpAttackDistance = 5;

    [SerializeField, Header("銃弾のオブジェクトを入れる配列")]
    protected GameObject[] _bulletObject = new GameObject[3];

    [SerializeField, Header("衝撃波のオブジェクト")]
    protected GameObject _shockWave;

    [SerializeField, Header("必殺技のオブジェクト")]
    protected GameObject _specialMoveArea;

    [SerializeField, Header("遠距離攻撃のクールタイム")]
    protected float _shotCoolTime = 1.0f;

    [SerializeField, Header("第二形態のスクリプト")]
    private SecondBossMove _secondBossMOve = default;

    [SerializeField, Header("接触判定のコライダー")]
    protected CircleCollider2D _circleCollider2D = default;


    //[SerializeField] private LineRenderer _lenderer = default;
    [SerializeField] private float _maxAngle = 60f;  // 扇の角度


    private float _radius = 100f;     // 扇の長さ
    private BossHP _bossHP = default;

    protected int[] _bossHPInts = { 6000, 500, -100 };
    protected float[] _langeList = { 15, 0, -15 };
    protected float[] _shockLangeList = { 0, 45, 90, 135, 180, -45, -90, -135 };

    private int _bossHPIntsNum = 0;
    protected float _enemyToPlayerDistance = 0;

    protected virtual void Start()
    {
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);//プレイヤーのオブジェクトを探索して代入

        //最初にプレイヤーの方向を計算してみる
        _direction = (_playerObject.transform.position - transform.position).normalized;
        _bossHP = gameObject.GetComponent<BossHP>();

    }

    public void ChangeBossForm()
    {
        _initBossForm = BossForm.Second;
        _isSecondForm = true;
    }

    private void FixedUpdate()
    {
        //Debug.Log("現在のステートは" + _currentState);
        //第一形態でのみ処理を行う
        if (_initBossForm == BossForm.First)
        {
            StateAction();
        }
    }

    protected void StateAction()
    {
        _enemyToPlayerDistance = Vector2.Distance(_playerObject.transform.position, this.transform.position);
        //FanShape();
        switch (_currentState)
        {
            case BossState.Stop:
                _bossAnimator.ResetTrigger("IsFall");
                _bossAnimator.ResetTrigger("IsSpecialMove");
                InStop();

                if (_isSpecialMovement)
                    _currentState = BossState.SpecialMove;
                else if (_enemyToPlayerDistance > _needApproachDistance)
                    _currentState = BossState.Approach;
                else if (_enemyToPlayerDistance <= _jumpAttackDistance && _canAction)
                    _currentState = BossState.JumpAtack;
                else if (_canShot && _canAction)
                    _currentState = BossState.Shot;

                break;//初期状態

            case BossState.Approach:

                Moving();

                if (_canShot)
                {
                    ShotToPlayer();
                }

                _currentState = BossState.Stop;
                break;//接近

            case BossState.Shot:

                if (_canShot && _canAction)
                {
                    ShotToPlayer();
                }

                if (_enemyToPlayerDistance > _needApproachDistance && _canAction)
                    _currentState = BossState.Approach;
                else if (_canAction)
                    _currentState = BossState.Stop;
                break;//遠距離攻撃

            case BossState.JumpAtack:

                //if (!_fallAttackArea.activeSelf)//当たり判定のポジション設定
                //{
                //    _fallAttackArea.transform.position = new Vector2(transform.position.x,
                //        transform.position.y - 2);
                //}
                _bossAnimator.SetTrigger("IsFall");
                break;//近距離攻撃

            case BossState.SpecialMove:
                SpecialMoveToPlayer();
                break;//必殺技

        }
    }

    public void JumpAtackToPlayer()
    {
        if (EnemyState == EnemyState.knockback)
        {
            return;
        }

        for (int i = 0; i < _shockLangeList.Length; i++)
        {
            _direction = (_playerObject.transform.position - transform.position).normalized;
            Vector2 rotatedDir = Quaternion.AngleAxis(_shockLangeList[i], Vector3.forward) * _direction;
            EnemyShotBullet shotBullet = Instantiate(_shockWave, transform.position, Quaternion.identity).GetComponent<EnemyShotBullet>();
            shotBullet.DirectionSetting(rotatedDir);
        }

        _circleCollider2D.isTrigger = false;
    }

    public void JumpAtacked()
    {
        _circleCollider2D.isTrigger = true;
    }
    public void OnAttackEnd()//Animationの終了後にState遷移
    {
        _actionCoolTimer = 0;
        _circleCollider2D.isTrigger = false;
        _specialMoveArea.SetActive(false);
        _currentState = BossState.Stop;
    }


    public virtual void InStop()//各CoolTimeの計算と各boolの切り替え
    {
        _shotCoolTimer += Time.fixedDeltaTime;
        _actionCoolTimer += Time.fixedDeltaTime;


        if (_shotCoolTimer >= _shotCoolTime)
        {
            _canShot = true;
        }
        else
        {
            _canShot = false;
        }

        if (_actionCoolTimer >= _actionCoolTime)
        {
            _canAction = true;
        }
        else
        {
            _canAction = false;
        }

        //必殺技発動可否
        if (_bossHP.BossHPVariable <= _bossHPInts[_bossHPIntsNum])
        {
            _isSpecialMovement = true;
            if (_bossHPIntsNum <= _bossHPInts.Length)
            {
                _bossHPIntsNum++;
                print("gpne");
            }

        }

    }

    public virtual void ShotToPlayer()//通常の遠距離攻撃
    {
        if (EnemyState == EnemyState.knockback)
        {
            return;
        }

        for (int i = 0; i < _bulletObject.Length; i++)
        {
            _direction = (_playerObject.transform.position - transform.position).normalized;
            Vector2 rotatedDir = Quaternion.AngleAxis(_langeList[i], Vector3.forward) * _direction;
            EnemyShotBullet shotBullet = Instantiate(_bulletObject[i], transform.position, Quaternion.identity).GetComponent<EnemyShotBullet>();
            shotBullet.DirectionSetting(rotatedDir);
        }
        _shotCoolTimer = 0;
    }

    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;

    //    Vector3 start = transform.position;

    //    // プレイヤーへの基本方向
    //    Vector3 baseDirection = (_playerObject.transform.position - transform.position).normalized;
    //    Gizmos.color = Color.green;
    //    Gizmos.DrawLine(start, start + baseDirection * 3);

    //    // 各弾の方向（例えば3発の扇形発射）
    //    for (int i = 0; i < _langeList.Length; i++)
    //    {
    //        Vector2 rotatedDir = Quaternion.AngleAxis(_langeList[i], Vector3.forward) * baseDirection;
    //        Gizmos.color = Color.red;
    //        Gizmos.DrawLine(start, start + (Vector3)rotatedDir * 3);
    //    }
    //}

    //public void JumpAtackToPlayer()
    //{
    //    _capsuleCollider2D.isTrigger = false;
    //}

    public void SpecialMoveToPlayer()//必殺技
    {
        //Vector2 specialPosition = new Vector2(20.0f, 0);
        //transform.position = specialPosition;
        _bossAnimator.SetTrigger("IsSpecialMove");
        //_specialMoveArea.transform.position = new Vector2(transform.position.x-105,transform.position.y);

        _isSpecialMovement = false;
    }

    public void SpecialChargeReady()
    {
        //_specialMoveArea.SetActive(true);
    }
    //public void FanShape()
    //{
    //    _lenderer.startWidth = 0.1f;//線の幅
    //    _lenderer.endWidth = 0.1f;//線の幅

    //    //float t = Mathf.Clamp01(chargeTime / 2f);
    //    //float radius = Mathf.Lerp(6.5f, _shootRange.MaxRange, t);
    //    float width = _radius * Mathf.Tan(Mathf.Deg2Rad * (_maxAngle / 2));


    //    _lenderer.positionCount = 5; //頂点の数、終点と始点をつなげるために5個用意

    //    Vector3 leftBottom = new Vector3(0, 0, 0);//左下
    //    Vector3 leftTop = new Vector3(-width, _radius, 0);//左上
    //    Vector3 rightTop = new Vector3(width, _radius, 0);//右上
    //    Vector3 rightBottom = new Vector3(0, 0, 0);//右下
    //    //プレイヤーの向いてる方に回転
    //    Quaternion rotation = Quaternion.FromToRotation(Vector3.up, _direction);

    //    leftBottom = rotation * leftBottom + transform.position;
    //    leftTop = rotation * leftTop + transform.position;
    //    rightTop = rotation * rightTop + transform.position;
    //    rightBottom = rotation * rightBottom + transform.position;

    //    _lenderer.SetPosition(0, leftBottom);
    //    _lenderer.SetPosition(1, leftTop);
    //    _lenderer.SetPosition(2, rightTop);
    //    _lenderer.SetPosition(3, rightBottom);
    //    _lenderer.SetPosition(4, leftBottom); // 戻る
    //}


}
