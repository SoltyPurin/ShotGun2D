using System.Collections.Generic;
using UnityEngine;

public class SummonEnemy : MonoBehaviour
{
    [SerializeField] private GameObject _bombEnemy;

    [SerializeField]
    private List<GameObject> _enemyList;

    [SerializeField, Header("敵のポップ位置")]
    private GameObject _spawnPoint = default;
    [SerializeField, Header("敵のポップ位置間隔")]
    private float _enemyPopPos = 7;
    [SerializeField, Header("敵のポップ時間間隔")]
    private float _enemyPopTime = 10;


    private float _popTimer = 0;//タイマー

    private void Start()
    {
        _popTimer = _enemyPopTime - 5;
    }
    private void Update()
    {
        _popTimer += Time.deltaTime;
        if (_popTimer >= _enemyPopTime)
        {
            PopEnemy();
        }

    }

    //敵生成
    private void PopEnemy()
    {
        Vector3 enemy1Pos = new Vector3(_spawnPoint.transform.position.x,
    _spawnPoint.transform.position.y + _enemyPopPos,
    _spawnPoint.transform.position.z);
        GameObject bomb = Instantiate(_bombEnemy, enemy1Pos, Quaternion.identity);
        WaveObj spawnBomb = bomb.GetComponent<WaveObj>();
        spawnBomb.PopAnim();

        int index = Random.Range(0, _enemyList.Count);
        Vector3 enemy2Pos = new Vector3(_spawnPoint.transform.position.x + _enemyPopPos,
            _spawnPoint.transform.position.y - _enemyPopPos,
            _spawnPoint.transform.position.z);
        GameObject en2 = Instantiate(_enemyList[index], enemy2Pos, Quaternion.identity);
        WaveObj spawnEn2 = en2.GetComponent<WaveObj>();
        spawnEn2.PopAnim();

        int index2 = Random.Range(0, _enemyList.Count);
        Vector3 enemy3Pos = new Vector3(_spawnPoint.transform.position.x - _enemyPopPos,
            _spawnPoint.transform.position.y - _enemyPopPos,
            _spawnPoint.transform.position.z);
        GameObject en3 = Instantiate(_enemyList[index2], enemy3Pos, Quaternion.identity);
        WaveObj spawnEn3 = en3.GetComponent<WaveObj>();
        spawnEn3.PopAnim();
        _popTimer = 0;
    }
}
