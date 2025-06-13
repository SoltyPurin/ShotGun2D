using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootShape : MonoBehaviour
{
    [SerializeField] private LineRenderer _lenderer = default;

    [SerializeField] private ShootRange _shootRange = default;

    private Vector3 _notShootTimeDirection = default;
    public Vector3 NotShootTimeDirection
    {
        set { _notShootTimeDirection = value; }
    }

    private void FixedUpdate()
    {
        _lenderer.startWidth = 0.1f;//線の幅
        _lenderer.endWidth = 0.1f;//線の幅

        float t = Mathf.Clamp01(0.1f / 2f);
        float radius = Mathf.Lerp(_shootRange.MaxRadius, 2.5f, t);
        float maxAngle = Mathf.Lerp(10f, 85f, t);
        float width = radius * Mathf.Tan(Mathf.Deg2Rad * (maxAngle / 2));


        _lenderer.positionCount = 5; //頂点の数、終点と始点をつなげるために5個用意

        Vector3 leftBottom = new Vector3(0, 0, 0);//左下
        Vector3 leftTop = new Vector3(-width, radius, 0);//左上
        Vector3 rightTop = new Vector3(width, radius, 0);//右上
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
        float radius = 20;       // 射程固定
        float maxAngle = 90f;     // 前方90度以内だけ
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
    public void FanShape(Vector3 direction,float chargeTime)
    {
        _lenderer.startWidth = 0.1f;//線の幅
        _lenderer.endWidth = 0.1f;//線の幅

        float t = Mathf.Clamp01(chargeTime / 2f);
        float radius = Mathf.Lerp(_shootRange.MaxRadius, 2.5f, t);
        float maxAngle = Mathf.Lerp(10f, 85f, t);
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
}
