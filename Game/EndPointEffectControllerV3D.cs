// Decompiled with JetBrains decompiler
// Type: EndPointEffectControllerV3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class EndPointEffectControllerV3D : MonoBehaviour
{
  public Light pointLight;
  public float pointLightRange = 10f;
  public float pointLightIntensity = 1f;
  public Color finalColor;
  public AnimationCurve progressCurve;
  public AnimationCurve impactCurve;
  public ParticleSystem[] emittingParticleSystems;
  public GameObject[] scalingComponents;
  public bool emit;
  private bool currentEmit;
  private Vector3 endPointPosition;
  private float globalProgress;
  private float globalResultProgress;
  private float globalImpactProgress;
  private float globalImpactResultProgress;
  private float resultProgress;
  private Vector3[] initialLocalScale;
  private LaserLineV3D getEndPointPositionFrom;
  private bool stopLaser = true;

  public void StartEffect(LaserLineV3D laserLineV3D)
  {
    this.stopLaser = false;
    this.SetEmission();
    this.getEndPointPositionFrom = laserLineV3D;
    this.endPointPosition = this.getEndPointPositionFrom.GetEndPointPosition();
    this.initialLocalScale = new Vector3[this.scalingComponents.Length];
    for (int index = 0; index < this.scalingComponents.Length; ++index)
      this.initialLocalScale[index] = this.scalingComponents[index].transform.localScale;
  }

  public void StopEffect()
  {
    this.stopLaser = true;
    for (int index = 0; index < this.scalingComponents.Length; ++index)
      this.scalingComponents[index].transform.localScale = this.initialLocalScale[index];
  }

  public void SetFinalColor(Color col) => this.finalColor = col;

  private void SetEmission()
  {
    foreach (ParticleSystem emittingParticleSystem in this.emittingParticleSystems)
    {
      ParticleSystem.EmissionModule emission = emittingParticleSystem.emission;
      (emission).enabled = this.emit;
    }
  }

  public void SetGlobalProgress(float gp) => this.globalProgress = gp;

  public void SetGlobalImpactProgress(float gp) => this.globalImpactProgress = gp;

  public void OnUpdate() => this.Update();

  private void Update()
  {
    if (this.stopLaser)
      return;
    if ((Object) this.getEndPointPositionFrom != (Object) null)
    {
      this.endPointPosition = this.getEndPointPositionFrom.GetEndPointPosition();
      this.gameObject.transform.position = this.endPointPosition;
    }
    if (this.currentEmit != this.emit)
      this.SetEmission();
    this.currentEmit = this.emit;
    if ((double) this.globalProgress == 0.0)
    {
      this.globalResultProgress = 0.0f;
      this.globalImpactResultProgress = this.impactCurve.Evaluate(this.globalImpactProgress);
    }
    else
    {
      this.globalResultProgress = this.progressCurve.Evaluate(this.globalProgress);
      this.globalImpactResultProgress = 0.0f;
    }
    this.resultProgress = this.globalImpactResultProgress + this.globalResultProgress;
    for (int index = 0; index < this.scalingComponents.Length; ++index)
    {
      this.scalingComponents[index].transform.localScale = this.initialLocalScale[index] * this.resultProgress;
      if ((double) this.resultProgress < 0.0099999997764825821)
        this.scalingComponents[index].gameObject.SetActive(false);
      else
        this.scalingComponents[index].gameObject.SetActive(true);
    }
    if (!((Object) this.pointLight != (Object) null))
      return;
    this.pointLight.color = this.finalColor;
    this.pointLight.range = this.transform.lossyScale.x * this.pointLightRange;
    this.pointLight.intensity = this.resultProgress * this.pointLightIntensity;
  }
}
