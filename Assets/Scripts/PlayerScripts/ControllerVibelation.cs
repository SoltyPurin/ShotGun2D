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
        StartCoroutine(ViblationStop());
    }
    private IEnumerator ViblationStop()
    {
        yield return new WaitForSeconds(0.3f);
        _gamepad.SetMotorSpeeds(0, 0);
    }

    public IEnumerator UltVibeProtocol()
    {
        yield return null; // 1フレームだけ待ってから
        _gamepad.SetMotorSpeeds(1f,1f);
        yield return new WaitForSeconds(0.1f);
        _gamepad.SetMotorSpeeds(1, 0f);
        yield return new WaitForSeconds(0.5f);
        _gamepad.SetMotorSpeeds(0f, 1);
        yield return new WaitForSeconds(0.5f);
        _gamepad.SetMotorSpeeds(0.3f, 0.3f);
        yield return new WaitForSeconds(0.9f);
        _gamepad.SetMotorSpeeds(0, 0);
    }
    /// <summary>
    /// コントローラーのレバブルの左右を決める
    /// </summary>
    /// <param name="collisionEnemyPos">ぶつかってきた敵のオブジェクト</param>
    public void ViblartionSettingLeftAndRight(Vector2 collisionEnemyPos)
    {
        float enemyPosX = collisionEnemyPos.x;
        float playerPosX = transform.position.x;
        bool isEnemyPosRight = enemyPosX > playerPosX;

        if (isEnemyPosRight)
        {
            StartCoroutine(VibeProtocol(0, 1));
        }
        else
        {
            StartCoroutine(VibeProtocol(1, 0));
        }
    }

    private IEnumerator VibeProtocol(float left, float right)
    {
        _gamepad.SetMotorSpeeds(left, right);
        yield return new WaitForSeconds(0.5f);
        _gamepad.SetMotorSpeeds(0, 0);
    }
}
