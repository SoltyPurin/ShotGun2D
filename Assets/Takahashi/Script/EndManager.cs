using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndManager : MonoBehaviour
{
    [SerializeField, Header("取得系")]
    private ScoreManager _scoreManager = default;
    [SerializeField]
    private WaveUIManager _waveUIManager = default;

    [SerializeField, Header("シーン遷移にかかる時間")]
    private float _transitionTime = 5.0f;

    [HideInInspector]
    public float _score = 0;
    [HideInInspector]
    public bool _transition = false;

    private float _timer = 0;

    #region シングルトン化
    [HideInInspector]
    public static EndManager _instance;

    private void Awake()
    {
        if (_instance == null)
        {
            DontDestroyOnLoad(gameObject);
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
        _score = 0;
        _timer = 0;
        _transition = false;
    }

    private void FixedUpdate()
    {
        if (_transition)
        {
            SceneTransition();
        }
    }

    public void FinishStage()
    {
        _score = _scoreManager.ScoreCalculation();
        SceneManager.LoadScene("ResultScene");
    }

    private void SceneTransition()
    {
        if(_timer <= 0)
        {
            _waveUIManager.PopText("VICTORY");
        }
        else if(_timer >= _transitionTime)
        {
            _waveUIManager.FadeInImage();
        }

        _timer += Time.deltaTime;
    }
}
