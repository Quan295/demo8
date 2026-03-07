using UnityEngine;

public class Mainmenu : MonoBehaviour
{
public void StartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Battle");
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
