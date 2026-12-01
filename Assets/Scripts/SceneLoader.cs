using UnityEngine;
using UnityEngine.SceneManagement;

// Hook each button's OnClick to one of these methods
public class SceneLoader : MonoBehaviour
{
    public void LoadMenu()
    {
        SceneManager.LoadScene("GameMenu");
    }

    public void LoadGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void QuitApp()
    {
        Debug.Log("Game quit");
        Application.Quit();
    }
}
