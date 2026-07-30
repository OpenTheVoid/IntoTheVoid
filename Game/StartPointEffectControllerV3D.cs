// Decompiled with JetBrains decompiler
// Type: StartPointEffectControllerV3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class StartPointEffectControllerV3D : MonoBehaviour
{
  public Light pointLight;
  public float pointLightRange = 10f;
  public float pointLightIntensity = 1f;
  public ParticleSystem[] scalingParticleSystems;
  public ParticleSystem[] emittingParticleSystems;
  public bool emit;
  public AnimationCurve progressCurve;
  public AnimationCurve impactCurve;
  public Color finalColor;
  private float globalProgress;
  private float globalResultProgress;
  private float globalImpactProgress;
  private float globalImpactResultProgress;
  private float resultProgress;
  private Vector3[] initialLocalScale;
  private bool isStop = true;

  public void StartEffect()
  {
    this.isStop = false;
    this.initialLocalScale = new Vector3[this.scalingParticleSystems.Length];
    for (int index = 0; index < this.scalingParticleSystems.Length; ++index)
      this.initialLocalScale[index] = ((Component) this.scalingParticleSystems[index]).transform.localScale;
  }

  public void StopEffect() => this.isStop = true;

  public void SetGlobalProgress(float gp) => this.globalProgress = gp;

  public void SetFinalColor(Color col) => this.finalColor = col;

  public void SetGlobalImpactProgress(float gp) => this.globalImpactProgress = gp;

  public void OnUpdate() => this.Update();

  private void Update()
  {
    if (this.isStop)
      return;
    this.emit = (double) this.resultProgress > 0.89999997615814209;
    this.globalImpactResultProgress = this.impactCurve.Evaluate(this.globalImpactProgress);
    if ((double) this.globalImpactResultProgress == 0.0)
      this.globalImpactResultProgress = 1f / 1000f;
    this.globalResultProgress = this.progressCurve.Evaluate(this.globalProgress);
    this.resultProgress = this.globalImpactResultProgress + this.globalResultProgress;
    for (int index = 0; index < this.scalingParticleSystems.Length; ++index)
    {
      ((Component) this.scalingParticleSystems[index]).transform.localScale = this.initialLocalScale[index] * this.resultProgress;
      if ((double) this.resultProgress < 0.0099999997764825821)
        ((Component) this.scalingParticleSystems[index]).gameObject.SetActive(false);
      else
        ((Component) this.scalingParticleSystems[index]).gameObject.SetActive(true);
    }
    if (this.emit)
    {
      foreach (ParticleSystem emittingParticleSystem in this.emittingParticleSystems)
      {
        ParticleSystem.EmissionModule emission = emittingParticleSystem.emission;
        (emission).enabled = true;
      }
    }
    else
    {
      foreach (ParticleSystem emittingParticleSystem in this.emittingParticleSystems)
      {
        ParticleSystem.EmissionModule emission = emittingParticleSystem.emission;
        (emission).enabled = false;
      }
    }
    if (!((Object) this.pointLight != (Object) null))
      return;
    this.pointLight.color = this.finalColor;
    this.pointLight.range = this.transform.lossyScale.x * this.pointLightRange;
    this.pointLight.intensity = this.resultProgress * this.pointLightIntensity;
  }
}
