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
        GameObject player = GameObject.FindWithTag(PLAYER_TAG);
        _input = player.GetComponent<InputPause>();
    }
    public void Resume()
    {
        _input.Resume();
    }

    public void ReturnTitle()
    {
        SceneManager.LoadScene("Title");
    }
}
