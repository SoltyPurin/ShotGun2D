using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialEndingManager : MonoBehaviour
{
    [Header("オーディオソース")]
    [SerializeField, Tooltip("シーン遷移の音を流す用")]
    private AudioSource _audioSource = default;
    [SerializeField, Tooltip("リバーブ&ディレイをかけたSource")]
    private AudioSource _audioSourceAmbience = default;

    [Header("オーディオクリップ")]
    [SerializeField, Tooltip("シーン遷移の音")]
    private AudioClip _audioClip = default;
    [SerializeField, Tooltip("着地の音")]
    private AudioClip _landingAudio = default;


    public void TimeScaleChange(float time)
    {
        Time.timeScale = time;
    }

    public void SceneTransitionSound()
    {
        _audioSource.PlayOneShot(_audioClip);
    }

    public void LandingAudio()
    {
        _audioSourceAmbience.PlayOneShot(_landingAudio);
    }

    public void ChangeScene()
    {
        SceneManager.LoadScene("Honpen");
    }
}
