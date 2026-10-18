using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float health = 100f;
    public bool isCaught;

    // Ghusharib wires this to GameManager.OnPlayerCaught at integration.
    public UnityEvent OnPlayerCaught;

    void Awake()
    {
        health = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (isCaught) return;

        health = Mathf.Clamp(health - amount, 0f, maxHealth);
        Debug.Log("Player health: " + health);

        if (health <= 0f)
            OnCaught();
    }

    public void OnCaught()
    {
        if (isCaught) return;

        isCaught = true;
        Debug.Log("Player caught!");
        OnPlayerCaught?.Invoke();
    }
}