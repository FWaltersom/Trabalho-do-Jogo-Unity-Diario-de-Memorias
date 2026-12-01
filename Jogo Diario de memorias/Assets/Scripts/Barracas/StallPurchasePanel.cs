using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Painel de compra: mostra a barraca, o produto, a história e o preço.
/// Usa o dinheiro da Carteira. Coloque este script no CanvasHUD (sempre ativo)
/// e arraste o PainelCompra (filho) para o campo "Root".
/// </summary>
public class StallPurchasePanel : MonoBehaviour
{
    public static StallPurchasePanel Instance { get; private set; }

    [Header("Painel (filho do Canvas, começa desativado)")]
    [SerializeField] GameObject root;

    [Header("Conteúdo")]
    [SerializeField] Image stallImage;
    [SerializeField] TMP_Text stallNameText;
    [SerializeField] TMP_Text productText;
    [SerializeField] TMP_Text storyText;
    [SerializeField] TMP_Text priceText;
    [SerializeField] TMP_Text statusText;

    [Header("Botões")]
    [SerializeField] Button buyButton;
    [SerializeField] TMP_Text buyButtonLabel;
    [SerializeField] Button closeButton;

    [Header("Outros")]
    [SerializeField] bool pauseGameWhileOpen = true;

    Stall current;
    float previousTimeScale = 1f;

    void Awake()
    {
        Instance = this;
        if (buyButton != null) buyButton.onClick.AddListener(OnBuy);
        if (closeButton != null) closeButton.onClick.AddListener(Hide);
        if (root != null) root.SetActive(false);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (current != null && pauseGameWhileOpen) Time.timeScale = previousTimeScale;
    }

    void Update()
    {
        if (current != null && InteractInput.CancelPressed()) Hide();
    }

    public void Show(Stall stall)
    {
        if (stall == null || stall.Data == null || current != null) return;
        current = stall;

        var d = stall.Data;
        if (stallImage != null) { stallImage.sprite = d.stallSprite; stallImage.preserveAspect = true; }
        if (stallNameText != null) stallNameText.text = d.stallName;
        if (productText != null) productText.text = "Produto: " + d.productName;
        if (storyText != null) storyText.text = d.story;

        Refresh();
        root.SetActive(true);

        if (pauseGameWhileOpen)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }
    }

    public void Hide()
    {
        if (current == null) return;
        current = null;
        root.SetActive(false);
        if (pauseGameWhileOpen) Time.timeScale = previousTimeScale;
    }

    void OnBuy()
    {
        if (current == null || current.Purchased || Carteira.Instance == null) return;
        if (Carteira.Instance.Gastar(current.Data.price))
        {
            current.MarkPurchased();
            Refresh();
        }
    }

    void Refresh()
    {
        var d = current.Data;
        if (priceText != null) priceText.text = "Preço: R$ " + d.price;

        bool owned = current.Purchased;
        bool canAfford = Carteira.Instance != null && Carteira.Instance.dinheiro >= d.price;

        if (buyButton != null) buyButton.interactable = !owned && canAfford;
        if (buyButtonLabel != null) buyButtonLabel.text = owned ? "Comprada" : "Comprar";
        if (statusText != null)
            statusText.text = owned ? "Barraca comprada!" : (canAfford ? "" : "Dinheiro insuficiente");
    }
}