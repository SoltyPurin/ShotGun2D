using UnityEngine;
using UnityEngine.SceneManagement;

public class EndManager : MonoBehaviour
{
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

    [SerializeField, Header("オーディオソース")]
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
        _score = 0;
        _timer = 0;
        _transition = false;
    }

    private void FixedUpdate()
    {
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

    public void FinishStage()
    {
        if(_scoreManager != null)
        {
            _score = _scoreManager.ScoreCalculation();
            if (_nextScene != "")
            {
                SceneManager.LoadScene(_nextScene);
            }
        }

        
    }

    private void GameFadeOut()
    {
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

    private void SceneTransition()
    {
        if(_timer >= _sceneTransitionTime)
        {
            _timer = 0;
            FinishStage();
            return;
        }

        _timer += Time.deltaTime;
    }
}
