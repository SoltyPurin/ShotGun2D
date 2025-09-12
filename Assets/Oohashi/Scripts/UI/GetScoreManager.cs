using UnityEngine;
using UnityEngine.SceneManagement;

public class GetScoreManager : MonoBehaviour
{
    [SerializeField, Header("éÊìæån")]
    private ScoreManager _scoreManager = default;

    private GetScoreManager _this = default;

    private int _minuteScore = 0;

    public int Minute
    {
        get { return _minuteScore; }
    }

    private float _secondScore = 0;
    public float Second
    {
        get { return _secondScore; }
    }

    private void Awake()
    {
        if (_this != null && _this != this)
        {
            Destroy(gameObject);
            return;
        }

        _this = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;

        //if(_this == null)
        //{
        //    _this = new GetScoreManager();
        //    SceneManager.sceneLoaded += OnSceneLoaded;
        //    DontDestroyOnLoad(this);
        //}
        //else
        //{
        //    Destroy(this.gameObject);
        //}
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isDestroySceneName = scene.name == "TutorialScene" || scene.name == "Title";
        if (isDestroySceneName && gameObject != null)
        {
            Destroy(this.gameObject);
        }

    }


    private void Start()
    {
        _minuteScore = 0;
    }

    /// <summary>
    /// ìnÇ≥ÇÍÇΩÉXÉRÉAÇï€ë∂Ç∑ÇÈ(åªç›ÇÕintå^ÇÃéûä‘)
    /// </summary>
    /// <param name="minute"></param>
    public void GetScore(int minute , float seconds)
    {
        _minuteScore = minute; 
        _secondScore = seconds;
    }
}
