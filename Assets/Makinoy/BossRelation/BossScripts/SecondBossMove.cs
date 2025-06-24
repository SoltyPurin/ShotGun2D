using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecondBossMove : BossMove
{
    private bool _isChangeFallAreaSize = false;
    protected override void Start()
    {
        base.Start();
        _langeList = new float[] { 0, 15, 30, 45, 60 };
    }
    private void FixedUpdate()
    {
        Debug.Log("現在のステートは" + _currentState);
        //第二形態じゃないと処理しない
        if (_initBossForm == BossForm.Second)
        {
            StateAction();
            if (!_isChangeFallAreaSize)
            {
                _isChangeFallAreaSize = true;
                _fallAttackArea.transform.localScale = new Vector2(10, 12);
            }
        }
    }
}
