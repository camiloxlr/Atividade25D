using System;
using UnityEngine;

public class CollectibleCoin : MonoBehaviour
{
    [Header("Inventário e Pontuação")]
    public string itemId = "gold_coin";
    public Texture coinTexture; // Arraste a Render Texture (ex.: CoinIconRT) aqui
    public int pointValue = 1;

    [Header("Animação simples (opcional)")]
    public float spinSpeed = 90f;

    public event Action<CollectibleCoin> OnCollected;

    private bool collected = false;

    void Update()
    {
        if (spinSpeed != 0f)
        {
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerPlatformer2D>() != null)
        {
            collected = true;

            if (SimpleInventoryUI.Instance != null)
            {
                SimpleInventoryUI.Instance.AddItem(itemId, coinTexture, 1);
            }

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddPoints(pointValue);
            }

            OnCollected?.Invoke(this);
            Destroy(gameObject);
        }
    }
}