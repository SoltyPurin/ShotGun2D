using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class KonamiKommando : MonoBehaviour
{
    private bool _isTyping;
    [SerializeField, Header("入力猶予時間")]
    private float _graceTime = 3;
    [SerializeField, Header("シーン遷移のスクリプト")]
    private MoveScene _moveScene = default;
    private float _inputGraceTimer;
    private String pass;
    private String command;

    private float _prevVer;

    private GetAxisDown _axisDown = default;

    [SerializeField,Header("とりあえずリセット")]
    private GameReseter _reset = default;


    void Start()
    {
        _axisDown = GetComponent<GetAxisDown>();
        pass = "UUDDLRLRXY";
    }

    void Update()
    {
        _inputGraceTimer -= Time.deltaTime;
        if (_inputGraceTimer < 0)
        {
            _isTyping = false;
            command = "";
        }

        if (_axisDown.UpDown)
        {
            _inputGraceTimer = _graceTime;
            _isTyping = true;
            command = "U";
        }

        if (_isTyping)
        {
            if (_axisDown.UpDown)
            {
                command = command + "U";
            }

            if (_axisDown.DownDown)
            {
                command = command + "D";
            }

            if (_axisDown.RightDown)
            {
                command = command + "R";
            }

            if (_axisDown.LeftDown)
            {
                command = command + "L";
            }

            if (Input.GetButtonDown("X"))
            {
                command = command + "X";
            }

            if (Input.GetButtonDown("Y"))
            {
                command = command + "Y";
            }
        }

        if (command == "UUDDLRLRXY")
        {
            Debug.Log("入力成功");
            _moveScene.KonamiCommand();
        }
        else
        {
            Debug.Log("入力失敗");
        }
        Debug.Log(command);
    }

}
