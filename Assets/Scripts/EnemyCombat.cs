using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Configurações de Combate")]
    public int contactDamage = 1;
    public float stompBounceForce = 9f; // Impulso que o player ganha ao pisar no inimigo
    public int pointsOnKill = 5;        // Pontos extras ao derrotar (opcional)

    private bool isDead = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        // Verifica se quem encostou é o Player
        PlayerHealth playerHealth = collision.gameObject.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null) return;

        Rigidbody2D playerRb = collision.gameObject.GetComponentInParent<Rigidbody2D>();

        // Verifica o ponto de contato para saber se o player veio por cima
        bool stompedFromAbove = false;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            // contact.normal.y < -0.5f significa que a colisão bateu no topo do inimigo de cima para baixo
            if (contact.normal.y < -0.5f)
            {
                stompedFromAbove = true;
                break;
            }
        }

        // Garante que o player esteja caindo (ou no auge do pulo) para contar como pisão
        if (stompedFromAbove && playerRb != null && playerRb.linearVelocity.y <= 0.5f)
        {
            DefeatEnemy(playerRb);
        }
        else
        {
            // Bateu de lado ou por baixo: player perde 1 vida e toma bounce para trás
            playerHealth.TakeDamage(contactDamage, transform.position);
        }
    }

    private void DefeatEnemy(Rigidbody2D playerRb)
    {
        isDead = true;

        // Dá um impulso para cima no player após pisar no cogumelo
        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, stompBounceForce);

        // Soma pontos no seu ScoreManager, se existir na cena
        if (ScoreManager.Instance != null && pointsOnKill > 0)
        {
            ScoreManager.Instance.AddPoints(pointsOnKill);
        }

        // Desativa colisores e patrulha imediatamente antes de destruir
        if (TryGetComponent(out EnemyPatrol patrol)) patrol.enabled = false;
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        Destroy(gameObject);
    }
}