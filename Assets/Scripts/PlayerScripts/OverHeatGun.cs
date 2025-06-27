using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OverHeatGun : MonoBehaviour
{
    [SerializeField, Header("オーバーヒートの値取得")]
    private OverHeat _overHeat = default;

    [SerializeField, Header("ショットガンのスプライト登録")]
    private SpriteRenderer _sprite = default;

    private float _red = 0;

    private void FixedUpdate()
    {
        float t = _overHeat.InitHeatGageValue / _overHeat.MaxHeatValue;
        _sprite.color = new Color(_red, 0, 0);
        _red = Mathf.Lerp(0, 1, t);

    }
}
