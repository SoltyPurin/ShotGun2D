using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRayCast : MonoBehaviour
{
    [SerializeField,Header("レイを飛ばす距離")] private float _rayDistance = 5f;
    [SerializeField, Header("移動スクリプト登録")] private EnemyMove _enemyMove = default;
    private GameObject _playerObject = default;
    private readonly string PLAYERTAGNAME = "Player";
    private void Start()
    {
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);
    }
    private void FixedUpdate()
    {
        Vector2 direction = (_playerObject.transform.position - transform.position).normalized;
        //RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, _rayDistance, LayerMask.GetMask("Hole"));
        int rayCount = 9;
        float maxAngle = 45f;
        float angleStep = (maxAngle * 2) / (rayCount - 1);

        for (int i = 0; i < rayCount; i++)
        {
            float angle = -maxAngle + angleStep * i;
            Vector2 rotatedDir = Quaternion.Euler(0, 0, angle) * direction;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, rotatedDir, _rayDistance, LayerMask.GetMask("Hole"));
            Debug.DrawRay(transform.position, rotatedDir * _rayDistance, Color.red);

            if (hit.collider != null)
            {
                _enemyMove.EnemyState = EnemyState.avoidance;
            }
        }
        //if (hit)
        //{
        //    _enemyMove.EnemyState = EnemyState.avoidance;
        //    Debug.DrawRay(transform.position, direction, Color.green);
        //}
        //else
        //{
        //    Debug.DrawRay(transform.position, direction, Color.red);
        //}
    }
}
