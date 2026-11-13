using UnityEngine;
using UnityEngine.SceneManagement;
public class MissionCompleteController : MonoBehaviour
{
    public void NextLevel() { SceneManager.LoadScene("Level2"); }
    public void Replay() { SceneManager.LoadScene("Main"); }
    public void GoToMenu() { SceneManager.LoadScene("MainMenu"); }
}