using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmorKnockBack : EnemyKnockBack
{
    [Header("どれくらいの角度を正面とするか")]
    [SerializeField] private float _flont = 30;
    [SerializeField, Header("回転体のオブジェクト")]
    private GameObject _rotateChildren = default;
    private float _guardKnockbackForce = 8; //ガードしたときにforceに代入する値
    private float _angle = default;
    private bool _isFromFlont = false;
    private readonly string PLAYERTAGNAME = "Player";
    public bool IsFromFlont
    {
        get { return _isFromFlont; }
    }
    private SEManager _seManager = default;
    private void Start()
    {
        GameObject seManagerObject = GameObject.FindWithTag("SEManager");
        _seManager = seManagerObject.GetComponent<SEManager>();
    }

    public void SetDirectionAndForce(Vector2 playerPos, float chargeTime,PlayerState state)
    {
        _blowAwayDirection = ((playerPos - (Vector2)this.transform.position) * -1).normalized;
        _angle = Vector2.Angle((playerPos - (Vector2)this.transform.position), _rotateChildren.transform.up.normalized);
        _isFromFlont = _angle <_flont;
        _canKnockBack = true;
        if (_isFromFlont && state == PlayerState.Normal)
        {
            Debug.Log("ガード");
            _force = _guardKnockbackForce;
            _seManager.PlayGuardSound();
        }
        else
        {
            Debug.Log("ガード不可");
            _powValue = Mathf.Pow(chargeTime, 5f);
            //最低3からpowValueまでの間で線形補正を行い、チャージ値ごとの吹き飛ばしをなめらかに
            _force = Mathf.Lerp(3, _powValue, 0.5f);
        }
    }

}
