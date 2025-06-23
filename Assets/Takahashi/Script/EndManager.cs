using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// ウェーブを終了する際に使用するクラス
/// </summary>
public class EndManager : MonoBehaviour
{
    //シーン遷移に必要なenum
    public enum EndState
    {
        Normal,
        FadeOut,
        SceneTransition,
    }

    [SerializeField, Header("取得系")]
    private ScoreManager _scoreManager = default;
    [SerializeField]
    private WaveUIManager _waveUIManager = default;
    [SerializeField]
    private BGMControl_Ver2 _bgmControll = default;

    [SerializeField, Header("シーン遷移にかかる時間")]
    private float _transitionTime = 5.0f;
    private float _sceneTransitionTime = 3.0f;

    [SerializeField, Header("次に遷移するシーン")]
    private string _nextScene = default;

    [SerializeField, Header("フェードアウト音に使うオーディオソース")]
    private AudioSource _audioSource = default;

    [SerializeField, Header("遷移時の音")]
    private AudioClip _audioClip = default;

    [SerializeField, Header("デストロイしないようにする？")]
    private bool _dontDestroy = true;

    [HideInInspector]
    private float _score = 0;
    public float GetScore
    {
        get { return _score; }
    }
    [HideInInspector]
    public EndState _state = EndState.Normal;
    [HideInInspector]
    public bool _transition = false;

    private float _timer = 0;
    private bool _sceneLoadTransition = false;

    #region シングルトン化
    [HideInInspector]
    public static EndManager _instance;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            if (_dontDestroy)
            {
                DontDestroyOnLoad(gameObject);
            }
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
        _score = 0;
        _timer = 0;
        _transition = false;
    }

    private void FixedUpdate()
    {
        //シーン遷移をswitchによって管理
        switch (_state)
        {
            case EndState.Normal:
                break;

            case EndState.FadeOut:
                GameFadeOut();
                break;

            case EndState.SceneTransition:
                SceneTransition();
                break;
        }
    }

    /// <summary>
    /// ウェーブ終了時に次のシーンに移動する用のメソッド（_nextSceneに移動するシーンの名前を書いている必要アリ）
    /// </summary>
    public void FinishStage()
    {
        //ScoreManagerからゲームのスコアを持ってきて変数内に保存
        if(_scoreManager != null)
        {
            _score = _scoreManager.ScoreCalculation();
            if (_nextScene != "")
            {
                SceneManager.LoadScene(_nextScene);
            }
        }       
    }

    /// <summary>
    /// ウェーブ終了からフェードアウトまでの管理用のメソッド
    /// </summary>
    private void GameFadeOut()
    {
        //_timerが_transitionTime以上になったらフェードアウトさせる。
        if(_timer <= 0)
        {
            _waveUIManager.PopText("VICTORY", 0);
        }
        else if(_timer >= _transitionTime)
        {
            _timer = 0;
            _waveUIManager.FadeOutImage();
            _audioSource.PlayOneShot(_audioClip);
            _bgmControll.BGMFade_Out(1, 0);
            _state = EndState.SceneTransition;
            return;
        }

        _timer += Time.deltaTime;
    }

    /// <summary>
    /// フェードアウト後からシーン遷移までの管理用メソッド
    /// </summary>
    private void SceneTransition()
    {
        //_timerが_sceneTransitionTime以上になったらシーンを移動する。
        if(_timer >= _sceneTransitionTime)
        {
            _timer = 0;
            FinishStage();
            return;
        }

        _timer += Time.deltaTime;
    }
}
