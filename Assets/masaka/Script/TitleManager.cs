using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private string Title;
    [SerializeField] private string Honpen;
    public void SceneChange()
    {
        SceneManager.LoadScene(Title);
        SceneManager.LoadScene(Honpen);
    }


}
