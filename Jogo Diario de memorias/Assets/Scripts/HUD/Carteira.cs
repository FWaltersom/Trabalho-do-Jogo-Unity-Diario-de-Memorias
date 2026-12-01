using UnityEngine;
using TMPro;

// Colocar no objeto "Gerenciadores"
public class Carteira : MonoBehaviour
{
    public static Carteira Instance;
    public int dinheiro = 20;
    public TMP_Text texto;

    void Awake() { Instance = this; }
    void Start() { Atualizar(); }

    public void Ganhar(int v) { dinheiro += v; Atualizar(); }

    public bool Gastar(int v)
    {
        if (dinheiro < v) return false;
        dinheiro -= v;
        Atualizar();
        return true;
    }

    void Atualizar()
    {
        if (texto != null) texto.text = "R$ " + dinheiro;
    }
}
