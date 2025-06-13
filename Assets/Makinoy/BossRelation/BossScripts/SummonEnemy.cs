using System.Collections.Generic;
using UnityEngine;

public class SummonEnemy : MonoBehaviour
{
    [SerializeField] private GameObject _bombEnemy;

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
        Vector3 enemy1Pos = new Vector3(transform.position.x,
            transform.position.y + _enemyPopPos,
            transform.position.z);
        Instantiate(_bombEnemy, enemy1Pos, Quaternion.identity);

        int index = Random.Range(0, _enemyList.Count);
        Vector3 enemy2Pos = new Vector3(transform.position.x + _enemyPopPos,
            transform.position.y - _enemyPopPos,
            transform.position.z);
        Instantiate(_enemyList[index], enemy2Pos, Quaternion.identity);

        int index2 = Random.Range(0, _enemyList.Count);
        Vector3 enemy3Pos = new Vector3(transform.position.x - _enemyPopPos,
            transform.position.y - _enemyPopPos,
            transform.position.z);
        Instantiate(_enemyList[index2], enemy3Pos, Quaternion.identity);

        _popTimer = 0;
    }//敵生成
}
