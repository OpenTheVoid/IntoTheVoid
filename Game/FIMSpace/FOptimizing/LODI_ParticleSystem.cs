// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.LODI_ParticleSystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public sealed class LODI_ParticleSystem : ILODInstance
{
  internal int index = -1;
  internal string LODName = "";
  [HideInInspector]
  public bool SetDisabled;
  internal float QLowerer = 1f;
  internal float CullingDelay;
  [HideInInspector]
  [SerializeField]
  private bool _Locked;
  [SerializeField]
  [HideInInspector]
  private ParticleSystem cmp;
  [Space(4f)]
  [FPD_Suffix(0.0f, 1f, FPD_SuffixAttribute.SuffixMode.From0to100, "%", true)]
  [Tooltip("Percentage value of emmision rate for LOD level (percentage of initial emmission rate)")]
  public float EmmissionAmount = 1f;
  [FPD_Suffix(0.0f, 1f, FPD_SuffixAttribute.SuffixMode.From0to100, "%", true)]
  [Tooltip("Percentage value of burst rates for LOD level (percentage of initial burst rates)")]
  public float BurstsAmount = 1f;
  [FPD_Suffix(0.0f, 5f, FPD_SuffixAttribute.SuffixMode.PercentageUnclamped, "%", true)]
  [Tooltip("Multiplier for particles size, if you make emmission smaller, particle size should become bigger to mask lower quality in distance")]
  public float ParticleSizeMul = 1f;
  [SerializeField]
  [HideInInspector]
  private ParticleSystem.Burst[] Bursts;
  [FPD_Suffix(0.0f, 1f, FPD_SuffixAttribute.SuffixMode.From0to100, "%", true)]
  [Tooltip("Percentage value of 'Max Particles' count for LOD level (percentage of initial 'Max Particles' count)")]
  public float MaxParticlAmount = 1f;
  [Tooltip("Percentage value of emmision rate over distance for LOD level (percentage of initial emmission rate)")]
  [FPD_Suffix(0.0f, 1f, FPD_SuffixAttribute.SuffixMode.From0to100, "%", true)]
  public float OverDistanceMul = 1f;
  [FPD_Suffix(0.0f, 1f, FPD_SuffixAttribute.SuffixMode.From0to100, "%", true)]
  [Tooltip("Percentage Alpha values of 'ColorOverLifetimeAlpha' for LOD level (percentage of initial 'ColorOverLifetimeAlpha' alpha keys on gradient)")]
  public float LifetimeAlpha = 1f;
  [SerializeField]
  [HideInInspector]
  private ParticleSystem.MinMaxGradient ColorOverLifetime;

  public int Index
  {
    get => this.index;
    set => this.index = value;
  }

  public string Name
  {
    get => this.LODName;
    set => this.LODName = value;
  }

  public bool CustomEditor => false;

  public bool Disable
  {
    get => this.SetDisabled;
    set => this.SetDisabled = value;
  }

  public bool DrawDisableOption => true;

  public bool SupportingTransitions => true;

  public bool DrawLowererSlider => true;

  public float QualityLowerer
  {
    get => this.QLowerer;
    set => this.QLowerer = value;
  }

  public string HeaderText => "Particle System LOD Settings";

  public float ToCullDelay => this.CullingDelay;

  public bool SupportVersions => false;

  public int DrawingVersion
  {
    get => 1;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public bool LockSettings
  {
    get => this._Locked;
    set => this._Locked = value;
  }

  public Texture Icon => (Texture) null;

  public Component TargetComponent => (Component) this.cmp;

  public void SetSameValuesAsComponent(Component component)
  {
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component is null instead of ParticleSystem!");
    ParticleSystem particleSystem = component as ParticleSystem;
    if (!((UnityEngine.Object) particleSystem != (UnityEngine.Object) null))
      return;
    this.cmp = particleSystem;
    ParticleSystem.EmissionModule emission1 = particleSystem.emission;
    this.EmmissionAmount = (emission1).rateOverTimeMultiplier;
    ParticleSystem.EmissionModule emission2 = particleSystem.emission;
    this.OverDistanceMul = (emission2).rateOverDistanceMultiplier;
    this.BurstsAmount = 1f;
    ParticleSystem.EmissionModule emission3 = particleSystem.emission;
    ParticleSystem.Burst[] burstArray = new ParticleSystem.Burst[(emission3).burstCount];
    emission3 = particleSystem.emission;
    (emission3).GetBursts(burstArray);
    this.Bursts = burstArray;
    ParticleSystem.MainModule main1 = particleSystem.main;
    this.MaxParticlAmount = (float) (main1).maxParticles;
    this.LifetimeAlpha = 1f;
    ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
    this.ColorOverLifetime = (colorOverLifetime).color;
    ParticleSystem.MainModule main2 = particleSystem.main;
    this.ParticleSizeMul = (main2).startSizeMultiplier;
  }

  public void ApplySettingsToTheComponent(Component component, ILODInstance initialSettingsRef)
  {
    LODI_ParticleSystem lodiParticleSystem = initialSettingsRef as LODI_ParticleSystem;
    ParticleSystem particleSystem = component as ParticleSystem;
    if (lodiParticleSystem == null || (UnityEngine.Object) particleSystem == (UnityEngine.Object) null)
    {
      Debug.Log((object) "[OPTIMIZERS] Target LOD is not ParticleSystem LOD or is null");
    }
    else
    {
      ParticleSystemRenderer component1 = ((Component) particleSystem).GetComponent<ParticleSystemRenderer>();
      if (this.Disable)
        ((Renderer) component1).enabled = false;
      else
        ((Renderer) component1).enabled = true;
      ParticleSystem.EmissionModule emission = particleSystem.emission;
      ParticleSystem.MainModule main1 = particleSystem.main;
      (emission).rateOverTimeMultiplier = lodiParticleSystem.EmmissionAmount * this.EmmissionAmount;
      (emission).rateOverDistanceMultiplier = lodiParticleSystem.OverDistanceMul * this.OverDistanceMul;
      if (lodiParticleSystem.Bursts != null)
      {
        ParticleSystem.Burst[] burstArray = new ParticleSystem.Burst[lodiParticleSystem.Bursts.Length];
        for (int index = 0; index < burstArray.Length; ++index)
        {
          burstArray[index] = lodiParticleSystem.Bursts[index];
          (burstArray[index]).minCount = (short) ((double) (lodiParticleSystem.Bursts[index]).minCount * (double) this.BurstsAmount);
          (burstArray[index]).maxCount = (short) ((double) (lodiParticleSystem.Bursts[index]).maxCount * (double) this.BurstsAmount);
        }
        (emission).SetBursts(burstArray);
      }
      (main1).maxParticles = (int) ((double) lodiParticleSystem.MaxParticlAmount * (double) this.MaxParticlAmount);
      ParticleSystem.ColorOverLifetimeModule colorOverLifetime1 = particleSystem.colorOverLifetime;
      ParticleSystem.MinMaxGradient color1 = (colorOverLifetime1).color;
      if ((lodiParticleSystem.ColorOverLifetime).mode == (ParticleSystemGradientMode)1)
      {
        if ((lodiParticleSystem.ColorOverLifetime).gradient != null)
        {
          GradientAlphaKey[] gradientAlphaKeyArray = new GradientAlphaKey[(lodiParticleSystem.ColorOverLifetime).gradient.alphaKeys.Length];
          for (int index = 0; index < gradientAlphaKeyArray.Length; ++index)
          {
            gradientAlphaKeyArray[index].alpha = (lodiParticleSystem.ColorOverLifetime).gradient.alphaKeys[index].alpha * this.LifetimeAlpha;
            gradientAlphaKeyArray[index].time = (lodiParticleSystem.ColorOverLifetime).gradient.alphaKeys[index].time;
          }
          Gradient gradient = (color1).gradient;
          colorOverLifetime1 = particleSystem.colorOverLifetime;
          ParticleSystem.MinMaxGradient color2 = (colorOverLifetime1).color;
          GradientColorKey[] colorKeys = (color2).gradient.colorKeys;
          GradientAlphaKey[] alphaKeys = gradientAlphaKeyArray;
          gradient.SetKeys(colorKeys, alphaKeys);
        }
      }
      else if ((lodiParticleSystem.ColorOverLifetime).gradientMin != null)
      {
        GradientAlphaKey[] gradientAlphaKeyArray1 = new GradientAlphaKey[(lodiParticleSystem.ColorOverLifetime).gradientMin.alphaKeys.Length];
        for (int index = 0; index < gradientAlphaKeyArray1.Length; ++index)
        {
          (color1).gradientMin.alphaKeys[index].alpha = (lodiParticleSystem.ColorOverLifetime).gradientMin.alphaKeys[index].alpha * this.LifetimeAlpha;
          (color1).gradientMin.alphaKeys[index].time = (lodiParticleSystem.ColorOverLifetime).gradientMin.alphaKeys[index].time;
        }
        Gradient gradientMin = (color1).gradientMin;
        colorOverLifetime1 = particleSystem.colorOverLifetime;
        ParticleSystem.MinMaxGradient color3 = (colorOverLifetime1).color;
        GradientColorKey[] colorKeys1 = (color3).gradient.colorKeys;
        GradientAlphaKey[] alphaKeys1 = gradientAlphaKeyArray1;
        gradientMin.SetKeys(colorKeys1, alphaKeys1);
        GradientAlphaKey[] gradientAlphaKeyArray2 = new GradientAlphaKey[(lodiParticleSystem.ColorOverLifetime).gradientMax.alphaKeys.Length];
        for (int index = 0; index < gradientAlphaKeyArray2.Length; ++index)
        {
          (color1).gradientMax.alphaKeys[index].alpha = (lodiParticleSystem.ColorOverLifetime).gradientMax.alphaKeys[index].alpha * this.LifetimeAlpha;
          (color1).gradientMax.alphaKeys[index].time = (lodiParticleSystem.ColorOverLifetime).gradientMax.alphaKeys[index].time;
        }
        Gradient gradientMax = (color1).gradientMax;
        colorOverLifetime1 = particleSystem.colorOverLifetime;
        ParticleSystem.MinMaxGradient color4 = (colorOverLifetime1).color;
        GradientColorKey[] colorKeys2 = (color4).gradient.colorKeys;
        GradientAlphaKey[] alphaKeys2 = gradientAlphaKeyArray2;
        gradientMax.SetKeys(colorKeys2, alphaKeys2);
      }
      ParticleSystem.ColorOverLifetimeModule colorOverLifetime2 = particleSystem.colorOverLifetime;
      (colorOverLifetime2).color = color1;
      (main1).startSizeMultiplier = lodiParticleSystem.ParticleSizeMul * this.ParticleSizeMul;
      ParticleSystem.MainModule main2 = particleSystem.main;
      ParticleSystem.MinMaxCurve startLifetime = (main2).startLifetime;
      this.CullingDelay = (startLifetime).constantMax;
    }
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component component)
  {
    ParticleSystem particleSystem = component as ParticleSystem;
    if ((UnityEngine.Object) particleSystem == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component for reference values is null or is not ParticleSystem Component!");
    this.cmp = particleSystem;
    float valueForLodLevel = FLOD.GetValueForLODLevel(1f, 0.0f, (float) lodIndex, (float) lodCount);
    float num = valueForLodLevel * this.QualityLowerer;
    this.EmmissionAmount = num;
    this.OverDistanceMul = num;
    this.BurstsAmount = num;
    this.MaxParticlAmount = Mathf.Min(1f, valueForLodLevel * 1.5f);
    this.ParticleSizeMul = 1f;
    this.Name = "LOD" + (lodIndex + 2).ToString();
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
    this.EmmissionAmount = 0.0f;
    this.OverDistanceMul = 0.0f;
    this.BurstsAmount = 0.0f;
    this.MaxParticlAmount = 0.0f;
    this.ParticleSizeMul = 1.5f;
    this.LifetimeAlpha = 0.0f;
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
  }

  public void AssignSettingsAsForHidden(Component component)
  {
    FLOD.AssignDefaultHiddenParams((ILODInstance) this);
    this.MaxParticlAmount = 0.1f;
  }

  public ILODInstance GetCopy() => this.MemberwiseClone() as ILODInstance;

  public void InterpolateBetween(ILODInstance lodA, ILODInstance lodB, float transitionToB)
  {
    FLOD.DoBaseInterpolation((ILODInstance) this, lodA, lodB, transitionToB);
    LODI_ParticleSystem lodiParticleSystem1 = lodA as LODI_ParticleSystem;
    LODI_ParticleSystem lodiParticleSystem2 = lodB as LODI_ParticleSystem;
    this.EmmissionAmount = Mathf.Lerp(lodiParticleSystem1.EmmissionAmount, lodiParticleSystem2.EmmissionAmount, transitionToB);
    this.OverDistanceMul = Mathf.Lerp(lodiParticleSystem1.OverDistanceMul, lodiParticleSystem2.OverDistanceMul, transitionToB);
    this.BurstsAmount = Mathf.Lerp(lodiParticleSystem1.BurstsAmount, lodiParticleSystem2.BurstsAmount, transitionToB);
    this.MaxParticlAmount = Mathf.Lerp(lodiParticleSystem1.MaxParticlAmount, lodiParticleSystem2.MaxParticlAmount, transitionToB);
    this.LifetimeAlpha = Mathf.Lerp(lodiParticleSystem1.LifetimeAlpha, lodiParticleSystem2.LifetimeAlpha, transitionToB);
    this.ParticleSizeMul = Mathf.Lerp(lodiParticleSystem1.ParticleSizeMul, lodiParticleSystem2.ParticleSizeMul, transitionToB);
  }
}
