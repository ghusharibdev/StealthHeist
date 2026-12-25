using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    private void Start()
    {
        var voice = Resources.Load<AudioClip>("Audio/mission_failed");
        if (voice == null)
            return;
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.priority = 24;
        source.volume = 0.65f;
        source.clip = voice;
        source.Play();
    }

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
