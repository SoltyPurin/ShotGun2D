using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputPause : MonoBehaviour
{
    private readonly string PAUSE_BUTTON = "Pause";
    private bool _isPauseing = false;
    private void Update()
    {
        if (Input.GetButtonDown(PAUSE_BUTTON))
        {
            switch(_isPauseing)
            {
                case true:
                    Debug.Log("éûä‘çƒäJ");
                    _isPauseing = false;
                    Time.timeScale = 1;
                    break;

                case false:
                    Debug.Log("éûä‘í‚é~");
                    _isPauseing = true;
                    Time.timeScale = 0;
                    break;
            }
        }
    }
}
