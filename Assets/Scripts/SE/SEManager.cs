using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SEManager : MonoBehaviour
{
    [SerializeField, Header("オーディオソース")]
    private AudioSource _audioSource = default;
    [SerializeField, Header("爆発音")]
    private AudioClip _bombSE = default;
    [SerializeField, Header("ガード音")]
    private AudioClip _guardSE = default;
    [SerializeField,Header("敵の射撃音")]
    private AudioClip _enemyShotSE = default;

    public void PlayBombSound()
    {
        _audioSource.PlayOneShot(_bombSE);
    }

    public void PlayGuardSound()
    {
        _audioSource.PlayOneShot(_guardSE);
    }

    public void PlayEnemyShotSound()
    {
        _audioSource.PlayOneShot(_enemyShotSE);
    }
}
