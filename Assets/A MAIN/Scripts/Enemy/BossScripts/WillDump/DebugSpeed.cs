using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSpeed : MonoBehaviour
{
    [SerializeField]
    private float ScaleTime = 0f;
    private void Start()
    {
        Time.timeScale = ScaleTime;
    }

    private void FixedUpdate()
    {
        if(Time.timeScale < ScaleTime)
        {
            Time.timeScale = ScaleTime;
        }
    }

}
