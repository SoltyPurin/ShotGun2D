using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectionArrow : MonoBehaviour
{
    [SerializeField, Header("プレイヤーのオブジェクト")]
    private GameObject _playerObject = default;
    private Vector3 _direction = default;
    private Vector3 _enemyPosition = default;
    public Vector3 EnemyPosition
    {
        get { return _enemyPosition; }
    }


    private void FixedUpdate()
    {
        transform.position = _playerObject.transform.position;
        _direction = (FindNearEnemy("Enemy", "Armor") - transform.position).normalized;
        _enemyPosition = (FindNearEnemy("Enemy", "Armor"));
        float atanDirection = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, atanDirection );
    }

    private GameObject FindNearObject(string tagName, string armorTag)
    {
        List<GameObject> enemyList = new List<GameObject>();
        enemyList.AddRange(GameObject.FindGameObjectsWithTag(tagName));
        enemyList.AddRange(GameObject.FindGameObjectsWithTag(armorTag));
        GameObject nearest = null;
        float minDistance = float.MaxValue;
        foreach (GameObject enemy in enemyList)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                nearest = enemy;
            }
        }

        return nearest;

    }

    private Vector3 FindNearEnemy(string tagName,string armorTag)
    {
        List<GameObject> enemyList = new List<GameObject>();
        enemyList.AddRange(GameObject.FindGameObjectsWithTag(tagName));
        enemyList.AddRange(GameObject.FindGameObjectsWithTag(armorTag));
        GameObject nearest = null;
        float minDistance = float.MaxValue;
        foreach (GameObject enemy in enemyList)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                nearest = enemy;
            }
        }

        return nearest.transform.position;
    }
}
