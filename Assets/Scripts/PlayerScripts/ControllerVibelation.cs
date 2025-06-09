using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerVibelation : MonoBehaviour
{
    private float _vibeValue = default;
    private Gamepad _gamepad = default;

    private void Start()
    {
        if(Gamepad.current == null)
        {
            return;
        }
        _gamepad = Gamepad.current;
    }

    public void ViblationPortocol(float chargeTime)
    {
        _vibeValue = chargeTime / 2;
        _gamepad.SetMotorSpeeds(_vibeValue, _vibeValue);
    }
}
