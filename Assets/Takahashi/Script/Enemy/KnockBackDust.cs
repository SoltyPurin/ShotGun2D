using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnockBackDust : MonoBehaviour
{
    [SerializeField, Header("スクリプト取得")]
    private EnemyMove _enemyMove = default;

    [SerializeField, Header("エフェクト取得")]
    private ParticleSystem _dustParticle = default;

    [Range(0f, 0.2f)]
    [SerializeField, Header("パーティクル発生頻度")]
    private float _dustFormationPeriod = default;

    private float _counter = default;

    private void FixedUpdate()
    {
        switch (_enemyMove.EnemyState)
        {
            case EnemyState.knockback:
                PlayEffect();
                break;

            case EnemyState.move:
                _dustParticle.Stop();
                break;

            case EnemyState.fall:
                _dustParticle.Stop();
                break;
        }
    }

    private void PlayEffect()
    {
        if(_counter >= _dustFormationPeriod)
        {
            _dustParticle.Play();
            _counter = 0.0f;
        }

        _counter += Time.deltaTime;
    }
}
