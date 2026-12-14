using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Movimento")]
    public float moveSpeed = 2f;
    public int startDirection = -1; // -1 = esquerda, 1 = direita
    public float turnCooldown = 0.15f;

    [Header("Sensores de Borda e Parede")]
    public Transform groundCheck;
    public Transform wallCheck;
    public float groundCheckDistance = 0.5f;
    public float wallCheckDistance = 0.15f;
    public LayerMask groundLayer;

    [Header("Visual (opcional)")]
    public Transform visualChild;

    private Rigidbody2D rb;
    private int direction;
    private float turnTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        direction = startDirection >= 0 ? 1 : -1;
        ApplyFacing();
    }

    void FixedUpdate()
    {
        if (turnTimer > 0f)
            turnTimer -= Time.fixedDeltaTime;

        bool hasGroundAhead = CheckGroundAhead();
        bool hitWallAhead = CheckWallAhead();

        if (turnTimer <= 0f && (!hasGroundAhead || hitWallAhead))
        {
            Flip();
            turnTimer = turnCooldown;
        }

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    private bool CheckGroundAhead()
    {
        Vector2 origin = groundCheck != null
            ? (Vector2)groundCheck.position
            : (Vector2)transform.position + new Vector2(direction * 0.55f, 0.1f);

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, groundCheckDistance, groundLayer);
        return hit.collider != null;
    }

    private bool CheckWallAhead()
    {
        Vector2 origin = wallCheck != null
            ? (Vector2)wallCheck.position
            : (Vector2)transform.position + new Vector2(direction * 0.45f, 0.3f);

        RaycastHit2D hit = Physics2D.Raycast(origin, new Vector2(direction, 0f), wallCheckDistance, groundLayer);
        return hit.collider != null;
    }

    private void Flip()
    {
        direction *= -1;
        ApplyFacing();
    }

    private void ApplyFacing()
    {
        // 1. Espelha a posição X dos sensores diretamente no objeto pai
        if (groundCheck != null)
        {
            Vector3 gPos = groundCheck.localPosition;
            gPos.x = Mathf.Abs(gPos.x) * direction;
            groundCheck.localPosition = gPos;
        }

        if (wallCheck != null)
        {
            Vector3 wPos = wallCheck.localPosition;
            wPos.x = Mathf.Abs(wPos.x) * direction;
            wallCheck.localPosition = wPos;
        }

        // 2. Vira o visual do inimigo (usa rotação Y para modelos 3D ou escala X se preferir)
        if (visualChild != null)
        {
            // Se o modelo 3D originalmente olha para a direita (+X), use: direction == 1 ? 0f : 180f
            // Se ele originalmente olha para a esquerda (-X), inverta para: direction == -1 ? 0f : 180f
            float yRotation = direction == 1 ? 90f : -90f;
            visualChild.localRotation = Quaternion.Euler(0f, yRotation, 0f);
        }
    }

    void OnDrawGizmosSelected()
    {
        int dir = Application.isPlaying ? direction : (startDirection >= 0 ? 1 : -1);

        Vector2 gOrigin = groundCheck != null
            ? (Vector2)groundCheck.position
            : (Vector2)transform.position + new Vector2(dir * 0.55f, 0.1f);

        Vector2 wOrigin = wallCheck != null
            ? (Vector2)wallCheck.position
            : (Vector2)transform.position + new Vector2(dir * 0.45f, 0.3f);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(gOrigin, gOrigin + Vector2.down * groundCheckDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(wOrigin, wOrigin + new Vector2(dir, 0f) * wallCheckDistance);
    }
}