using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveScene : MonoBehaviour
{
    [SerializeField] private string _title = "Title";
    [SerializeField] private string _nextScene = "Honpen";
    public void LoadTitle()
    {
        SceneManager.LoadScene(_title);
    }
    public void LoadHonpen()
    {
        SceneManager.LoadScene(_nextScene);
    }
    public void LoadTutorial()
    {
        _nextScene = "TutorialScene";
    }

    public void KonamiCommand()
    {
        _nextScene = "HPHonpen";
    }

    public void ReturnKonami()
    {
        _nextScene = "Honpen";
    }

}
