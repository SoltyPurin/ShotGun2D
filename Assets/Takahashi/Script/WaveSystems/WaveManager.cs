using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using UnityEngine;

/// <summary>
/// ウェーブを管理するクラス
/// </summary>
public class WaveManager : MonoBehaviour
{
    #region 変数
    private enum WaveType
    {
        Normal,
        Tutorial,
    }
    [SerializeField, Header("ウェーブのタイプ")]
    private WaveType _waveType = WaveType.Normal;

    [SerializeField, Header("ウェーブリスト")]
    private List<Wave> _waveList;
    public List<Wave> WaveList
    {
        get { return _waveList; }
    }

    [SerializeField, Min(0), Header("ウェーブの番号")]
    private int _waveIndex = 0;

    [SerializeField, Header("取得系")]
    private BGMControl_Ver2 _bgmControll = default;
    [SerializeField]
    private WaveUIManager _uiManager = default;
    [SerializeField]
    private ScoreManager _scoreManager = default;
    [SerializeField]
    private SceneTransitionManager _sceneTransitionManager = default;

    [SerializeField, Header("次に遷移するシーン")]
    private string _nextSceneName = default;
    public string NextSceneName
    {
        get { return _nextSceneName; }
    }

    [SerializeField, Header("遷移にかかる時間")]
    private float _transitionInterval = 3.0f;
    [SerializeField]
    private float _bossTransitionInterval = 5.0f;

    [SerializeField, Header("リスポーンを管理するスクリプト")]
    private PlayerRespawn _respawn = default;

    //ウェーブプレハブを格納する用のリスト
    private  List<Wave> _cloneList = new List<Wave>();
    private int _cloneIndex = 0;
    private float _transitionTimer = 0.0f;
    //ウェーブが終了したか
    private bool _listEnd = false;
    public bool ListEnd
    {
        get { return _listEnd; }
    }
    //ウェーブ遷移可能かどうか
    private bool _canTransition = true;
    private bool _startWave = false;
    //falseだった場合はウェーブ中trueでウェーブ遷移中
    public bool CanTransition
    {
        get { return _canTransition; }
    }
    //ボスウェーブかどうか
    private bool _isBossWave = false;
    public bool IsBossWave
    {
        get { return _isBossWave; }
    }

    //ウェーブが切り替わった瞬間だけtrue
    private bool _isChangeWaveMoment = false;
    public bool IsChangeWaveMoment
    {
        get { return _isChangeWaveMoment; }
    }

    //各種定数
    private const float CUT_ON_TIME = 1.0f;
    private const float CUT_ON_VALUE = 1000f;
    private const float CUT_OFF_TIME = 3.0f;
    private const float FADE_OUT_TIME = 3.0f;

    #endregion

    #region シングルトン化
    [HideInInspector]
    public static WaveManager _instance;

    private void Awake()
    {
        if(_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    private void Start()
    {
        //数値の初期化
        _transitionTimer = 0.0f;
        _cloneList.Clear();
    }

    private void FixedUpdate()
    {
        if (_startWave)
        {
            if (_canTransition)
            {
                WaveDelete();
            }
            else
            {
                WaveTransition();
            }
        }
    }

    /// <summary>
    /// ウェーブを開始する用のメソッド
    /// </summary>
    /// <param name="index">index番目のウェーブを複製しcloneListに格納する。</param>
    public void StartWave(int index)
    {
        if(!_startWave)
        {
            _startWave = true;
        }
        _uiManager.ReMoveRank();
        //ウェーブタイプによって挙動を変える
        int waveCount = index + 1;
        //ボスウェーブだった場合、BOSSと表示しBGMを変える。
        if (_waveList[index]._waveType == Wave.WaveType.Boss)
        {
            _isBossWave = true;
            _uiManager.TextChange("BOSS", 0);
            _uiManager.HiddenText(0);
            _bgmControll.BGM_Start(1);
        }
        else
        //普通のウェーブだった場合、現在ウェーブ数を表示する。
        {
            //初回だった場合BGMを流すよ
            if (index == 0)
            {
                _bgmControll.BGM_Start(0);
            }
            switch (_waveType)
            {
                case WaveType.Normal:
                    _uiManager.TextChange("Wave " + waveCount, 0);
                    _uiManager.TextChange(waveCount + " / " + _waveList.Count, 1);
                    _uiManager.HiddenText(0);
                    _uiManager.HiddenText(1);
                    break;
            }
        }
        //Listにウェーブプレハブをコピーし追加
        _cloneList.Add((Wave)Instantiate(_waveList[index]));
    }

    /// <summary>
    /// ウェーブの削除判定、及び次ウェーブ移行判定用のメソッド
    /// </summary>
    private void WaveDelete()
    {
        _isChangeWaveMoment = false;
        for (int i = 0; i < _cloneList.Count; i++)
        {
            //ウェーブが終了可能だった場合、ウェーブを削除する。
            if(_cloneList[i] && _cloneList[i].IsDelete())
            {
                Destroy(_cloneList[i].gameObject);
            }
        }

        //ウェーブがリストに存在しない、あるいは全て終わった場合リターン
        if(_waveList.Count <= 0 || IsEnd())
        {
            return;
        }

        //ウェーブ終了可能なら次のウェーブへ
        if (_cloneList[_cloneIndex].IsEnd())
        {
            NextWave();
        }
    }

    /// <summary>
    /// ウェーブ移行用メソッド
    /// </summary>
    private void NextWave()
    {
        //ウェーブがまだ残っているなら次のウェーブへ
        if(_waveIndex < (_waveList.Count - 1))
        {
            //それぞれの指標をプラスする
            _waveIndex++;
            _cloneIndex++;
            if (_respawn != null)
            {
                _respawn.CountUp();
            }
            _canTransition = false;

            //StartWave(_waveIndex);
        }
        //残っていないなら終了
        else
        {           
            _listEnd = true;
            _scoreManager.TextAlpha(true);
            if(_waveType != WaveType.Tutorial)
            {
                _scoreManager.ScoreCalculation();
            }
            _sceneTransitionManager._state = SceneTransitionManager.TransitionState.FadeOut;
        }
    }

    /// <summary>
    /// 終了判定用メソッド
    /// </summary>
    /// <returns>_listEndの値をそのまま返す</returns>
    public bool IsEnd()
    {
        return _listEnd;
    }

    /// <summary>
    /// ウェーブ遷移時の演出を管理するメソッド
    /// </summary>
    private void WaveTransition()
    {
        //ウェーブタイプによって演出を変える。
        if(_waveList[_waveIndex]._waveType == Wave.WaveType.Boss)
        {
            //ウェーブタイプがBOSSの場合、今流れているBGMをフェードアウトさせる。
            if(_transitionTimer <= 0)
            {
                _uiManager.PopText("WAVE CLEAR", 0);
                _bgmControll.BGMFade_Out(FADE_OUT_TIME, 0);
                _scoreManager.TextAlpha(true);

            }
            //timerの値が_bossTransitionInterval以上になったらbgmをフェードインさせる。
            else if(_transitionTimer >= _bossTransitionInterval)
            {
                _respawn.Respawn();
                _transitionTimer = 0;
                _bgmControll.BGMFade_In(0, _bgmControll._bgmVolume);
                StartWave(_waveIndex);
                _canTransition = true;
                _scoreManager.TextAlpha(false);
                _isChangeWaveMoment = true;
            }

            if (!_canTransition)
            {
                _transitionTimer += Time.deltaTime;
            }
        }
        //Bossウェーブでない場合
        else
        {
            //ウェーブが終わったらWaveClearと表示し、BGMをハイカットし、タイマーを止める。
            if (_transitionTimer <= 0)
            {
                switch (_waveType)
                {
                    case WaveType.Normal:
                        _uiManager.PopText("WAVE CLEAR", 0);
                        _scoreManager.TextAlpha(true);
                        break;
                }
                _bgmControll.HiCutOn(CUT_ON_VALUE, CUT_ON_TIME);
            }
            else if (_transitionTimer >= _transitionInterval)
            {
                if(_respawn != null)
                {
                    _respawn.Respawn();
                }
                _transitionTimer = 0;
                _bgmControll.HiCutOff(22000f, CUT_OFF_TIME);
                StartWave(_waveIndex);
                _isChangeWaveMoment = true;
                _canTransition = true;
                switch (_waveType)
                {
                    case WaveType.Normal:
                        _scoreManager.TextAlpha(false);
                        break;
                }
            }

            if(!_canTransition)
            {
                _transitionTimer += Time.deltaTime;
            }  
        }
    }
}
