using UnityEngine;

// Criar itens: botão direito no Project > Create > Diario > Comida
// Serve também para água, remédio, bandagem etc. (preencha só o que recupera)
[CreateAssetMenu(menuName = "Diario/Comida")]
public class Comida : ScriptableObject
{
    public string nome;
    public int preco;
    public Sprite icone;

    [Header("Quanto recupera")]
    public float fome;
    public float sede;
    public float energia;
    public float sono;
    public float temperatura;
    public float sanidade;
    public float higiene;
}
