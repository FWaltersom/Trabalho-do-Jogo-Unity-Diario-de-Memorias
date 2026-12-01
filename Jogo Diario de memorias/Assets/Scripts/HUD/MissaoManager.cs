using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[System.Serializable]
public class Missao
{
    public string id;        // ex: "teatro"
    public string titulo;    // ex: "Visite o Teatro Amazonas"
    public int recompensa;   // dinheiro ao concluir
}

// Colocar no objeto "Gerenciadores"
public class MissaoManager : MonoBehaviour
{
    public static MissaoManager Instance;

    public Missao[] missoes;
    public TMP_Text textoMissao;

    [Header("Painel da missão (caderno)")]
    public GameObject painelMissao;          // quadro escuro com o texto
    public bool abrirAoMudarMissao = false;  // se marcado, abre sozinho quando a missão muda
    public float segundosVisivel = 4f;       // só vale se "abrirAoMudarMissao" estiver marcado

    float timer;
    int atual;

    // quanto vale a missão atual (usado pela pergunta para mostrar o prêmio)
    public int RecompensaAtual =>
        atual < missoes.Length ? missoes[atual].recompensa : 0;

    void Awake() { Instance = this; }

    void Start()
    {
        Atualizar();
        // começa FECHADO: só abre pelo botão do caderno (ou tecla J)
        if (painelMissao != null) painelMissao.SetActive(false);
    }

    void Update()
    {
        if (painelMissao == null) return;

        // tecla J abre e fecha
        if (Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame)
            Alternar();

        // fecha sozinho (só se foi aberto automaticamente)
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0) painelMissao.SetActive(false);
        }
    }

    // ligar no OnClick do botão do caderno
    public void Abrir()
    {
        if (painelMissao == null) return;
        painelMissao.SetActive(true);
        timer = 0;
    }

    // ligar no OnClick do botão Fechar do painel
    public void Fechar()
    {
        if (painelMissao == null) return;
        painelMissao.SetActive(false);
        timer = 0;
    }

    public void Alternar()
    {
        if (painelMissao == null) return;
        if (painelMissao.activeSelf) Fechar(); else Abrir();
    }

    // devolve true se a missão contou (era a missão da vez)
    public bool Visitou(string id)
    {
        if (atual >= missoes.Length) return false;
        if (missoes[atual].id != id) return false;   // só conta se for a missão da vez

        if (Carteira.Instance != null)
            Carteira.Instance.Ganhar(missoes[atual].recompensa);

        // aprender e explorar levanta o moral
        if (Necessidades.Instance != null)
            Necessidades.Instance.Mudar(TipoStatus.Sanidade, 10f);

        atual++;
        Atualizar();

        if (abrirAoMudarMissao && painelMissao != null)
        {
            painelMissao.SetActive(true);
            timer = segundosVisivel;
        }
        return true;
    }

    void Atualizar()
    {
        if (textoMissao == null) return;
        textoMissao.text = atual < missoes.Length
            ? "Missão: " + missoes[atual].titulo
            : "Todas as missões concluídas!";
    }
}