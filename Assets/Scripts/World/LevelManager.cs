using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelManager : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    public void LoadMain() { SceneManager.LoadScene("Main"); }
    public void LoadLevel2() { SceneManager.LoadScene("Level2"); }
}