using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class EnemyCountAndCreateTime : MonoBehaviour
{
    [SerializeField, Header("ウェーブマネージャー")]
    private WaveUIManager _waveUIManager = default;

    [SerializeField, Header("プレイヤーの被弾スクリプト")]
    private PlayerDamageKnockBack _playerDamage = default;

    [SerializeField, Header("敵一体倒すのに想定される最大時間")]
    private float _expectedClearTime = 10;

    [SerializeField, Header("被弾スコアを出す際に敵の数に掛ける数字")]
    private float _damageMultiplication = 0.3f;

    //そのウェーブの被弾回数の基準
    private float _baseRankDamage = 0;

    //今回のウェーブの想定最大時間を代入
    private float _baseTime = 0;

    //今回のウェーブのSランク時間を代入
    private float _sRankTime = 0;

    //今回のウェーブのAランク時間を代入
    private float _aRankTime = 0;

    //そのウェーブの現在の経過時間
    private float _initWaveTime = 0;

    private string _rankText = "B";

    private bool _canCountTimer = false;

    private const int SRANK = 3;

    private const int ARANK = 2;

    private const int BRANK = 1;

    //時間のランクを入れる
    private int _timeRank = 0;

    //被弾のランクを入れる
    private int _damageRank = 0;

    //コンボのランクを入れる
    private int _comboRank = 0;


    public void EnemyCount(int count,int difficulty)
    {
        _baseTime = count * _expectedClearTime * difficulty;

        _sRankTime = _baseTime * 0.3f;

        _aRankTime = _baseTime * 0.6f;

        _baseRankDamage = Mathf.Ceil(count * _damageMultiplication);

        StartCoroutine(TimerFlagStart());
    }

    private IEnumerator TimerFlagStart()
    {
        yield return new WaitForSeconds(1);

        _canCountTimer = true;

    }


    private void FixedUpdate()
    {
        if (_canCountTimer)
        {
            _initWaveTime += Time.fixedDeltaTime;
        }
    }

    public void TimerStop()
    {
        _canCountTimer = false;

        if(_initWaveTime <= _sRankTime)
        {
            _timeRank = SRANK;
        }
        else if (_initWaveTime <= _aRankTime)
        {
            _timeRank = ARANK;
        }
        else
        {
            _timeRank = BRANK;
        }

        if(_playerDamage.DamageCount <= _baseRankDamage)
        {
            if(_playerDamage.DamageCount == _baseRankDamage)
            {
                _damageRank = ARANK;
            }
            else
            {
                _damageRank = SRANK;
            }
        }
        else
        {
            _damageRank = BRANK;
        }
        _playerDamage.ResetDamageCount();
    }

}
