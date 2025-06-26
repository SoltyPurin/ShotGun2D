using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecondBossMove : BossMove
{
    private bool _isChangeFallAreaSize = false;
    [SerializeField, Header("銃弾の方向に加算する数値")]
    private float[] _attackAngle = new float[] { -30, -15, 0, 15, 30 };

    [SerializeField, Header("第二形態をわかりやすくするための腕")]
    private GameObject _musccleArm = default;
    protected override void Start()
    {
        base.Start();
        _langeList = _attackAngle;
        _musccleArm.SetActive(false);
    }
    private void FixedUpdate()
    {
        Debug.Log("現在のステートは" + _currentState);
        //第二形態じゃないと処理しない
        if (_initBossForm == BossForm.Second)
        {
            StateAction();
            if (!_isChangeFallAreaSize)//FallAreaのサイズ変更とBossのスプライト変更
            {
                _isChangeFallAreaSize = true;
                _fallAttackArea.transform.localScale = new Vector2(10, 12);
                _musccleArm.SetActive(true);
            }
        }
    }
}
