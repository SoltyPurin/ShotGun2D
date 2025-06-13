using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHP : MonoBehaviour
{
    [Header("ƒ{ƒX‚Ì‘Ì—Í")]
    [SerializeField] private float _bossHP = 10000;
    [SerializeField] GameObject _playersBullet;

    private void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == _playersBullet)
        {
            _bossHP -= 100;
            print(_bossHP);
        }
    }
}
