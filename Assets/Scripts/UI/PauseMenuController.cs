using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    public GameObject pauseMenuCanvas;

    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private TMP_Text muteLabel;

    private bool restoreMovement;
    private bool restoreInteraction;

    public void Pause()
    {
        if (pauseMenuCanvas == null || pauseMenuCanvas.activeSelf ||
            (GameManager.Instance != null && GameManager.Instance.isMissionOver))
            return;

        restoreMovement = playerController != null && playerController.enabled;
        restoreInteraction = playerInteraction != null && playerInteraction.enabled;
        if (restoreMovement)
            playerController.enabled = false;
        if (restoreInteraction)
            playerInteraction.enabled = false;

        FindAnyObjectByType<MobileControls>(FindObjectsInactive.Include)?.Release();
        FindAnyObjectByType<MobileLookZone>(FindObjectsInactive.Include)?.Release();
        FindAnyObjectByType<MobileSprintButton>(FindObjectsInactive.Include)?.Release();
        MobileInput.ReleaseHeldControls();
        Time.timeScale = 0f;
        if (GameManager.Instance != null)
            GameManager.Instance.isGamePaused = true;

        UpdateMuteLabel();
        pauseMenuCanvas.SetActive(true);
    }

    public void Resume()
    {
        if (pauseMenuCanvas == null || !pauseMenuCanvas.activeSelf)
            return;

        pauseMenuCanvas.SetActive(false);
        if (restoreMovement && playerController != null)
            playerController.enabled = true;
        if (restoreInteraction && playerInteraction != null)
            playerInteraction.enabled = true;

        Time.timeScale = 1f;
        if (GameManager.Instance != null)
            GameManager.Instance.isGamePaused = false;
    }

    public void Restart()
    {
        Resume();
        if (GameManager.Instance != null)
            GameManager.Instance.RestartCurrentLevel();
        else
            SceneManager.LoadScene(gameObject.scene.name);
    }

    public void QuitToMenu()
    {
        Resume();
        if (GameManager.Instance != null)
            GameManager.Instance.LoadMainMenu();
        else
            SceneManager.LoadScene("MainMenu");
    }

    public void ToggleMute()
    {
        AudioListener.volume = AudioListener.volume > 0f ? 0f : 1f;
        UpdateMuteLabel();
    }

    private void UpdateMuteLabel()
    {
        if (muteLabel != null)
            muteLabel.text = AudioListener.volume > 0f ? "Mute" : "Unmute";
    }
}
