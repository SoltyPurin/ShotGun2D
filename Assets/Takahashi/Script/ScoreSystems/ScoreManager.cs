using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [SerializeField, Header("Žæ“¾Œn")]
    private WaveManager _waveManager = default;
    [SerializeField]
    private Text _timeText = default;

    [HideInInspector]
    public float _scoreTimer = 0;

    private const int SCORE_MULTIPLE = 30;

    #region ƒVƒ“ƒOƒ‹ƒgƒ“‰»
    [HideInInspector]
    public static ScoreManager _instance;

    private void Awake()
    {
        if (_instance == null)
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
        _scoreTimer = 0;
    }

    private void FixedUpdate()
    {
       if(!_waveManager._canTransition || _waveManager._listEnd)
        {
            _scoreTimer += Time.deltaTime;
        }
    }

    public float ScoreCalculation()
    {
        float score = Mathf.FloorToInt(_scoreTimer);
        score *= SCORE_MULTIPLE;
        return score;
    }
}
