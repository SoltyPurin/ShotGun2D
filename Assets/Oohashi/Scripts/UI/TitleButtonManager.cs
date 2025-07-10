using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleButtonManager : MonoBehaviour
{
    [SerializeField, Header("タイトル画面から移動するスクリプト")]
    private MoveScene _moveScene = default;
    public void GameStart()
    {
        _moveScene.LoadHonpen();
    }

    public void OpenOption()
    {

    }

    public void ExitButton()
    {
        Application.Quit();
    }
}
