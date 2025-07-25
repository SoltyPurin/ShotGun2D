using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinControl : MonoBehaviour
{
    /*
    crrent  
    target  
    speed   
    */
    float current = 0f;
    float target = 1f;
    float speed = 2f;

    /*
    startPos    最初のPosition
    startPos    移動後のPosition
    */
    Vector3 startPos;
    Vector3 targetPos;

    void Start()
    {
        // 現在位置を記録
        startPos = transform.position;

        // ランダムなX軸の位置を設定
        float random_XPosition = Random.Range(-2f, 2f);

        //Vector3形式に変換
        targetPos = startPos + new Vector3(random_XPosition, 0f, 0f);
    }

    //左右に移動させる処理
    void Update()
    {
        //mathfで計算
        current = Mathf.Lerp(current, target, Time.deltaTime * speed);

        //mathfで計算した結果
        transform.position = Vector3.Lerp(startPos, targetPos, current);
    }

    //Coin(自身)を消す処理
    public void DestroyParent()
    {
        if (transform.parent.gameObject == null)
        {
            return;
        }
        Destroy(transform.parent.gameObject);
    }
}
