using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossWaveCreate : MonoBehaviour
{
    [SerializeField]
    private GameObject _wave;
    internal bool _waveSW = false;
    private bool _hasWaveSW = false;
    private void Update()
    {
        if (!_hasWaveSW && _waveSW)
        {
            _wave.SetActive(true);
            _hasWaveSW = true;
        }
        else
        {
            return;
        }
    }
}
