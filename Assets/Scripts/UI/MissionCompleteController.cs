using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionCompleteController : MonoBehaviour
{
    [SerializeField] private GameObject nextLevelButton;

    private void Start()
    {
        if (nextLevelButton != null && GameManager.Instance != null)
            nextLevelButton.SetActive(GameManager.Instance.CurrentLevel == "Main");
    }

    public void NextLevel()
    {
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.CurrentLevel == "Main")
                GameManager.Instance.LoadLevel("Level2");
        }
        else
        {
            SceneManager.LoadScene("Level2");
        }
    }

    public void Replay()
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
