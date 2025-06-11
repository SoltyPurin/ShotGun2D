using UnityEngine;

public class BossMove : MonoBehaviour
{
    private enum BossState
    {
        _isStop,//次の行動を思考
        _isApproach,//プレイヤーに接近
        _isShot,//遠距離攻撃
        _isJumpAtack,//近距離攻撃
        _isLeave//離脱
    }
    private BossState _currentState = BossState._isStop;

    protected GameObject _playerObject = default; //プレイヤーのオブジェクト用の変数
    protected private readonly string PLAYERTAGNAME = "Player";//プレイヤーのタグの名前の変数
    private float _coolTimer = 2.0f;
    private bool _canShot = false;
    private Vector2 _direction = default;
    private Animator _bossAnimater;

    [Header("ボスが接近を行う距離")]
    [SerializeField] private float _needApproachDistance = 7;

    [Header("どれくらい近づいたら離れるか")]
    [SerializeField] private float _leaveDistance = 3;

    [Header("近距離攻撃を行う距離")]
    [SerializeField] private float _jumpAtackDistance = 5;

    [Header("銃弾のオブジェクト")]
    [SerializeField] private GameObject _bulletObject = default;

    [Header("近距離攻撃の当たり判定")]
    [SerializeField] private GameObject _fallAtackArea;

    [Header("遠距離攻撃のクールタイム")]
    [SerializeField] private float _shotCoolTime = 2.0f;
    
    [Header("移動速度")]
    [SerializeField] protected float _moveSpeed = 5;//移動速度

    [Header("プレイヤーと取る距離")]
    [SerializeField] protected float _keepDistance = 0;//プレイヤーと取る距離




    private void Start()
    {
        _bossAnimater = GetComponent<Animator>();


        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);//プレイヤーのオブジェクトを探索して代入

        //最初にプレイヤーの方向を計算してみる
        _direction = (_playerObject.transform.position - transform.position).normalized;

    }

    //private void Update()//テスト用。清水
    //{
    //    print(_stateInfo.normalizedTime);
    //}

    private void Update()
    {
        float distance = Vector2.Distance(_playerObject.transform.position, this.transform.position);

        switch (_currentState)
        {
            case BossState._isStop:
                _coolTimer += Time.deltaTime;

                if (_coolTimer >= _shotCoolTime)
                    _canShot = true;
                else
                    _canShot = false;

                if (distance > _needApproachDistance)
                    _currentState = BossState._isApproach;
                else if (distance < _leaveDistance)
                    _currentState = BossState._isLeave;
                else if (distance <= _jumpAtackDistance)
                    _currentState = BossState._isJumpAtack;
                else if (_canShot)
                    _currentState = BossState._isShot;

                _fallAtackArea.SetActive(false);

                print(_currentState);
                break;

            case BossState._isApproach:

                //プレイヤーの座標から自分の座標を引くことで方向を取得
                _direction = (_playerObject.transform.position - transform.position).normalized;
                //移動方向に速度と時間を掛けて移動させる
                transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;

                if (_canShot)
                {
                    //銃弾を生成しつつGameObject型の変数に代入
                    GameObject bullet = Instantiate(_bulletObject, transform.position, Quaternion.identity);
                    //GameObject型の変数からスクリプトを取得する
                    EnemyShotBullet scriptOfBullet = bullet.GetComponent<EnemyShotBullet>();
                    //プレイヤーの座標から自分の座標を引くことで方向を取得
                    _direction = (_playerObject.transform.position - transform.position).normalized;
                    //さっき取ってきたスクリプトにdirectionの情報を渡してメソッドを実行
                    scriptOfBullet.DirectionSetting(_direction);
                    _coolTimer = 0;
                }


                if (distance >= _keepDistance)
                {
                    _currentState = BossState._isStop;
                }
                break;

            case BossState._isShot:



                if (_canShot)
                {
                    //銃弾を生成しつつGameObject型の変数に代入
                    GameObject bullet = Instantiate(_bulletObject, transform.position, Quaternion.identity);
                    //GameObject型の変数からスクリプトを取得する
                    EnemyShotBullet scriptOfBullet = bullet.GetComponent<EnemyShotBullet>();
                    //プレイヤーの座標から自分の座標を引くことで方向を取得
                    _direction = (_playerObject.transform.position - transform.position).normalized;
                    //さっき取ってきたスクリプトにdirectionの情報を渡してメソッドを実行
                    scriptOfBullet.DirectionSetting(_direction);
                    _coolTimer = 0;
                }

                if (distance > _needApproachDistance)
                    _currentState = BossState._isApproach;
                else
                    _currentState = BossState._isStop;
                break;

            case BossState._isJumpAtack:
                //_stateInfo = _bossAnimater.GetCurrentAnimatorStateInfo(0);

                if (!_fallAtackArea.activeSelf)//当たり判定のポジション設定
                    _fallAtackArea.transform.position = new Vector2(transform.position.x,
                        transform.position.y - 1);

                _fallAtackArea.SetActive(true);
                _bossAnimater.SetTrigger("_isFall");
                print("wawawa");

                break;

            case BossState._isLeave:

                _direction = (_playerObject.transform.position - transform.position).normalized * -1;
                transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;

                _currentState = BossState._isStop;

                break;
        }
    }
    public void OnAttackEnd()
    {
        _currentState = BossState._isStop;
    }
}
