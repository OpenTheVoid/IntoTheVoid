// Decompiled with JetBrains decompiler
// Type: EffectTool_Stop
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class EffectTool_Stop : MonoBehaviour
{
  public ParticleSystem particle;

  private void Awake()
  {
    if (!((Object) this.particle == (Object) null))
      return;
    this.particle = this.GetComponentInChildren<ParticleSystem>();
  }

  private void OnEnable() => this.particle.Play(true);

  private void OnDisable() => this.StopParticle();

  public void StopParticle()
  {
    if (!((Object) this.particle != (Object) null))
      return;
    this.particle.Stop(true);
  }
}
