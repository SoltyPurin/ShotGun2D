using UnityEngine;

public class GetScoreManager : MonoBehaviour
{
    [SerializeField, Header("æ“¾Œn")]
    private ScoreManager _scoreManager = default;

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
        DontDestroyOnLoad(this);
    }

    private void Start()
    {
        _minuteScore = 0;
    }

    /// <summary>
    /// “n‚³‚ê‚½ƒXƒRƒA‚ğ•Û‘¶‚·‚é(Œ»İ‚ÍintŒ^‚ÌŠÔ)
    /// </summary>
    /// <param name="minute"></param>
    public void GetScore(int minute , float seconds)
    {
        _minuteScore = minute; 
        _secondScore = seconds;
    }
}
