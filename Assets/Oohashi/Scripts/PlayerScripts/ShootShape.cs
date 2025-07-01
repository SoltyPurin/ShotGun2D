using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootShape : MonoBehaviour
{
    [SerializeField] private LineRenderer _lenderer = default;

    [SerializeField] private ShootRange _shootRange = default;

    [SerializeField] private InputPlayerShot _playerShot = default;

    [SerializeField, Header("プレイヤーのステート")]
    private PlayerStateManager _playerState = default;

    private Vector3 _notShootTimeDirection = default;
    public Vector3 NotShootTimeDirection
    {
        set { _notShootTimeDirection = value; }
    }

    private float _width = default;

    private void Update()
    {
        if(_playerState.PlayerState == PlayerState.Ultimate)
        {
            return; //ウルト状態だったら処理しない
        }
        _lenderer.startWidth = 0.1f;//線の幅
        _lenderer.endWidth = 0.1f;//線の幅
        float t = Mathf.Clamp01(_playerShot.ChargeValue / 2f);
        float radius = Mathf.Lerp(6.5f, _shootRange.MaxRange, t);
        float maxAngle = Mathf.Lerp(90f, 15f, t);
        bool isMaxCharge = (_playerShot.ChargeValue >= 2);
        if (isMaxCharge)
        {
            _width = radius * Mathf.Tan(Mathf.Deg2Rad * (_shootRange.MaxAngle / 2));

        }
        else
        {
            _width = radius * Mathf.Tan(Mathf.Deg2Rad * (maxAngle / 2));
        }


        _lenderer.positionCount = 5; //頂点の数、終点と始点をつなげるために5個用意

        Vector3 leftBottom = new Vector3(0, 0, 0);//左下
        Vector3 leftTop = new Vector3(-_width, radius, 0);//左上
        Vector3 rightTop = new Vector3(_width, radius, 0);//右上
        Vector3 rightBottom = new Vector3(0, 0, 0);//右下
        //プレイヤーの向いてる方に回転
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, _notShootTimeDirection);

        leftBottom = rotation * leftBottom + transform.position;
        leftTop = rotation * leftTop + transform.position;
        rightTop = rotation * rightTop + transform.position;
        rightBottom = rotation * rightBottom + transform.position;

        _lenderer.SetPosition(0, leftBottom);
        _lenderer.SetPosition(1, leftTop);
        _lenderer.SetPosition(2, rightTop);
        _lenderer.SetPosition(3, rightBottom);
        _lenderer.SetPosition(4, leftBottom); // 戻る

    }

    public void UltShape(Vector3 direction)
    {
        _lenderer.startWidth = 0.1f;//線の幅
        _lenderer.endWidth = 0.1f;//線の幅
        float radius = 15;       // 射程固定
        float maxAngle = 80f;     // 前方90度以内だけ
        float width = radius * Mathf.Tan(Mathf.Deg2Rad * (maxAngle / 2));


        _lenderer.positionCount = 5; //頂点の数、終点と始点をつなげるために5個用意

        Vector3 leftBottom = new Vector3(0, 0, 0);//左下
        Vector3 leftTop = new Vector3(-width, radius, 0);//左上
        Vector3 rightTop = new Vector3(width, radius, 0);//右上
        Vector3 rightBottom = new Vector3(0, 0, 0);//右下
        //プレイヤーの向いてる方に回転
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, direction);

        leftBottom = rotation * leftBottom + transform.position;
        leftTop = rotation * leftTop + transform.position;
        rightTop = rotation * rightTop + transform.position;
        rightBottom = rotation * rightBottom + transform.position;

        _lenderer.SetPosition(0, leftBottom);
        _lenderer.SetPosition(1, leftTop);
        _lenderer.SetPosition(2, rightTop);
        _lenderer.SetPosition(3, rightBottom);
        _lenderer.SetPosition(4, leftBottom); // 戻る


    }
    //public void FanShape(Vector3 direction,float chargeTime,float maxAngle)
    //{
    //    _lenderer.startWidth = 0.1f;//線の幅
    //    _lenderer.endWidth = 0.1f;//線の幅

    //    float t = Mathf.Clamp01(chargeTime / 2f);
    //    float radius = Mathf.Lerp(6.5f,_shootRange.MaxRange, t);
    //    float width = radius * Mathf.Tan(Mathf.Deg2Rad * (maxAngle / 2));


    //    _lenderer.positionCount = 5; //頂点の数、終点と始点をつなげるために5個用意

    //    Vector3 leftBottom = new Vector3(0, 0, 0);//左下
    //    Vector3 leftTop = new Vector3(-width, radius, 0);//左上
    //    Vector3 rightTop = new Vector3(width, radius, 0);//右上
    //    Vector3 rightBottom = new Vector3(0, 0, 0);//右下
    //    //プレイヤーの向いてる方に回転
    //    Quaternion rotation = Quaternion.FromToRotation(Vector3.up, direction);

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
