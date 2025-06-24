using UnityEngine;

public class GetScoreManager : MonoBehaviour
{
    [SerializeField, Header("Žæ“¾Œn")]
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

    public void GetScore(int score)
    {
        _score = score; 
    }
}
