using UnityEngine;

public enum ConsumeKind { None, Food, Drink }

/// <summary>
/// Em qualquer objeto de comer ou beber (precisa de Collider2D com Is Trigger).
/// O jogador (tag "Player") aperta E perto dele: Drink sobe a Sede, Food sobe a Fome.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Consumable : MonoBehaviour
{
    [SerializeField] ConsumeKind kind = ConsumeKind.Drink;
    [SerializeField] float amount = 25f;
    [SerializeField] bool destroyOnUse = true;

    bool playerNear;

    void Reset() => GetComponent<Collider2D>().isTrigger = true;

    void Update()
    {
        if (playerNear && InteractInput.InteractPressed()) Use();
    }

    public void Use()
    {
        if (Necessidades.Instance == null) return;
        Aplicar(kind, amount);
        if (destroyOnUse) Destroy(gameObject);
    }

    /// <summary>Use em qualquer lugar: Consumable.Aplicar(ConsumeKind.Food, 20);</summary>
    public static void Aplicar(ConsumeKind kind, float amount)
    {
        var n = Necessidades.Instance;
        if (n == null) return;
        if (kind == ConsumeKind.Drink) n.Mudar(TipoStatus.Sede, amount);
        else if (kind == ConsumeKind.Food) n.Mudar(TipoStatus.Fome, amount);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNear = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNear = false;
    }
}