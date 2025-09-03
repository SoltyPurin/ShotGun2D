using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossWaveCreate : MonoBehaviour
{
    [SerializeField]
    private GameObject _wave = default;
    private GameObject _respawnPointObj = default;
    private GameObject _bgmCon = default;
    private BGMControl_Ver2 _ver2 = default;
    private PlayerRespawn _playerRespawn = default;
    internal bool _waveSW = false;
    private bool _hasWaveSW = false;

    private void Start()
    {
        _respawnPointObj = GameObject.FindGameObjectWithTag("RespawnPoint");
        _playerRespawn = _respawnPointObj.GetComponent<PlayerRespawn>();
        _bgmCon = GameObject.FindGameObjectWithTag("BGMCon");
        _ver2 = _bgmCon.GetComponent<BGMControl_Ver2>();
    }
    private void Update()
    {
        if (!_hasWaveSW && _waveSW)
        {
            _wave.SetActive(true);
            _playerRespawn.CountUp();
            _ver2.BGM_Start(1);
            _hasWaveSW = true;
        }
        else
        {
            return;
        }
    }
}
