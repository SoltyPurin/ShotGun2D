using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmorRotation : MonoBehaviour
{
    [Header("プレイヤーの方を向くまでの時間")]
    [SerializeField] private float _changeRotationTime = 5;
    private GameObject _playerObject = default;
    private float _initRotateTime = 0; //その方向のまま経過した時間
    [SerializeField] private Animator _animator = default;


    private void Start()
    {
        _playerObject = GameObject.FindWithTag("Player");
        _animator.enabled = false;
        Vector2 direction = (_playerObject.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90);
        //上3行で最初にプレイヤーの方を向かせる
    }
    private void FixedUpdate()
    {
        _initRotateTime += Time.fixedDeltaTime;
        Vector2 direction = (_playerObject.transform.position - transform.position).normalized;
        if (_initRotateTime >= _changeRotationTime)
        {
            //プレイヤーの座標から自分の座標を引くことで方向を取得
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle-90);
            _initRotateTime = 0;
        }
        Debug.Log(transform.eulerAngles);
    }
}
