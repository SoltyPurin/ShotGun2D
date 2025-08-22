using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnedMovieScript : MonoBehaviour
{
    [SerializeField]
    private GameObject _boss = default;
    private SceneTransitionManager _sceneTransitionManager = default;
    protected SoulKeep _coinKeep = default;
    private readonly string PLAYERTAGNAME = "Player";
    private GameObject[] _enemyObjects = default;
    private GameObject[] _enemyObjects2 = default;
    private GameObject _player = default;
    private GameObject _waveManager = default;

    private void Start()
    {
        _player = GameObject.FindWithTag(PLAYERTAGNAME);
        _coinKeep = _player.GetComponent<SoulKeep>();
        _waveManager = GameObject.FindWithTag("WaveManager");
        _sceneTransitionManager = _waveManager.GetComponent<SceneTransitionManager>();
    }
    public void MovieEnd()
    {
        _coinKeep.AdditionCoin();
        _enemyObjects = GameObject.FindGameObjectsWithTag("Enemy");
        _enemyObjects2 = GameObject.FindGameObjectsWithTag("Armor");
        foreach (GameObject enemy in _enemyObjects)
        {
            GameObject.Destroy(enemy);
        }
        foreach (GameObject enemy2 in _enemyObjects2)
        {
            GameObject.Destroy(enemy2);
        }
        Destroy(_boss);
    }

}
