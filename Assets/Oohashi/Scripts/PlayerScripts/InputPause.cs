using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputPause : MonoBehaviour
{
    private readonly string PAUSE_BUTTON = "Pause";
    private bool _isPauseing = false;
    public bool IsPauseing
    {
        get { return _isPauseing; }
    }
    private void Update()
    {
        if (Input.GetButtonDown(PAUSE_BUTTON))
        {
            switch(_isPauseing)
            {
                case true:
                    Resume();
                    break;

                case false:
                    Stop();
                    break;
            }
        }
    }

    public void Resume()
    {
        Debug.Log("éûä‘çƒäJ");
        _isPauseing = false;
        Time.timeScale = 1;
    }

    private void Stop()
    {
        Debug.Log("éûä‘í‚é~");
        _isPauseing = true;
        Time.timeScale = 0;
    }
}
