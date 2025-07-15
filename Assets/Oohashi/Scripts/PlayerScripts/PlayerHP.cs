using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerHP : MonoBehaviour
{
    [SerializeField, Header("ãÚÇÁÇ§É_ÉÅÅ[ÉW")]
    private int _hpValue = 5;

    private GameObject _playerObject = default;

    private PlayerMove _playerMove = default;

    private InputPlayerShot _inputShot = default;

    private string _initSceneName = default;

    private void Start()
    {
        _initSceneName = SceneManager.GetActiveScene().name;
        _playerObject = GameObject.FindWithTag("Player");
        _playerMove = _playerObject.GetComponent<PlayerMove>();
        _inputShot = _playerObject.GetComponent<InputPlayerShot>();
    }
    public void TakeDamage()
    {
        return;
        _hpValue--;
        if (_hpValue <= 0)
        {
            _inputShot.DeathMethod();
            _playerMove.DeathMethod();
            StartCoroutine(DeathMethod());
        }
    }

    private IEnumerator DeathMethod()
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(_initSceneName);
    }
}
