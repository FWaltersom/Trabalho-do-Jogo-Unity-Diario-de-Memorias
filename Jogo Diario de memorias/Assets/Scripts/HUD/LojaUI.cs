using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Colocar num objeto SEMPRE ATIVO (ex: "LojaController" dentro do Canvas),
// nao no proprio painel.
public class LojaUI : MonoBehaviour
{
    public static LojaUI Instance;

    public GameObject painel;      // painel da loja
    public GameObject dica;        // texto "Aperte E para comprar"
    public Transform lista;        // objeto com Vertical Layout Group
    public Button prefabBotao;     // botao com um TMP_Text filho
    public TMP_Text mensagem;
    public PlayerController jogador;

    public bool Aberta => painel.activeSelf;

    void Awake()
    {
        Instance = this;
        painel.SetActive(false);
        dica.SetActive(false);
    }

    public void MostrarDica(bool v) { dica.SetActive(v && !Aberta); }

    public void Abrir(Comida[] itens)
    {
        foreach (Transform t in lista) Destroy(t.gameObject);

        foreach (var c in itens)
        {
            var b = Instantiate(prefabBotao, lista);
            b.gameObject.SetActive(true);
            b.GetComponentInChildren<TMP_Text>().text = c.nome + "   R$ " + c.preco;
            var item = c;
            b.onClick.AddListener(() => Comprar(item));
        }

        mensagem.text = "";
        painel.SetActive(true);
        dica.SetActive(false);
        Parar(true);
    }

    void Comprar(Comida c)
    {
        if (Carteira.Instance.Gastar(c.preco))
        {
            Necessidades.Instance.Consumir(c);
            mensagem.text = "Voce comeu " + c.nome + "!";
        }
        else
        {
            mensagem.text = "Dinheiro insuficiente.";
        }
    }

    // Ligar no OnClick do botao Fechar
    public void Fechar()
    {
        painel.SetActive(false);
        Parar(false);
    }

    void Parar(bool parar)
    {
        jogador.enabled = !parar;
        var rb = jogador.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }
}
