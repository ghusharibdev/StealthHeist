using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseMenuController : MonoBehaviour
{
    public void Resume() { Time.timeScale = 1f; SceneManager.UnloadSceneAsync("PauseMenu"); }
    public void QuitToMenu() { Time.timeScale = 1f; SceneManager.UnloadSceneAsync("PauseMenu"); SceneManager.LoadScene("MainMenu"); }
}