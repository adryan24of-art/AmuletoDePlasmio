using UnityEngine;
namespace AmuletoDePlasmio;
public class Arte
{
 public Sprite Bomba=null!,Gota=null!,Caco=null!; public Sprite[] Carga=null!,NoAr=null!,NoChao=null!;
}
public class Animacao : MonoBehaviour
{
 private const float DuracaoQuadro=0.05f; private Sprite[] quadros=null!; private SpriteRenderer render=null!; private float tempo;
 public static void Tocar(Sprite[] quadros,Vector3 posicao,float escala){
  GameObject obj=new("AnimacaoDePlasmio");obj.transform.position=posicao;obj.transform.localScale=Vector3.one*escala;
  Animacao anim=obj.AddComponent<Animacao>();anim.render=obj.AddComponent<SpriteRenderer>();anim.render.sortingOrder=101;anim.render.sprite=quadros[0];anim.quadros=quadros;
 }
 private void Update(){tempo+=Time.deltaTime;int quadro=(int)(tempo/DuracaoQuadro);if(quadro>=quadros.Length)Destroy(gameObject);else render.sprite=quadros[quadro];}
}
public class Particula : MonoBehaviour
{
 private SpriteRenderer render=null!;private Vector2 velocidade;private float gravidade,giro,vida,idade,escala,escalaFinal;
 public static void Criar(Sprite sprite,Vector3 posicao,Vector2 velocidade,float gravidade,float vida,float escala,float giro=0f,float escalaFinal=-1f,int ordem=99){
  GameObject obj=new("ParticulaDePlasmio");obj.transform.position=posicao;obj.transform.localScale=Vector3.one*escala;
  Particula p=obj.AddComponent<Particula>();p.render=obj.AddComponent<SpriteRenderer>();p.render.sprite=sprite;p.render.sortingOrder=ordem;
  p.velocidade=velocidade;p.gravidade=gravidade;p.vida=vida;p.escala=escala;p.escalaFinal=escalaFinal<0f?escala*0.3f:escalaFinal;p.giro=giro;
 }
 private void Update(){
  idade+=Time.deltaTime;if(idade>=vida){Destroy(gameObject);return;}
  float resta=1f-idade/vida,suave=1f-resta*resta;velocidade.y-=gravidade*Time.deltaTime;
  transform.position+=(Vector3)(velocidade*Time.deltaTime);transform.Rotate(0f,0f,giro*Time.deltaTime);
  transform.localScale=Vector3.one*Mathf.Lerp(escala,escalaFinal,suave);render.color=new Color(1f,1f,1f,Mathf.Clamp01(resta*2f));
 }
}