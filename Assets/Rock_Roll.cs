using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Rock_Roll : MonoBehaviour
{
    private Vector2 velocity;//velocityが使えないため計算用の変数名
    private Vector2 LastPosition;//最後(直前)の場所
    private GameObject Rock;//岩の情報

    [SerializeField] private SpriteRenderer Rock_SpriteRenderer;//スプライトレンダラー
    private Material targetMaterial;//マテリアルデータ
    private Vector2 prevPos;     // 前フレームの位置
    private Vector2 calcVelocity; // 自前で計算した速度
    void Start()
    {
        Rock_SpriteRenderer.material = Instantiate(Rock_SpriteRenderer.material);
        targetMaterial = Rock_SpriteRenderer.material;
        //岩の情報を取得
        Rock = this.gameObject;
        //マテリアル内のvector2変数を取得(マテリアルをずらすやつ)
        //Vector2 vec = targetMaterial.GetVector("_Vector2"); // Vector2で受ける
        prevPos = transform.position; // 初期位置を記録

        // 初期化
        LastPosition = transform.position; 
        targetMaterial.SetVector("_Vector2", new Vector2(0, 0f));
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return; // NaN防止

        velocity = ((Vector2)Rock.transform.position - LastPosition) / dt;

        const float step = 0.1f; // 丸め幅（0.5f等に変更可）
        velocity = new Vector2(
            Mathf.Floor(velocity.x / step) * step,
            Mathf.Floor(velocity.y / step) * step
        );

        velocity = Vector2.ClampMagnitude(velocity, 10f); // 方向は保持して上限だけ

        LastPosition = Rock.transform.position;

        Vector2 m = targetMaterial.GetVector("_Vector2");
        Vector2 current = new Vector2(-m.x, -m.y);
        Vector2 newValue = current + velocity * dt;
        targetMaterial.SetVector("_Vector2", new Vector2(-newValue.x, -newValue.y));
    }

}
