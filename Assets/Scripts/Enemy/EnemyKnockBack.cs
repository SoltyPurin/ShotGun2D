using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyKnockBack : MonoBehaviour
{
    [SerializeField] private EnemyMove _enemyMove = default;
    private bool _canKnockBack = false;
    private float _powValue = default;
    private float _force = default;
    private Vector2 _blowAwayDirection = default;
    public void SetDirectionAndForce(Vector2 playerPos,float chargeTime)
    {
        _blowAwayDirection = ((playerPos - (Vector2)this.transform.position) * -1).normalized;
        //チャージ時間の乗を求める
        _powValue = Mathf.Pow(chargeTime, 4.5f);
        //最低3からpowValueまでの間で線形補正を行い、チャージ値ごとの吹き飛ばしをなめらかに
        _force = Mathf.Lerp(3, _powValue, 0.5f);

        _canKnockBack = true;
    }

    private void FixedUpdate()
    {
        if (!_canKnockBack)
        {
            return;
        }
        KnockBackMethod();
    }

    private void KnockBackMethod()
    {
        transform.position += (Vector3)_blowAwayDirection * _force * Time.fixedDeltaTime;
        _enemyMove.IsKnockBacking = true;
        if (_force >= 0)
        {
            _force -= 0.1f;
        }
        else
        {
            _enemyMove.IsKnockBacking = false;
        }
    }
}
