
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;
    public GameOverManager gameOverManager;

    [Header("UI")]
    public Slider healthBar;

    void Start()
    {
        currentHealth = maxHealth;

        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }

    void Update()
    {
        // Temporary controls for testing
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            TakeDamage(10);
        }

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            Heal(10);
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
            return;

        currentHealth -= damage;

        currentHealth = Mathf.Clamp(
            currentHealth, 0, maxHealth
        );

        UpdateHealthBar();

        if (currentHealth == 0)
        {
            gameOverManager.GameOver();
        }
    }


    public void Heal(int amount)
    {

        if (currentHealth <= 0)
            return;

        currentHealth += amount;

        currentHealth = Mathf.Clamp(
            currentHealth, 0, maxHealth
        );

        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        healthBar.value = currentHealth;
    }
}
