using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenuController : MonoBehaviour
{
    public void StartGame() { SceneManager.LoadScene("Main"); }
    public void QuitGame() { Application.Quit(); Debug.Log("Game Closed"); }
}