using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class KonamiKommando : MonoBehaviour
{
    private bool _isTyping;
    [SerializeField, Header("“ü—Í—P—\ŽžŠÔ")]
    private float _graceTime = 3;
    private float _inputGraceTimer;
    private String pass;
    private String command;

    private float _prevVer;

    private GetAxisDown _axisDown = default;

    [SerializeField,Header("‚Æ‚è‚ ‚¦‚¸ƒŠƒZƒbƒg")]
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
            Debug.Log("“ü—Í¬Œ÷");
            _reset.Reset();
        }
        else
        {
            Debug.Log("“ü—ÍŽ¸”s");
        }
        Debug.Log(command);
    }

}
