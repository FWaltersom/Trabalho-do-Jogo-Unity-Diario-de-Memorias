using UnityEngine;
using UnityEngine.InputSystem;

// Colocar em cada sprite de vendedor.
// "zona" = Box Collider 2D maior que o sprite. "jogador" = o Player.
public class Vendedor : MonoBehaviour
{
    public Comida[] itens;
    public Collider2D zona;
    public Transform jogador;
    bool estavaDentro;

    void Update()
    {
        bool dentro = zona.OverlapPoint(jogador.position);

        if (dentro) LojaUI.Instance.MostrarDica(!LojaUI.Instance.Aberta);
        else if (estavaDentro) LojaUI.Instance.MostrarDica(false);
        estavaDentro = dentro;

        if (dentro && !LojaUI.Instance.Aberta &&
            Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            LojaUI.Instance.Abrir(itens);
        }
    }
}
