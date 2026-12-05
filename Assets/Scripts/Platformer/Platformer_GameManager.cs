using UnityEngine;
using UnityEngine.SceneManagement;

public class Platformer_GameManager : MonoBehaviour
{
    // ================== GAMEOBJECT REFERENCES ==================
    public GameObject pauseOverlay;
    public GameObject controlsOverlay;
    public GameObject gameOverOverlay;
    public GameObject levelCompleteOverlay;

    // ================== INITIALIZATION ==================
    void Start()
    {
        pauseOverlay.SetActive(false);
        controlsOverlay.SetActive(false);

        Time.timeScale = 1f;
    }

    // ================== UPDATE ==================
    void Update()
    {
        // Prevent pausing when the game has ended
        if(gameOverOverlay.activeSelf || levelCompleteOverlay.activeSelf)
        {
            return;
        }

        // Check if the player presses Escape
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(controlsOverlay.activeSelf)
            {
                CloseControlsMethod();
            }
            else if(pauseOverlay.activeSelf)
            {
                ResumeMethod();
            }
            else
            {
                PauseMenuMethod();
            }
        }
    }

    // ================== PAUSE MENU ==================
    public void PauseMenuMethod()
    {
        // Prevent opening the pause menu after the game ends
        if(gameOverOverlay.activeSelf || levelCompleteOverlay.activeSelf)
        {
            return;
        }

        pauseOverlay.SetActive(!pauseOverlay.activeSelf);

        if(pauseOverlay.activeSelf)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    // ================== RESUME GAME ==================
    public void ResumeMethod()
    {
        pauseOverlay.SetActive(false);
        controlsOverlay.SetActive(false);

        Time.timeScale = 1f;
    }

    // ================== OPEN CONTROLS ==================
    public void OpenControlsMethod()
    {
        if(pauseOverlay.activeSelf)
        {
            pauseOverlay.SetActive(false);
            controlsOverlay.SetActive(true);

            Time.timeScale = 0f;
        }
    }

    // ================== CLOSE CONTROLS ==================
    public void CloseControlsMethod()
    {
        controlsOverlay.SetActive(false);
        pauseOverlay.SetActive(true);

        Time.timeScale = 0f;
    }

    // ================== RESTART GAME ==================
    public void RestartGameMethod()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Platformer");
    }

    // ================== RETURN TO MAIN MENU ==================
    public void MainMenuMethod()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
} // End of Platformer_GameManager class