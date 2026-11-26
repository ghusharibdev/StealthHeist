using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;

public class MissionCompleteController : MonoBehaviour
{
    [SerializeField] private GameObject nextLevelButton;

    [SerializeField] private PlayableDirector reveal;
    [SerializeField] private GameObject resultsCanvas;

    private void Start()
    {
        if (nextLevelButton != null && GameManager.Instance != null)
            nextLevelButton.SetActive(GameManager.Instance.CurrentLevel == "Main");

        if (reveal != null && reveal.playableAsset != null && resultsCanvas != null)
        {
            reveal.stopped += OnRevealFinished;
            resultsCanvas.SetActive(false);
            reveal.Play();
        }
    }

    private void OnDestroy()
    {
        if (reveal != null)
            reveal.stopped -= OnRevealFinished;
    }

    private void OnRevealFinished(PlayableDirector director) => resultsCanvas.SetActive(true);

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
