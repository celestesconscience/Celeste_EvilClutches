using UnityEngine;
using UnityEngine.SceneManagement;

public class Platformer_GameManager : MonoBehaviour
{
    // ================== GAMEOBJECT REFERENCES ==================
    public GameObject pauseOverlay;
    public GameObject controlsOverlay;
    public GameObject gameOverOverlay;
    public GameObject levelCompleteOverlay;

    // ================== AUDIO ==================
    public AudioSource bgMusic;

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
        // Prevent opening the Pause menu after the game ends
        if(gameOverOverlay.activeSelf || levelCompleteOverlay.activeSelf)
        {
            return;
        }

        // If Controls is open, return to Pause without resuming
        if(controlsOverlay.activeSelf)
        {
            CloseControlsMethod();
            return;
        }

        if(pauseOverlay.activeSelf)
        {
            ResumeMethod();
        }
        else
        {
            pauseOverlay.SetActive(true);
            Time.timeScale = 0f;

            // Pause background music
            if(bgMusic != null)
            {
                bgMusic.Pause();
            }
        }
    }

    // ================== RESUME GAME ==================
    public void ResumeMethod()
    {
        if(gameOverOverlay.activeSelf || levelCompleteOverlay.activeSelf)
        {
            return;
        }

        pauseOverlay.SetActive(false);
        controlsOverlay.SetActive(false);
        Time.timeScale = 1f;

        // Resume music from where it was paused
        if(bgMusic != null)
        {
            bgMusic.UnPause();
        }
    }

    // ================== OPEN CONTROLS ==================
    public void OpenControlsMethod()
    {
        if(gameOverOverlay.activeSelf || levelCompleteOverlay.activeSelf)
        {
            return;
        }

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
        if(gameOverOverlay.activeSelf || levelCompleteOverlay.activeSelf)
        {
            return;
        }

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