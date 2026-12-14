using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Configuração de Vida")]
    public int maxHealth = 3;
    public int currentHealth = 3;
    public float fallDeathY = -10f; // Altura limite caso caia fora das plataformas

    [Header("Dano e Knockback")]
    public float invincibilityDuration = 1.0f;
    public float knockbackForceX = 6f;
    public float knockbackForceY = 6f;

    [Header("HUD de Corações")]
    public Image[] heartImages;
    public Sprite fullHeartSprite;
    public Sprite emptyHeartSprite;

    private Rigidbody2D rb;
    private float invincibilityTimer;
    private bool isDead = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthHUD();
    }

    void Update()
    {
        if (isDead) return;

        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
        }

        // Verifica se o jogador caiu no abismo
        if (transform.position.y < fallDeathY)
        {
            currentHealth = 0;
            UpdateHealthHUD();
            Die();
            return;
        }

        // Atalho de teste (tecla H)
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            TakeDamage(1);
        }
    }

    public bool Heal(int amount)
    {
        if (isDead || currentHealth >= maxHealth) return false;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHealthHUD();
        Debug.Log($"Poção usada! Vida atual: {currentHealth}/{maxHealth}");
        return true;
    }

    public void TakeDamage(int damage, Vector2? attackerPosition = null)
    {
        if (isDead || invincibilityTimer > 0f || currentHealth <= 0) return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);
        invincibilityTimer = invincibilityDuration;
        UpdateHealthHUD();

        if (rb != null && attackerPosition.HasValue)
        {
            float pushDirection = transform.position.x >= attackerPosition.Value.x ? 1f : -1f;
            rb.linearVelocity = new Vector2(pushDirection * knockbackForceX, knockbackForceY);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateHealthHUD()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null) continue;

            heartImages[i].sprite = i < currentHealth ? fullHeartSprite : emptyHeartSprite;
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // Zera a velocidade do player e desativa seu script de movimento
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (TryGetComponent(out PlayerPlatformer2D movement)) movement.enabled = false;

        if (GameOverManager.Instance != null)
        {
            GameOverManager.Instance.TriggerGameOver();
        }
        else
        {
            Debug.LogWarning("GameOverManager não encontrado na cena!");
        }
    }
}