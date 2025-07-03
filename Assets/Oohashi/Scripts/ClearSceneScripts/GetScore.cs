using UnityEngine;
using UnityEngine.UI;
public class GetScore : MonoBehaviour
{
    private GameObject _scoreKeeper = default;
    private GetScoreManager _getScoreManager = default;
    [SerializeField, Header("スコアのテキスト")]
    private Text _scoreText = default;

    private readonly string SCORETAGNAME = "ScoreKeeper";

    private void Start()
    {
        _scoreKeeper = GameObject.FindWithTag(SCORETAGNAME);
        if(_scoreKeeper != null)
        {
            _getScoreManager = _scoreKeeper.GetComponent<GetScoreManager>();
            _scoreText.text = _getScoreManager.Score.ToString() + "seconds";
            Destroy(_scoreKeeper);
        }

    }
}
