using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// GameManager Class and Functions
public class Galaga_GameManager : MonoBehaviour
{
    // GameObject References
    public GameObject pauseOverlay; 
    public GameObject controlsOverlay;
    public GameObject gameOverOverlay;
    public TextMeshProUGUI gameOverScoreText;

    // Audio
    public AudioSource bgMusic;
    public AudioSource gameOverSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseOverlay.SetActive(false);
        controlsOverlay.SetActive(false);
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        // Prevent pausing after Game Over
        if(gameOverOverlay.activeSelf)
        {
            return;
        }

        // Check if the player presses Escape key
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            // If the Controls Overlay is open, go back to the Pause Overlay
            if(controlsOverlay.activeSelf)
            {
                CloseControlsMethod();
            }

            // If the Pause Overlay is open, resume the game
            else if(pauseOverlay.activeSelf)
            {
                ResumeMethod();
            }

            // If neither overlay is open, open the Pause Overlay
            else
            {
                PauseMenuMethod();
            }
        }
    }

    // Toggles the Pause Overlay
    public void PauseMenuMethod()
    {
        // Prevent opening the Pause menu after the game ends
        if(gameOverOverlay.activeSelf)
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

    // Resumes the game
    public void ResumeMethod()
    {
        if(gameOverOverlay.activeSelf)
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

    // Opens the Controls Overlay
    public void OpenControlsMethod()
    {
        if(gameOverOverlay.activeSelf)
        {
            return;
        }

        if(pauseOverlay.activeSelf) // Checks if the pause overlay is currently active
        {
            pauseOverlay.SetActive(false); // Hide the pause overlay before showing controls
            controlsOverlay.SetActive(true); // Shows the control overlay
            Time.timeScale = 0; // Makes sure game is still paused
            print("Controls menu opened. Game frozen"); // For debugging purposes
        }
    }
        
    // Closes the Controls Overlay
    public void CloseControlsMethod()
    {
        if(gameOverOverlay.activeSelf)
        {
            return;
        }

        controlsOverlay.SetActive(false); // Hide the controls overlay before showing the pause overlay
        pauseOverlay.SetActive(true); // Show the pause overlay after closing the controls overlay
        Time.timeScale = 0; // Still keeps game paused
        print("Controls menu closed. Returned to pause menu."); // For debugging purposes
    }

    // Restarts the game
    public void RestartGameMethod()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Galaga");
        print("Game restarted");
    }

    // Shows Game Over Overlay
    public void GameOverMethod()
    {
        if(gameOverOverlay.activeSelf)
        {
            return;
        }

        // Update the Game Over score with the player's final score
        gameOverScoreText.text = "Final Score: " + GameObject.Find("Player").GetComponent<Galaga_PlayerMovement>().scoreVal;
        
        // Close other overlays before showing Game Over
        pauseOverlay.SetActive(false);
        controlsOverlay.SetActive(false);

        // Show the Game Over Overlay
        gameOverOverlay.SetActive(true);

        if(bgMusic != null)
        {
            bgMusic.Stop();
        }
        if(gameOverSound != null)
        {
            gameOverSound.Play();
        }

        // Pause the game
        Time.timeScale = 0;
    }

    // Returns to the main menu
    public void MainMenuMethod()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}