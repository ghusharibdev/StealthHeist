using UnityEngine;
using UnityEngine.SceneManagement;
public class GameOverController : MonoBehaviour
{
    public void RestartGame() { SceneManager.LoadScene("Main"); }
    public void GoToMenu() { SceneManager.LoadScene("MainMenu"); }
}