using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialEndingManager : MonoBehaviour
{

    [SerializeField, Tooltip("シーン遷移の音を流す用")]
    private AudioSource _audioSource = default;

    [SerializeField, Tooltip("シーン遷移の音")]
    private AudioClip _audioClip = default;


    public void TimeScaleChange(float time)
    {
        Time.timeScale = time;
    }

    public void SceneTransitionSound()
    {
        _audioSource.PlayOneShot(_audioClip);
    }

    public void ChangeScene()
    {
        SceneManager.LoadScene("Honpen");
    }
}
