using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ArmorState
{
    Stop,
    Rush,
    Rotate,
    Back,
    Reservoir
}
public class ArmorMove : EnemyMove
{
    [SerializeField, Header("方向変換するスクリプト")]
    private ArmorRotation _armorRotation = default;
    private ArmorState _initState = ArmorState.Stop;
    public ArmorState InitState
    {
        get { return _initState; }
    }
    [SerializeField, Header("突進後の後隙")] 
    private float _recoveryTime = 5;
    public float RecoveryTime
    {
        get { return _recoveryTime; }
    }
    [SerializeField, Header("突進する時間")]
    private float _rushTime = 2;
    [SerializeField, Header("突撃するまでの待機時間")]
    private float _waitLimitTime = 5;
    public float WaitLimitTime
    {
        get { return _waitLimitTime; }
    }
    //突撃の経過時間
    private float _initRushTime = 0;
    //回転の経過時間
    private float _initWaitTime = 0;
    public float InitWaitTime
    {
        get { return _initWaitTime; }
    }
    //後隙の経過時間
    private float _stopTime = 0;
    public float StopTime
    {
        get { return _stopTime; }
    }

    [SerializeField, Header("後退する速度")]
    private float _backSpeed = 100;

    private float _originBackSpeed = 0;

    [SerializeField, Header("後退の減算値")]
    private float _decSpeed = 20;

    [SerializeField, Header("後退する秒数")]
    private float _backTime = 0.5f;

    [SerializeField, Header("後退後の溜め")]
    private float _reservoirTime = 0.5f;

    private float _initBackTime = 0;

    public override void Start()
    {
        base.Start();
        _originBackSpeed = _backSpeed;
    }
    private void FixedUpdate()
    {
        switch (_initState)
        {
            case ArmorState.Stop:
                _stopTime += Time.fixedDeltaTime;
                if(_stopTime>= _recoveryTime)
                {
                    _initState = ArmorState.Rotate;
                    _stopTime = 0;
                }
                break;
            case ArmorState.Rotate:
                _initWaitTime += Time.fixedDeltaTime;
                    //プレイヤーの座標から自分の座標を引くことで方向を取得
                    _direction = (_playerObject.transform.position - transform.position).normalized;
                    _armorRotation.ChangeRotate(_direction);
                if(_initWaitTime>= _waitLimitTime)
                {
                    _initState = ArmorState.Back;
                    _initWaitTime = 0;
                }
                break;

            case ArmorState.Back:
                if(_initBackTime >= _backTime )
                {
                    _initState = ArmorState.Reservoir;
                    StartCoroutine(Reservoir());
                }
                else
                {
                    transform.position -= (Vector3)_direction * _backSpeed * Time.fixedDeltaTime;
                    _initBackTime += Time.fixedDeltaTime;
                    _backSpeed -= _decSpeed;
                    _backSpeed = Mathf.Clamp(_backSpeed, 0, _originBackSpeed);
                }
                break;

            case ArmorState.Reservoir:
                //コルーチンで処理してるのでなにもしない
                break;


            case ArmorState.Rush:
                _cantMove = _enemyState == EnemyState.knockback || _enemyState == EnemyState.fall;
                if (_cantMove) //ノックバック中または落下中は移動しないようにする
                {
                    return;
                }
                Moving();
                break;

        }
    }


    private IEnumerator Reservoir()
    {
        yield return new WaitForSeconds(_reservoirTime);
        _initState = ArmorState.Rush;
        _initBackTime = 0;
        _backSpeed = _originBackSpeed;

    }
    public override void Moving()
    {
        //移動方向に速度と時間を掛けて移動させる
        transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;
        _initRushTime += Time.fixedDeltaTime;
        if(_initRushTime>= _rushTime)
        {
            _initRushTime = 0;
            _initState = ArmorState.Stop;
        }
    }

    public void ContactWithSomethingDuring()
    {
        _initRushTime = _rushTime;
    }
}
