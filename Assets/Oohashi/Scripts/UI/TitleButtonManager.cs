using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleButtonManager : MonoBehaviour
{
    [SerializeField, Header("タイトル画面から移動するスクリプト")]
    private MoveScene _moveScene = default;

    [SerializeField, Header("最初のボタン達を管理するオブジェクト")]
    private GameObject _firstButtons = default;

    [SerializeField, Header("オプションのボタン達を管理してるオブジェクト")]
    private GameObject _optionButtons = default;

    [SerializeField, Header("オプション画面で最初に選択されるボタン")]
    private GameObject _optionFirstSelectButton = default;
    public void GameStart()
    {
        _moveScene.LoadHonpen();
    }

    public void OpenOption()
    {
        _firstButtons.SetActive(false);
        _optionButtons.SetActive(true);
    }

    public void ExitButton()
    {
        Application.Quit();
    }
}
