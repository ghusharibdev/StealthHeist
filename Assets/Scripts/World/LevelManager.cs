using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadMain() { LoadScene("Main"); }
    public void LoadLevel2() { LoadScene("Level2"); }

    public void OnPlayerCaught()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnPlayerCaught();
    }
}
