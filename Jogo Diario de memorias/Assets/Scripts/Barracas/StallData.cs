using UnityEngine;

/// <summary>Dados de uma barraca: produto, história, preço e efeito ao consumir.</summary>
[CreateAssetMenu(menuName = "Diario/Barraca", fileName = "Barraca_")]
public class StallData : ScriptableObject
{
    public string stallName;
    public string productName;
    [TextArea(3, 8)] public string story;
    [Min(0)] public int price = 10;
    public Sprite stallSprite;

    [Header("Efeito ao consumir o produto")]
    public ConsumeKind consumeKind = ConsumeKind.Food;
    [Min(0)] public float consumeAmount = 20f;
}
