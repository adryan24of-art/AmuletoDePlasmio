using System.Collections;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using Needleforge;
using Needleforge.Data;
using TeamCherry.Localization;
using UnityEngine;

namespace AmuletoDePlasmio;

[BepInPlugin(Id, "AmuletoDePlasmio", "0.1.0")]
[BepInDependency("io.github.needleforge")]
[BepInDependency("org.silksong-modding.i18n")]
public class Plugin : BaseUnityPlugin
{
    public const string Id = "io.github.amuletodeplasmio";
    private ConfigEntry<KeyCode> tecla = null!;
    private ConfigEntry<KeyCode> botao = null!;
    private ConfigEntry<int> dano = null!;
    private ConfigEntry<int> custoSeda = null!;
    private ConfigEntry<float> recarga = null!;
    private ConfigEntry<float> raio = null!;
    private ToolData amuleto = null!;
    private Arte arte = null!;
    private float proximoUso;
    private ConfigEntry<bool> botaoNaTela = null!;
    private ConfigEntry<float> botaoX = null!;
    private ConfigEntry<float> botaoY = null!;

    private void Awake()
    {
        tecla = Config.Bind("Controles", "Tecla", KeyCode.G, "Tecla para jogar a bomba");
        botao = Config.Bind("Controles", "BotaoControle", KeyCode.JoystickButton9, "Botao do controle");
        dano = Config.Bind("Bomba", "Dano", 25, "Dano da explosao");
        custoSeda = Config.Bind("Bomba", "CustoDeSeda", 1, "Seda gasta por bomba (0 = de graca)");
        recarga = Config.Bind("Bomba", "Recarga", 1.5f, "Segundos entre bombas");
        raio = Config.Bind("Bomba", "Raio", 2.5f, "Raio da explosao");
        botaoNaTela = Config.Bind("Toque", "BotaoNaTela", true, "Mostra um botao para jogar a bomba");
        botaoX = Config.Bind("Toque", "PosicaoX", 0.82f, "0 = esquerda, 1 = direita");
        botaoY = Config.Bind("Toque", "PosicaoY", 0.35f, "0 = topo, 1 = base");
        arte = new Arte { Bomba = Carregar("bomba",140f), Gota = Carregar("gota",100f), Caco = Carregar("caco",100f) };
        Vector2 centro = new(0.5f,0.5f);
        Vector2 baseDaCupula = new(0.5f,90f/280f);
        arte.Carga = CarregarQuadros("esfera",0,4,centro);
        arte.NoAr = CarregarQuadros("esfera",4,6,centro);
        arte.NoChao = CarregarQuadros("cupula",0,10,baseDaCupula);
        amuleto = NeedleforgePlugin.AddTool("AmuletoDePlasmio",ToolItemType.Yellow,
            new LocalisedString($"Mods.{Id}","NOME"),new LocalisedString($"Mods.{Id}","DESC"),Carregar("amuleto",100f));
    }
    private void Update() { if (Input.GetKeyDown(tecla.Value) || Input.GetKeyDown(botao.Value)) TentarJogar(); }
    private void OnGUI()
    {
        if (!botaoNaTela.Value || !PodeUsar()) return;
        float lado=Screen.height*0.16f;
        Rect area=new(botaoX.Value*(Screen.width-lado),botaoY.Value*(Screen.height-lado),lado,lado);
        if (GUI.Button(area,arte.Bomba.texture)) TentarJogar();
    }
    private bool PodeUsar()
    {
        HeroController hero=HeroController.instance;
        return hero!=null && Time.timeScale>0f && hero.acceptingInput && amuleto.IsEquipped;
    }
    private void TentarJogar()
    {
        if (!PodeUsar() || Time.time<proximoUso) return;
        HeroController hero=HeroController.instance;
        int custo=custoSeda.Value;
        if(custo>0){ if(PlayerData.instance.silk<custo)return; hero.TakeSilk(custo); }
        proximoUso=Time.time+recarga.Value;
        StartCoroutine(CarregarEJogar());
    }
    private IEnumerator CarregarEJogar()
    {
        HeroController hero=HeroController.instance;
        Vector3 mao=hero.transform.position+new Vector3(hero.cState.facingRight?0.8f:-0.8f,0.5f,0f);
        Animacao.Tocar(arte.Carga,mao,2.3f);
        yield return new WaitForSeconds(0.2f);
        if(hero!=null) Jogar(hero);
    }
    private void Jogar(HeroController hero)
    {
        float lado=hero.cState.facingRight?1f:-1f;
        GameObject obj=new("BombaDePlasmio");
        obj.transform.position=hero.transform.position+new Vector3(lado*0.8f,0.5f,0f);
        obj.transform.localScale=Vector3.one*0.3f;
        SpriteRenderer render=obj.AddComponent<SpriteRenderer>(); render.sprite=arte.Bomba; render.sortingOrder=100;
        Rigidbody2D corpo=obj.AddComponent<Rigidbody2D>(); corpo.gravityScale=1.5f; corpo.linearVelocity=new Vector2(lado*14f,7f);
        Bomba bomba=obj.AddComponent<Bomba>(); bomba.dano=dano.Value; bomba.raio=raio.Value;
        bomba.direcao=lado>0?0f:180f; bomba.arte=arte; corpo.angularVelocity=-lado*360f;
    }
    private static Sprite[] CarregarQuadros(string prefixo,int inicio,int total,Vector2 pivo)
    {
        Sprite[] quadros=new Sprite[total];
        for(int i=0;i<total;i++) quadros[i]=Carregar($"{prefixo}_{inicio+i}",250f,pivo);
        return quadros;
    }
    private static Sprite Carregar(string nome,float pixelsPorUnidade,Vector2? pivo=null)
    {
        using Stream stream=Assembly.GetExecutingAssembly().GetManifestResourceStream($"AmuletoDePlasmio.Assets.{nome}.png")!;
        using MemoryStream memoria=new(); stream.CopyTo(memoria);
        Texture2D tex=new(2,2,TextureFormat.RGBA32,false); tex.LoadImage(memoria.ToArray());
        return Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),pivo??new Vector2(0.5f,0.5f),pixelsPorUnidade);
    }
}