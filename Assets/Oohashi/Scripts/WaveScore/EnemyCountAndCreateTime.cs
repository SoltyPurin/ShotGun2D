using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class EnemyCountAndCreateTime : MonoBehaviour
{
    [SerializeField, Header("プレイヤーの被弾スクリプト")]
    private PlayerDamageKnockBack _playerDamage = default;

    [SerializeField, Header("コンボカウンター")]
    private ComboCounter _comboCounter = default;

    [SerializeField, Header("リアルタイムでスコアを表示するスクリプト")]
    private RealTimeScoreCircle _realTimeCircle = default;

    [SerializeField, Header("敵一体倒すのに想定される最大時間")]
    private float _expectedClearTime = 10;

    [SerializeField, Header("被弾スコアを出す際に敵の数に掛ける数字")]
    private float _damageMultiplication = 0.3f;

    [SerializeField, Header("スコアデータ")]
    private ScoreData _scoreData = default;

    [SerializeField, Header("ボスを倒すのに想定される時間")]
    private float _bossExpectedTime = 50;

    [SerializeField,Header("中ボスを倒すのに想定される時間")]
    private float _mediumBossExpectedTime = 30;

    [SerializeField, Header("ボス戦の時は想定時間の何割以内にクリアすればSランクか")]
    private float _bossTimeSRankRatio = 0.3f;

    [SerializeField, Header("ボス戦の時は想定時間の何割以内にクリアすればAランクか")]
    private float _bossTimeARankRatio = 0.6f;

    [SerializeField, Header("何割以内にクリアすればSランクか")]
    private float _timeSRankRatio = 0.6f;

    [SerializeField, Header("何割以内にクリアすればAランクか")]
    private float _timeARankRatio = 0.9f;

    [SerializeField, Header("一回の被弾で減らす最低値")]
    private float _oneDamageDecExTime = 3;

    //一回の被弾でタイムから減らす値
    private float _damageDecValue = 0;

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
    public float InitWaveTime
    {
        get { return _initWaveTime; }
    }

    private bool _canCountTimer = false;

    private const int SRANK = 3;

    private const int ARANK = 2;

    private const int BRANK = 1;

    //時間のランクを入れる
    private int _timeRank = 0;

    //被弾のランクを入れる
    private int _damageRank = 0;


    public void EnemyCount(int count,int difficulty, Wave.WaveEnemyType type)
    {
        Debug.Log(type);
        switch (type)
        {
            case Wave.WaveEnemyType.Normal:
                _baseTime = count * _expectedClearTime;
                _sRankTime = _baseTime * _timeSRankRatio;
                _aRankTime = _baseTime * _timeARankRatio;
                break;

            case Wave.WaveEnemyType.Boss:
                _baseTime = count *_bossExpectedTime;
                _sRankTime = _baseTime * _bossTimeSRankRatio;
                _aRankTime = _baseTime * _bossTimeARankRatio;
                break;

            case Wave.WaveEnemyType.MediumBoss:
                _baseTime = count * _mediumBossExpectedTime;
                _sRankTime = _baseTime * _bossTimeSRankRatio;
                _aRankTime = _baseTime * _bossTimeARankRatio;
                break;
        }

        Debug.Log("今回のSランクの時間は" + _sRankTime);

        _damageDecValue = _oneDamageDecExTime * difficulty;
        

        _baseRankDamage = Mathf.Ceil(count * _damageMultiplication);

        _realTimeCircle.SetValue(_sRankTime, _aRankTime,difficulty,_damageDecValue);

        StartCoroutine(TimerFlagStart());
    }

    private IEnumerator TimerFlagStart()
    {
        yield return new WaitForSeconds(1);

        _canCountTimer = true;

    }

    public void TakeDamage()
    {
        _initWaveTime += _damageDecValue;

        _realTimeCircle.Trenble();



        //_realTimeCircle.AddPenaltyTime(_damageDecValue);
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

        //if(_playerDamage.DamageCount <= _baseRankDamage)
        //{
        //    if(_playerDamage.DamageCount == _baseRankDamage)
        //    {
        //        _damageRank = ARANK;
        //    }
        //    else
        //    {
        //        _damageRank = SRANK;
        //    }
        //}
        //else
        //{
        //    _damageRank = BRANK;
        //}

        _scoreData.SetScore(_timeRank, _playerDamage.DamageCount,_initWaveTime);
        _playerDamage.ResetDamageCount();


        _initWaveTime = 0;
    }

}
