using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu_GameManager : MonoBehaviour
{
    // ================== INITIALIZATION ==================
    void Start()
    {
        Time.timeScale = 1f;
    }

    // ================== EVIL CLUTCHES ==================
    public void EvilClutchesMethod()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("EvilClutches");
    }

    // ================== GALAGA ==================
    public void GalagaMethod()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Galaga");
    }

    // ================== PLATFORMER ==================
    public void PlatformerMethod()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Platformer");
    }
}