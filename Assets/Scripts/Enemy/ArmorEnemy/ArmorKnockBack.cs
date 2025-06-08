using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmorKnockBack : EnemyKnockBack
{
    [Header("どれくらいの角度を正面とするか")]
    [SerializeField] private float _flont = 30;
    private float _guardKnockbackForce = 8; //ガードしたときにforceに代入する値
    private bool _isFromFlont = false;
    public bool IsFromFlont
    {
        get { return _isFromFlont; }
    }
    public override void SetDirectionAndForce(Vector2 playerDirection, float chargeTime)
    {
        _blowAwayDirection = ((playerDirection - (Vector2)this.transform.position) * -1).normalized;
        float angle = Vector2.Angle(transform.up, (playerDirection - (Vector2)this.transform.position).normalized);
        bool isFromFront = angle <_flont;
        _canKnockBack = true;
        if (isFromFront)
        {
            Debug.Log("ガード");
            _force = _guardKnockbackForce;
        }
        else
        {
            _powValue = Mathf.Pow(chargeTime, 5f);
            //最低3からpowValueまでの間で線形補正を行い、チャージ値ごとの吹き飛ばしをなめらかに
            _force = Mathf.Lerp(3, _powValue, 0.5f);
        }
    }
}
