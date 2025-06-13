using UnityEngine;

public class BossMove : MonoBehaviour
{
    public enum BossState
    {
        Stop,//次の行動を思考
        Approach,//プレイヤーに接近
        Shot,//遠距離攻撃
        JumpAtack//近距離攻撃
    }
    private BossState _currentState = BossState.Stop;

    protected GameObject playerObject = default; //プレイヤーのオブジェクト用の変数
    protected private readonly string PLAYERTAGNAME = "Player";//プレイヤーのタグの名前の変数
    private float _shotCoolTimer = 2.0f;
    private bool _canShot = false;
    private Vector2 _direction = default;
    private Vector2 _direction2 = default;
    private Vector2 _direction3 = default;
    private Vector2 _direction4 = default;
    private Animator _bossAnimator;

    [Header("ボスが接近を行う距離")]
    [SerializeField] private float _needApproachDistance = 7;

    [Header("近距離攻撃を行う距離")]
    [SerializeField] private float _jumpAttackDistance = 5;

    [Header("銃弾のオブジェクト")]
    [SerializeField] private GameObject _bulletObject = default;

    [Header("近距離攻撃の当たり判定")]
    [SerializeField] private GameObject _fallAttackArea;

    [Header("遠距離攻撃のクールタイム")]
    [SerializeField] private float _shotCoolTime = 2.0f;

    [Header("移動速度")]
    [SerializeField] protected float _moveSpeed = 5;

    [Header("遠距離攻撃の拡散具合")]
    [SerializeField] protected float _lange = 0;




    private void Start()
    {
        _bossAnimator = GetComponent<Animator>();


        playerObject = GameObject.FindWithTag(PLAYERTAGNAME);//プレイヤーのオブジェクトを探索して代入

        //最初にプレイヤーの方向を計算してみる
        _direction = (playerObject.transform.position - transform.position).normalized;

    }

    private void Update()
    {
        float distance = Vector2.Distance(playerObject.transform.position, this.transform.position);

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
                _bossAnimator.ResetTrigger("_isFall");

                break;//初期状態

            case BossState.Approach:

                ApproachToPlayer();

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

                JumpAtackToPlayer();

                break;//近距離攻撃

        }
    }
    public void OnAttackEnd()
    {
        _currentState = BossState.Stop;//Animationの終了後にState遷移
    }

    private void InStop()
    {
        _shotCoolTimer += Time.deltaTime;

        if (_shotCoolTimer >= _shotCoolTime)
            _canShot = true;
        else
            _canShot = false;
    }

    private void ApproachToPlayer()
    {
        //プレイヤーの座標から自分の座標を引くことで方向を取得
        _direction = (playerObject.transform.position - transform.position).normalized;
        //移動方向に速度と時間を掛けて移動させる
        transform.position += (Vector3)_direction * _moveSpeed * Time.deltaTime;
    }

    private void ShotToPlayer()
    {
        //銃弾を生成しつつGameObject型の変数に代入
        GameObject bullet = Instantiate(_bulletObject, transform.position, Quaternion.identity);
        GameObject bullet2 = Instantiate(_bulletObject, transform.position, Quaternion.identity);
        GameObject bullet3 = Instantiate(_bulletObject, transform.position, Quaternion.identity);
        //GameObject型の変数からスクリプトを取得する
        EnemyShotBullet scriptOfBullet = bullet.GetComponent<EnemyShotBullet>();
        EnemyShotBullet scriptOfBullet2 = bullet2.GetComponent<EnemyShotBullet>();
        EnemyShotBullet scriptOfBullet3 = bullet3.GetComponent<EnemyShotBullet>();
        //プレイヤーの座標から自分の座標を引くことで方向を取得
        _direction = (playerObject.transform.position - transform.position).normalized;

        Vector3 upPosition = new Vector3(playerObject.transform.position.x,
            playerObject.transform.position.y + _lange,
            playerObject.transform.position.z);
        _direction2 = (upPosition - transform.position).normalized;

        Vector3 downPosition = new Vector3(playerObject.transform.position.x,
           playerObject.transform.position.y - _lange,
           playerObject.transform.position.z);
        _direction3 = (downPosition - transform.position).normalized;


        //さっき取ってきたスクリプトにdirectionの情報を渡してメソッドを実行
        scriptOfBullet.DirectionSetting(_direction);
        scriptOfBullet2.DirectionSetting(_direction2);
        scriptOfBullet3.DirectionSetting(_direction3);

        _shotCoolTimer = 0;
    }

    private void JumpAtackToPlayer()
    {
        if (!_fallAttackArea.activeSelf)//当たり判定のポジション設定
        {
            _fallAttackArea.transform.position = new Vector2(transform.position.x,
                transform.position.y - 1);
        }

        _fallAttackArea.SetActive(true);
        _bossAnimator.SetTrigger("_isFall");
    }

}
