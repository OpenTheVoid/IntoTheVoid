// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.MechSpiderParticles
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class MechSpiderParticles : MonoBehaviour
{
  public MechSpiderController mechSpiderController;
  private ParticleSystem particles;

  private void Start()
  {
    this.particles = (ParticleSystem) this.GetComponent(typeof (ParticleSystem));
  }

  private void Update()
  {
    float magnitude = this.mechSpiderController.inputVector.magnitude;
    float num = Mathf.Clamp(magnitude * 50f, 30f, 50f);
    ParticleSystem.EmissionModule emission = this.particles.emission;
    (emission).rateOverTime = new ParticleSystem.MinMaxCurve(num);
    ParticleSystem.MainModule main1 = this.particles.main;
    ref ParticleSystem.MainModule local = ref main1;
    ParticleSystem.MainModule main2 = this.particles.main;
    ParticleSystem.MinMaxGradient startColor = (main2).startColor;
    double r = (double) (startColor).color.r;
    ParticleSystem.MainModule main3 = this.particles.main;
    startColor = (main3).startColor;
    double g = (double) (startColor).color.g;
    ParticleSystem.MainModule main4 = this.particles.main;
    startColor = (main4).startColor;
    double b = (double) (startColor).color.b;
    double a = (double) Mathf.Clamp(magnitude, 0.4f, 1f);
    ParticleSystem.MinMaxGradient minMaxGradient = (new Color((float) r, (float) g, (float) b, (float) a));
    (local).startColor = minMaxGradient;
  }
}
