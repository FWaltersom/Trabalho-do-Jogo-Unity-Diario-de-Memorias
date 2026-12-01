using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Menu: Tools > Diario > Criar dados das barracas.
/// Configura os sprites em Assets/Sprites/Barracas e cria 12 StallData
/// (produto, história, preço) em Assets/Data/Barracas. Pode rodar de novo
/// sem apagar o que você já editou: assets existentes são mantidos.
/// </summary>
public static class StallDataGenerator
{
    const string SpritesFolder = "Assets/Sprites/Barracas";
    const string DataFolder = "Assets/Data/Barracas";

    struct Entry
    {
        public string id, stall, product, story;
        public int price;
        public ConsumeKind kind;
        public float amount;
        public Entry(string id, string stall, string product, int price, ConsumeKind kind, float amount, string story)
        { this.id = id; this.stall = stall; this.product = product; this.price = price; this.kind = kind; this.amount = amount; this.story = story; }
    }

    static readonly Entry[] Entries =
    {
        new Entry("tacaca", "Tacacá", "Tacacá quentinho na cuia", 12, ConsumeKind.Food, 25,
            "Servido em cuia, o tacacá leva tucupi, goma, jambu e camarão seco. O jambu faz a boca formigar, e quem prova pela primeira vez nunca esquece. É o lanche do fim de tarde nas ruas de Belém."),
        new Entry("tambaqui", "Tambaqui", "Tambaqui assado", 18, ConsumeKind.Food, 35,
            "O tambaqui é um dos peixes mais queridos dos rios da Amazônia. Assado na brasa, a costela do peixe é a parte mais disputada da mesa nos domingos de família."),
        new Entry("pirarucu", "Pirarucu", "Pirarucu fresco", 25, ConsumeKind.Food, 40,
            "Gigante dos rios, o pirarucu pode passar dos dois metros e é chamado de bacalhau da Amazônia. Comunidades ribeirinhas cuidam da pesca com manejo, para que o peixe nunca acabe."),
        new Entry("acai", "Açaí", "Açaí na tigela", 10, ConsumeKind.Food, 20,
            "O açaí vem de uma palmeira que cresce à beira dos rios. Na Amazônia ele é comido grosso, sem açúcar, com farinha e peixe frito, e alimenta famílias inteiras o ano todo."),
        new Entry("banana_frita", "Banana Frita", "Banana frita crocante", 6, ConsumeKind.Food, 15,
            "Fatias de banana douradas na hora, crocantes por fora e macias por dentro. É o petisco barato que acompanha a conversa na feira desde cedo."),
        new Entry("pato_no_tucupi", "Pato no Tucupi", "Pato no tucupi", 22, ConsumeKind.Food, 40,
            "Prato símbolo do Círio de Nazaré, em Belém. O pato cozinha no tucupi amarelinho, com jambu, e a casa inteira se reúne para almoçar na festa."),
        new Entry("quiabo", "Quiabo", "Refogado de quiabo", 8, ConsumeKind.Food, 15,
            "Refogado com tomate, cebola e pimenta-de-cheiro, o quiabo chega à mesa simples e cheio de sabor. É a comida de todo dia de muita casa ribeirinha."),
        new Entry("manicoba", "Maniçoba", "Maniçoba", 20, ConsumeKind.Food, 40,
            "A maniçoba é feita com a folha da mandioca, moída e cozida por vários dias até ficar segura para comer. Muita paciência e muito tempero fazem dela um prato de festa."),
        new Entry("caldeirada", "Caldeirada", "Caldeirada de peixe", 24, ConsumeKind.Food, 45,
            "Peixe do rio, pimentão, tomate e coentro, tudo cozido devagar na panela de ferro. Quem chega com fome e sente o cheiro da caldeirada fica na barraca até raspar o fundo."),
        new Entry("tapioca", "Tapioca", "Tapioca", 7, ConsumeKind.Food, 18,
            "A goma da mandioca vira um disco branquinho na frigideira quente. A receita vem dos povos indígenas, e hoje se recheia de queijo, coco ou o que a freguesa pedir."),
        new Entry("cupuacu", "Cupuaçu", "Creme de cupuaçu", 9, ConsumeKind.Food, 20,
            "Parente do cacau, o cupuaçu tem polpa cremosa e cheiro forte e doce. Vira creme, suco e doce, e perfuma a feira inteira quando a fruta é aberta."),
        new Entry("caxiri", "Caxiri", "Caxiri gelado", 14, ConsumeKind.Drink, 30,
            "Bebida de mandioca feita há muitos séculos pelos povos indígenas, preparada com cuidado e servida em ocasiões especiais. Na barraca ele é guardado no pote de barro, fresquinho."),
    };

    [MenuItem("Tools/Diario/Criar dados das barracas")]
    public static void Generate()
    {
        SetupSprites();
        Directory.CreateDirectory(DataFolder);
        AssetDatabase.Refresh();

        int created = 0;
        foreach (var e in Entries)
        {
            string path = $"{DataFolder}/Barraca_{e.id}.asset";
            if (AssetDatabase.LoadAssetAtPath<StallData>(path) != null) continue;

            var d = ScriptableObject.CreateInstance<StallData>();
            d.stallName = e.stall;
            d.productName = e.product;
            d.story = e.story;
            d.price = e.price;
            d.consumeKind = e.kind;
            d.consumeAmount = e.amount;
            d.stallSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesFolder}/{e.id}.png");
            AssetDatabase.CreateAsset(d, path);
            created++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[Barracas] {created} StallData criados em {DataFolder}.");
    }

    static void SetupSprites()
    {
        foreach (var e in Entries)
        {
            string path = $"{SpritesFolder}/{e.id}.png";
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) continue;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.spritePixelsPerUnit = 100;
            imp.SaveAndReimport();
        }
    }
}
