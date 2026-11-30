using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on an empty object in EVERY scene.
// Hook each button's OnClick to one of the public methods below.
public class SceneLoader : MonoBehaviour
{
    public void LoadMenu() { 
        Load("GameMenu"); 
    }   // Start Menu
    public void LoadGame() { 
        Load("GameScreen"); 
    }   // Play Game and Retry

    public void QuitApp()
    {
        Application.Quit(); // only works in a built game
            #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // so the button also works while testing in the Editor
            #endif
    }

    void Load(string sceneName)
    {
        Time.timeScale = 1f; // un-pause in case we leave from the pause menu
        SceneManager.LoadScene(sceneName);
    }
}