using UnityEngine;
using UnityEngine.UI;
public class GetScore : MonoBehaviour
{
    private GameObject _scoreKeeper = default;
    private GetScoreManager _getScoreManager = default;
    [SerializeField, Header("スコアのテキスト")]
    private Text _scoreText = default;
    private void Start()
    {
        _scoreKeeper = GameObject.FindWithTag("ScoreKeeper");
        if(_scoreKeeper != null)
        {
            Debug.Log("あります");
            _getScoreManager = _scoreKeeper.GetComponent<GetScoreManager>();
            _scoreText.text = _getScoreManager.Score.ToString();
            Destroy(_scoreKeeper);
        }

    }
}
