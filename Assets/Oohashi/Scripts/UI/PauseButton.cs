using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseButton : MonoBehaviour
{
    private InputPause _input = default;

    private readonly string PLAYER_TAG = "Player";

    private void Start()
    {
        _input = GetComponent<InputPause>();
    }
    public void Resume()
    {
        _input.Resume();
    }

    public void ReStart()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnTitle()
    {
        SceneManager.LoadScene("Title");
    }
}
