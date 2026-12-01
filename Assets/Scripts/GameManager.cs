using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    // static so other scripts (and the GameOver scene) can read them
    public static float CurrentSpeed;
    public static int Score;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private float startSpeed = 6f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float speedGainPerSecond = 0.1f;

    private float timeAlive;
    private bool isPaused;

    void Awake()
    {
        Time.timeScale = 1f;
        CurrentSpeed = startSpeed;
        Score = 0;
        pausePanel.SetActive(false);
    }

    void Update()
    {
        // Esc to pause
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        // Score = time alive x 1000 (deltaTime is 0 while paused)
        timeAlive += Time.deltaTime;
        Score = Mathf.FloorToInt(timeAlive * 1000f);
        scoreText.text = Score.ToString();

        // Game gets faster over time
        CurrentSpeed = Mathf.Min(maxSpeed, startSpeed + timeAlive * speedGainPerSecond);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);

        if (isPaused)
            Time.timeScale = 0f;
        else
            Time.timeScale = 1f;
    }
}
