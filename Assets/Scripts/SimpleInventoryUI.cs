using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SimpleInventoryUI : MonoBehaviour
{
    public static SimpleInventoryUI Instance { get; private set; }

    [System.Serializable]
    public class SlotUI
    {
        public RawImage iconRawImage;
        public TextMeshProUGUI countText;
    }

    [Header("3 Slots Fixos na Tela")]
    public SlotUI[] slots = new SlotUI[3];

    private class InventoryEntry
    {
        public string itemId;
        public Texture iconTexture;
        public int quantity;
    }

    private readonly List<InventoryEntry> entries = new List<InventoryEntry>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        RefreshUI();
    }

    public bool AddItem(string itemId, Texture iconTexture, int amount = 1)
    {
        if (string.IsNullOrEmpty(itemId) || amount <= 0) return false;

        // Empilha no mesmo slot se o item já existir
        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].itemId == itemId)
            {
                entries[i].quantity += amount;
                if (iconTexture != null && entries[i].iconTexture == null)
                    entries[i].iconTexture = iconTexture;

                RefreshUI();
                return true;
            }
        }

        // Cria em um novo slot se ainda houver espaço nos 3 slots
        if (entries.Count < slots.Length)
        {
            entries.Add(new InventoryEntry
            {
                itemId = itemId,
                iconTexture = iconTexture,
                quantity = amount
            });
            RefreshUI();
            return true;
        }

        Debug.Log("Inventário cheio (limite de 3 slots).");
        return false;
    }

    public void RefreshUI()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            SlotUI slot = slots[i];
            if (slot == null) continue;

            if (i < entries.Count)
            {
                var entry = entries[i];

                if (slot.iconRawImage != null)
                {
                    slot.iconRawImage.enabled = entry.iconTexture != null;
                    slot.iconRawImage.texture = entry.iconTexture;
                }

                if (slot.countText != null)
                {
                    slot.countText.enabled = true;
                    slot.countText.text = $"x{entry.quantity}";
                }
            }
            else
            {
                if (slot.iconRawImage != null)
                {
                    slot.iconRawImage.texture = null;
                    slot.iconRawImage.enabled = false;
                }

                if (slot.countText != null)
                {
                    slot.countText.text = string.Empty;
                    slot.countText.enabled = false;
                }
            }
        }
    }
}