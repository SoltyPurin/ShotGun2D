using UnityEngine;

public class GetScoreManager : MonoBehaviour
{
    [SerializeField, Header("æ“¾Œn")]
    private ScoreManager _scoreManager = default;

    private int _score = 0;
    public float Score
    {
        get { return _score; }
    }

    private void Awake()
    {
        DontDestroyOnLoad(this);
    }

    private void Start()
    {
        _score = 0;
    }

    /// <summary>
    /// “n‚³‚ê‚½ƒXƒRƒA‚ğ•Û‘¶‚·‚é(Œ»İ‚ÍintŒ^‚ÌŠÔ)
    /// </summary>
    /// <param name="score"></param>
    public void GetScore(int score)
    {
        _score = score; 
    }
}
