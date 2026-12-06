using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// GameManager Class and Functions
public class EC_GameManager : MonoBehaviour
{
    // ================== GAMEOBJECT REFERENCES ==================
    public GameObject pauseOverlay;
    public GameObject controlsOverlay;
    public GameObject gameOverOverlay;

    // ================== WIN AND LOSE UI ==================
    public TextMeshProUGUI youWin;
    public TextMeshProUGUI youLose;
    public TextMeshProUGUI finalScoreText; // Optional final score display

    // ================== AUDIO ==================
    public AudioSource bgMusic;
    public AudioSource winSound;
    public AudioSource loseSound;

    // Prevent both win and lose from happening in the same game
    public bool gameEnded = false;

    // ================== INITIALIZATION ==================
    void Start()
    {
        pauseOverlay.SetActive(false);
        controlsOverlay.SetActive(false);
        gameOverOverlay.SetActive(false);
        youWin.gameObject.SetActive(false);
        youLose.gameObject.SetActive(false);
        gameEnded = false;

        Time.timeScale = 1f;
    }

    // ================== UPDATE ==================
    void Update()
    {
        // Prevent pausing after the game ends
        if(gameEnded)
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
        if(gameOverOverlay.activeSelf)
        {
            return;
        }

        pauseOverlay.SetActive(!pauseOverlay.activeSelf);

        if(pauseOverlay.activeSelf)
        {
            Time.timeScale = 0f;

            // Pause background music
            bgMusic.Pause();
        }
        else
        {
            Time.timeScale = 1f;

            // Resume background music
            bgMusic.UnPause();
        }
    }

    // ================== RESUME GAME ==================
    public void ResumeMethod()
    {
        pauseOverlay.SetActive(false);
        controlsOverlay.SetActive(false);

        Time.timeScale = 1f;

        // Resume background music
        bgMusic.UnPause();
    }

    // ================== OPEN CONTROLS ==================
    public void OpenControlsMethod()
    {
        if(gameEnded) return;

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
        if(gameEnded) return;

        controlsOverlay.SetActive(false);
        pauseOverlay.SetActive(true);

        Time.timeScale = 0f;
    }

    // ================== WIN AND LOSE ==================
    public void EndGame(bool playerWon, int finalScore)
    {
        if(gameEnded) return;
        gameEnded = true;

        // Close other menus and freeze gameplay
        pauseOverlay.SetActive(false);
        controlsOverlay.SetActive(false);
        Time.timeScale = 0f;

        // Display the correct result
        youWin.gameObject.SetActive(playerWon);
        youLose.gameObject.SetActive(!playerWon);
        if(finalScoreText != null)
        {
            finalScoreText.text = "Final Score: " + finalScore;
        }
        gameOverOverlay.SetActive(true);

        // Stop the music and play the correct sound
        if(bgMusic != null) bgMusic.Stop();
        if(playerWon)
        {
            if(winSound != null) winSound.Play();
        }
        else
        {
            if(loseSound != null) loseSound.Play();
        }
    }

    // ================== RESTART GAME ==================
    public void RestartGameMethod()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ================== MAIN MENU ==================
    public void MainMenuMethod()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}