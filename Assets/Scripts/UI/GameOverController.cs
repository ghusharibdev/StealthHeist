using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public void RestartGame()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestartCurrentLevel();
        else
            SceneManager.LoadScene("Main");
    }

    public void GoToMenu()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.LoadMainMenu();
        else
            SceneManager.LoadScene("MainMenu");
    }
}
