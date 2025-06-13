using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveScene : MonoBehaviour
{
    [SerializeField] private string Title = "Title";
    [SerializeField] private string Honpen = "Honpen";
    public void LoadTitle()
    {
        SceneManager.LoadScene(Title);
    }
    public void LoadHonpen()
    {
        SceneManager.LoadScene(Honpen);
    }


}
