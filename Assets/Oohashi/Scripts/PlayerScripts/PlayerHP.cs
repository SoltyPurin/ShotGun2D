using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHP : MonoBehaviour
{
    [SerializeField, Header("ãÚÇÁÇ§É_ÉÅÅ[ÉW")]
    private int _hpValue = 5;

    private string _initSceneName = default;

    private void Start()
    {
        _initSceneName = SceneManager.GetActiveScene().name;
    }
    public void TakeDamage()
    {
        _hpValue--;
        if (_hpValue <= 0)
        {
            DeathMethod();
        }
    }

    private void DeathMethod()
    {
        SceneManager.LoadScene(_initSceneName);
    }
}
