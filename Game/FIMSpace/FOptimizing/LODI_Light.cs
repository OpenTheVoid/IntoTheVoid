// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.LODI_Light
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public sealed class LODI_Light : ILODInstance
{
  internal int index = -1;
  internal string LODName = "";
  [HideInInspector]
  public bool SetDisabled;
  [HideInInspector]
  [SerializeField]
  private bool _Locked;
  [SerializeField]
  [HideInInspector]
  private Light cmp;
  [Space(4f)]
  [FPD_Suffix(0.0f, 1f, FPD_SuffixAttribute.SuffixMode.From0to100, "%", true)]
  [Tooltip("Percentage value of light intensity for LOD level (percentage of initial light intensity)")]
  public float IntensityMul = 1f;
  [FPD_Suffix(0.0f, 1f, FPD_SuffixAttribute.SuffixMode.From0to100, "%", true)]
  [Tooltip("Percentage value of light range for LOD level (percentage of initial light range)")]
  public float RangeMul = 1f;
  [Space(3f)]
  public LightShadows ShadowsMode = LightShadows.Soft;
  [FPD_Suffix(0.0f, 1f, FPD_SuffixAttribute.SuffixMode.From0to100, "%", true)]
  [Tooltip("Percentage value of shadows intensity for LOD level (percentage of initial shadow value)")]
  public float ShadowsStrength = 1f;
  public LODI_Light.EOptLightMode RenderMode;
  [HideInInspector]
  [Tooltip("If component should change intensity and range of light component (disable if you using flickering or something)")]
  public bool ChangeIntensity = true;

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

  public bool CustomEditor => true;

  public bool Disable
  {
    get => this.SetDisabled;
    set => this.SetDisabled = value;
  }

  public bool DrawDisableOption => true;

  public bool SupportingTransitions => true;

  public bool DrawLowererSlider => false;

  public float QualityLowerer
  {
    get => 1f;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public string HeaderText => "Light LOD Settings";

  public float ToCullDelay => 0.0f;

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
    Light light = component as Light;
    if ((UnityEngine.Object) light == (UnityEngine.Object) null)
      return;
    this.cmp = light;
    this.IntensityMul = light.intensity;
    this.RangeMul = light.range;
    this.ShadowsMode = light.shadows;
    this.ShadowsStrength = light.shadowStrength;
    this.RenderMode = (LODI_Light.EOptLightMode) light.renderMode;
  }

  public void InterpolateBetween(ILODInstance aa, ILODInstance bb, float transitionToB)
  {
    FLOD.DoBaseInterpolation((ILODInstance) this, aa, bb, transitionToB);
    LODI_Light lodiLight1 = aa as LODI_Light;
    LODI_Light lodiLight2 = bb as LODI_Light;
    this.ChangeIntensity = lodiLight1.ChangeIntensity;
    if (this.ChangeIntensity)
    {
      this.IntensityMul = Mathf.Lerp(lodiLight1.IntensityMul, lodiLight2.IntensityMul, transitionToB);
      this.RangeMul = Mathf.Lerp(lodiLight1.RangeMul, lodiLight2.RangeMul, transitionToB);
    }
    if (lodiLight2.ShadowsMode == LightShadows.None)
      lodiLight2.ShadowsStrength = 0.0f;
    this.ShadowsStrength = Mathf.Lerp(lodiLight1.ShadowsStrength, lodiLight2.ShadowsStrength, transitionToB);
    if ((double) lodiLight2.ShadowsStrength > 0.0)
    {
      if (lodiLight1.ShadowsMode == LightShadows.None && (double) transitionToB >= 1.0)
        this.RenderMode = lodiLight2.RenderMode;
      this.ShadowsMode = lodiLight2.ShadowsMode;
    }
    if (this.RenderMode == LODI_Light.EOptLightMode.Important)
    {
      if ((double) transitionToB >= 1.0)
        this.RenderMode = lodiLight2.RenderMode;
    }
    else if (lodiLight2.RenderMode == LODI_Light.EOptLightMode.Important || lodiLight2.RenderMode == LODI_Light.EOptLightMode.Auto)
      this.RenderMode = lodiLight2.RenderMode;
    if ((double) transitionToB >= 1.0)
    {
      this.ShadowsMode = lodiLight2.ShadowsMode;
      this.RenderMode = lodiLight2.RenderMode;
    }
    else
    {
      if ((double) transitionToB > 0.0)
        return;
      this.ShadowsMode = lodiLight1.ShadowsMode;
      this.RenderMode = lodiLight1.RenderMode;
    }
  }

  public void ApplySettingsToTheComponent(Component component, ILODInstance initialSettings)
  {
    LODI_Light lodiLight = initialSettings as LODI_Light;
    Light light = component as Light;
    if (lodiLight == null || (UnityEngine.Object) light == (UnityEngine.Object) null)
    {
      Debug.Log((object) "[OPTIMIZERS] Target LOD is not LightLOD or is null");
    }
    else
    {
      if (this.ChangeIntensity)
      {
        light.intensity = this.IntensityMul * lodiLight.IntensityMul;
        light.range = this.RangeMul * lodiLight.RangeMul;
      }
      light.shadowStrength = this.ShadowsStrength * lodiLight.ShadowsStrength;
      light.shadows = this.ShadowsMode;
      light.renderMode = (LightRenderMode) this.RenderMode;
      if (this.Disable)
        light.enabled = false;
      else
        light.enabled = true;
    }
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component component)
  {
    Light light = component as Light;
    if ((UnityEngine.Object) light == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component for reference values is null or is not Light Component!");
    float valueForLodLevel = FLOD.GetValueForLODLevel(1f, 0.0f, (float) (lodIndex - 2), (float) lodCount);
    if (lodIndex > 2 && lodCount > 2)
    {
      this.RangeMul = valueForLodLevel;
      this.ShadowsStrength = valueForLodLevel;
    }
    this.ShadowsMode = light.shadows;
    this.RenderMode = (LODI_Light.EOptLightMode) light.renderMode;
    if (lodCount == 2 && light.shadows == LightShadows.Soft)
      this.ShadowsMode = LightShadows.Hard;
    if (lodCount > 2 && light.shadows == LightShadows.Soft)
      this.ShadowsMode = LightShadows.Hard;
    if (light.renderMode == LightRenderMode.ForcePixel)
      this.RenderMode = LODI_Light.EOptLightMode.Auto;
    if (lodIndex > 0 && light.renderMode == LightRenderMode.ForcePixel)
      this.RenderMode = LODI_Light.EOptLightMode.Auto;
    if (lodIndex >= lodCount - 2 && lodCount > 2)
    {
      this.ShadowsMode = LightShadows.None;
      this.ShadowsStrength = 0.0f;
    }
    if (lodIndex >= 1 && lodCount == 3)
      this.RenderMode = LODI_Light.EOptLightMode.NotImportant;
    if (lodIndex >= 2)
      this.RenderMode = LODI_Light.EOptLightMode.NotImportant;
    if (this.RenderMode != LODI_Light.EOptLightMode.NotImportant)
      return;
    this.IntensityMul = 0.4f;
    this.RangeMul = 0.5f;
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
    this.IntensityMul = 0.0f;
    this.RangeMul = 0.0f;
    this.ShadowsStrength = 0.0f;
    this.ShadowsMode = LightShadows.None;
    this.RenderMode = LODI_Light.EOptLightMode.NotImportant;
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
    Light light = component as Light;
    this.ShadowsMode = light.shadows;
    this.RenderMode = (LODI_Light.EOptLightMode) light.renderMode;
  }

  public void AssignSettingsAsForHidden(Component componentnent)
  {
    FLOD.AssignDefaultHiddenParams((ILODInstance) this);
  }

  public ILODInstance GetCopy() => this.MemberwiseClone() as ILODInstance;

  public enum EOptLightMode
  {
    Auto,
    Important,
    NotImportant,
  }
}
