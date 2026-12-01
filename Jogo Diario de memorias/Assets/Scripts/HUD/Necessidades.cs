using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public enum TipoStatus { Fome, Sede, Energia, Sono, Temperatura, Sanidade, Higiene }

[System.Serializable]
public class StatusItem
{
    public TipoStatus tipo;
    public Image icone;               // Image com Image Type = Filled (o "Fill" do ícone)
    public float valor = 100;
    public float perdaPorSegundo = 0.5f;
}

// Colocar no PLAYER (precisa de Rigidbody2D)
public class Necessidades : MonoBehaviour
{
    public static Necessidades Instance;

    public float max = 100;
    public StatusItem[] status;

    [Header("Corrida")]
    public float gastoCorrida = 15f;
    public float recuperaEnergia = 8f;

    [Header("Aparência dos ícones")]
    public Color corNormal = Color.white;
    public Color corCritica = new Color(1f, 0.3f, 0.3f);
    public float limiteCritico = 25f;

    public bool Correndo { get; private set; }
    bool exausto;
    Rigidbody2D rb;

    // quanto mais status zerados, mais lento o jogador (energia não conta)
    public float MultiplicadorVelocidade
    {
        get
        {
            int zerados = 0;
            foreach (var s in status)
                if (s.tipo != TipoStatus.Energia && s.valor <= 0) zerados++;
            return zerados == 0 ? 1f : (zerados == 1 ? 0.7f : 0.5f);
        }
    }

    void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    StatusItem Achar(TipoStatus t)
    {
        foreach (var s in status) if (s.tipo == t) return s;
        return null;
    }

    public float Valor(TipoStatus t)
    {
        var s = Achar(t);
        return s != null ? s.valor : max;
    }

    public void Mudar(TipoStatus t, float delta)
    {
        var s = Achar(t);
        if (s == null) return;
        s.valor = Mathf.Clamp(s.valor + delta, 0, max);
    }

    public void Consumir(Comida c)
    {
        Mudar(TipoStatus.Fome, c.fome);
        Mudar(TipoStatus.Sede, c.sede);
        Mudar(TipoStatus.Energia, c.energia);
        Mudar(TipoStatus.Sono, c.sono);
        Mudar(TipoStatus.Temperatura, c.temperatura);
        Mudar(TipoStatus.Sanidade, c.sanidade);
        Mudar(TipoStatus.Higiene, c.higiene);
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // perda com o tempo (energia é tratada abaixo)
        foreach (var s in status)
        {
            if (s.tipo == TipoStatus.Energia) continue;
            s.valor = Mathf.Max(0, s.valor - s.perdaPorSegundo * dt);
        }

        // energia e corrida
        bool movendo = rb.linearVelocity.sqrMagnitude > 0.01f;
        bool quer = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        var en = Achar(TipoStatus.Energia);

        if (en == null)
        {
            Correndo = quer && movendo;
        }
        else
        {
            if (exausto && en.valor >= 20f) exausto = false;
            Correndo = quer && movendo && !exausto && en.valor > 0;

            if (Correndo)
            {
                en.valor -= gastoCorrida * dt;
                if (en.valor <= 0) { en.valor = 0; exausto = true; Correndo = false; }
            }
            else
            {
                // sem sono, a energia volta mais devagar
                float rec = recuperaEnergia * (Valor(TipoStatus.Sono) > 0 ? 1f : 0.4f);
                en.valor = Mathf.Min(max, en.valor + rec * dt);
            }
        }

        // atualizar os ícones
        foreach (var s in status)
        {
            if (s.icone == null) continue;
            s.icone.fillAmount = s.valor / max;
            s.icone.color = s.valor <= limiteCritico ? corCritica : corNormal;
        }
    }
}
