using System.Collections.Generic;
using UnityEngine;
namespace AmuletoDePlasmio;
public class Bomba : MonoBehaviour
{
 public int dano; public float raio; public float direcao; public Arte arte=null!;
 private const float RaioContato=0.35f, Pavio=2f, IntervaloRastro=0.035f;
 private float idade,tempoRastro; private bool explodiu;
 private void FixedUpdate(){if(explodiu)return; idade+=Time.fixedDeltaTime; if(idade>=Pavio||Encostou())Explodir();}
 private bool Encostou(){
  Vector2 pos=transform.position;
  if(Physics2D.OverlapCircle(pos,RaioContato,LayerMask.GetMask("Terrain")))return true;
  foreach(Collider2D col in Physics2D.OverlapCircleAll(pos,RaioContato)){HealthManager vida=col.GetComponentInParent<HealthManager>();if(vida!=null&&vida.hp>0)return true;}
  return false;
 }
 private void Explodir(){
  explodiu=true; MostrarExplosao(); HashSet<HealthManager> atingidos=new();
  foreach(Collider2D col in Physics2D.OverlapCircleAll(transform.position,raio)){
   HealthManager vida=col.GetComponentInParent<HealthManager>(); if(vida==null||!atingidos.Add(vida))continue;
   vida.Hit(new HitInstance{Source=gameObject,AttackType=AttackTypes.Generic,DamageDealt=dano,Direction=direcao,Multiplier=1f,MagnitudeMultiplier=1f});
  }
 }
 private void MostrarExplosao(){
  RaycastHit2D chao=Physics2D.Raycast(transform.position,Vector2.down,0.8f,LayerMask.GetMask("Terrain"));
  if(chao)Animacao.Tocar(arte.NoChao,chao.point,raio*2f);else Animacao.Tocar(arte.NoAr,transform.position,raio*2f);
  for(int i=0;i<12;i++){Vector2 v=Random.insideUnitCircle.normalized*Random.Range(4f,9f);Particula.Criar(arte.Gota,transform.position,v+Vector2.up*3f,22f,Random.Range(0.3f,0.6f),Random.Range(0.6f,1.1f));}
  for(int i=0;i<4;i++){Vector2 v=new(Random.Range(-6f,6f),Random.Range(4f,10f));Particula.Criar(arte.Caco,transform.position,v,30f,0.7f,Random.Range(0.6f,1f),Random.Range(-720f,720f));}
 }
 private void Update(){if(!explodiu)AnimarVoo();}
 private void LateUpdate(){if(explodiu)Destroy(gameObject);}
 private void AnimarVoo(){
  float t=Mathf.Clamp01(idade/0.12f); float escala=t<1f?Mathf.Lerp(0.3f,1.25f,t):1f+0.06f*Mathf.Sin(idade*30f);
  transform.localScale=Vector3.one*escala; tempoRastro+=Time.deltaTime;if(tempoRastro<IntervaloRastro)return;tempoRastro=0f;
  Vector3 desvio=Random.insideUnitCircle*0.15f;Particula.Criar(arte.Gota,transform.position+desvio,Vector2.up*0.6f,0f,0.28f,Random.Range(0.7f,1.1f));
 }
}