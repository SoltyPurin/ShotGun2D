using UnityEngine;
using UnityEngine.UI;
public class GetScore : MonoBehaviour
{
    private GameObject _endManagerObject = default;
    private EndManager _endMangerScript = default;
    [SerializeField, Header("スコアのテキスト")]
    private Text _scoreText = default;
    private void Start()
    {
        _endManagerObject = GameObject.FindWithTag("EndManager");
        _endMangerScript = _endManagerObject.GetComponent<EndManager>();
        _scoreText.text = _endMangerScript.GetScore.ToString();
    }
}
