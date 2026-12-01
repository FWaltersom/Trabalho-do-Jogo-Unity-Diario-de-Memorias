using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Stall : MonoBehaviour
{
    [SerializeField] StallData data;
    [SerializeField] GameObject interactPrompt;
    [SerializeField] bool savePurchase = false;

    public StallData Data => data;
    public bool Purchased { get; private set; }
    public event Action<Stall> OnPurchased;

    bool playerInside;
    string SaveKey => "Comida Comprada" + (data != null ? data.name : name);

    void Reset() => GetComponent<Collider2D>().isTrigger = true;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        Purchased = savePurchase && PlayerPrefs.GetInt(SaveKey, 0) == 1;
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerInside && data != null && InteractInput.InteractPressed()
            && StallPurchasePanel.Instance != null)
        {
            StallPurchasePanel.Instance.Show(this);
        }
    }

    public void MarkPurchased()
    {
        if (Purchased) return;
        Purchased = true;
        if (savePurchase)
        {
            PlayerPrefs.SetInt(SaveKey, 1);
            PlayerPrefs.Save();
        }
        OnPurchased?.Invoke(this);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = true;
        if (interactPrompt != null) interactPrompt.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = false;
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }
}