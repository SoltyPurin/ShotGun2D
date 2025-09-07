using System.Collections.Generic;
using UnityEngine;

public class SummonEnemy : MonoBehaviour
{
    [SerializeField] private GameObject _bombEnemy;
    [SerializeField] private GameObject _enemySpawnPoint;

    [SerializeField]
    private List<GameObject> _enemyList;

    [Header("敵のポップ時間間隔")]
    [SerializeField] private float _enemyPopTime = 10;
    [Header("敵のポップ位置間隔")]
    [SerializeField] private float _enemyPopPos = 7;

    private float _popTimer = 0;//タイマー

    private void Start()
    {
        _popTimer = _enemyPopTime-5;
    }
    private void Update()
    {
        _popTimer += Time.deltaTime;
        if (_popTimer >= _enemyPopTime)
        {
            PopEnemy();
        }
            
    }

    private void PopEnemy()
    {
        Vector3 enemy1Pos = new Vector3(_enemySpawnPoint.transform.position.x,
    _enemySpawnPoint.transform.position.y + _enemyPopPos,
    _enemySpawnPoint.transform.position.z);
       GameObject bomb= Instantiate(_bombEnemy, enemy1Pos, Quaternion.identity);
        WaveObj spawnBomb = bomb.GetComponent<WaveObj>();
        spawnBomb.PopAnim();

        int index = Random.Range(0, _enemyList.Count);
        Vector3 enemy2Pos = new Vector3(_enemySpawnPoint.transform.position.x + _enemyPopPos,
            _enemySpawnPoint.transform.position.y - _enemyPopPos,
            _enemySpawnPoint.transform.position.z);
        GameObject en2= Instantiate(_enemyList[index], enemy2Pos, Quaternion.identity);
        WaveObj spawnEn2 = en2.GetComponent<WaveObj>();
        spawnEn2.PopAnim();

        int index2 = Random.Range(0, _enemyList.Count);
        Vector3 enemy3Pos = new Vector3(_enemySpawnPoint.transform.position.x - _enemyPopPos,
            _enemySpawnPoint.transform.position.y - _enemyPopPos,
            _enemySpawnPoint.transform.position.z);
        GameObject en3 =Instantiate(_enemyList[index2], enemy3Pos, Quaternion.identity);
        WaveObj spawnEn3 = en3.GetComponent<WaveObj>();
        spawnEn3.PopAnim();
        _popTimer = 0;
    }//敵生成
}
