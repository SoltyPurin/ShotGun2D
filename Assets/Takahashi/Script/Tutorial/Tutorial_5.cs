using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 五番目のチュートリアル用のスクリプト
/// </summary>
public class Tutorial_5 : Tutorial_4
{
    [SerializeField, Header("コイン増量サービス")]
    private SoulKeep _coinKeep = default;

    private void Start()
    {
        _coinKeep = GameObject.FindGameObjectWithTag("Player").GetComponent<SoulKeep>();
    }
    private void FixedUpdate()
    {
        switch (_state)
        {
            case State.Tutorial:
                if (_coinKeep.UseFullSoul < 10)
                {
                    _coinKeep.AdditionCoin();
                }
                break;

            //case State.Transition:
            //    Transition();
            //    break;
        }
    }
}
