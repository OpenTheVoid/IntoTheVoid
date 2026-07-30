// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.LODI_Renderer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public sealed class LODI_Renderer : ILODInstance
{
  internal int index = -1;
  internal string LODName = "";
  [HideInInspector]
  public bool SetDisabled;
  [HideInInspector]
  [SerializeField]
  private int _version = 1;
  [HideInInspector]
  [SerializeField]
  private bool _Locked;
  [SerializeField]
  [HideInInspector]
  private Renderer cmp;
  [Space(4f)]
  [Tooltip("If model should cast and receive shadows (receive will be always false if renderer have it marked as false by default)")]
  public bool UseShadows = true;
  internal ShadowCastingMode ShadowsCast = ShadowCastingMode.On;
  internal bool ShadowsReceive;
  public MotionVectorGenerationMode MotionVectors = MotionVectorGenerationMode.Object;
  [Tooltip("If it is skinned mesh renderer we can switch bones weights spread quality")]
  public SkinQuality SkinnedQuality;
  public string shaderParam = "_Transparency";
  public bool ColorParameter;
  public float targetParamValue = 1f;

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

  public bool SupportingTransitions => this.DrawingVersion == 2;

  public bool DrawLowererSlider => false;

  public float QualityLowerer
  {
    get => 1f;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public string HeaderText => "Renderer LOD Settings";

  public float ToCullDelay => 0.0f;

  public bool SupportVersions => true;

  public int DrawingVersion
  {
    get => this._version;
    set => this._version = value;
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
      Debug.LogError((object) "[OPTIMIZERS] Given component is null instead of Renderer!");
    Renderer renderer = component as Renderer;
    if (!((UnityEngine.Object) renderer != (UnityEngine.Object) null))
      return;
    this.cmp = renderer;
    this.UseShadows = true;
    if (renderer.shadowCastingMode == ShadowCastingMode.Off)
      this.UseShadows = false;
    this.ShadowsCast = renderer.shadowCastingMode;
    this.ShadowsReceive = renderer.receiveShadows;
    this.MotionVectors = renderer.motionVectorGenerationMode;
    SkinnedMeshRenderer skinnedMeshRenderer = component as SkinnedMeshRenderer;
    if (!(bool) (UnityEngine.Object) skinnedMeshRenderer)
      return;
    this.SkinnedQuality = skinnedMeshRenderer.quality;
  }

  public void ApplySettingsToTheComponent(Component component, ILODInstance initialSettingsRef)
  {
    LODI_Renderer lodiRenderer = initialSettingsRef as LODI_Renderer;
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Debug.Log((object) "[OPTIMIZERS] Target component is null");
    else if (lodiRenderer == null)
    {
      Debug.Log((object) "[OPTIMIZERS] Target LOD is not Renderer LOD or is null");
    }
    else
    {
      Renderer renderer = component as Renderer;
      if (this.UseShadows)
      {
        renderer.shadowCastingMode = lodiRenderer.ShadowsCast;
        renderer.receiveShadows = lodiRenderer.ShadowsReceive;
      }
      else
      {
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
      }
      renderer.motionVectorGenerationMode = this.MotionVectors;
      if (this.DrawingVersion == 2 && renderer.materials.Length != 0)
      {
        foreach (Material material in renderer.materials)
        {
          if (material.HasProperty(this.shaderParam))
          {
            if (this.ColorParameter)
            {
              Color color = material.GetColor(this.shaderParam) with
              {
                a = this.targetParamValue
              };
              material.SetColor(this.shaderParam, color);
            }
            else
              material.SetFloat(this.shaderParam, this.targetParamValue);
          }
        }
      }
      if (QualitySettings.skinWeights != SkinWeights.OneBone && renderer is SkinnedMeshRenderer)
      {
        if (QualitySettings.skinWeights == SkinWeights.TwoBones && this.SkinnedQuality == SkinQuality.Bone4)
          this.SkinnedQuality = SkinQuality.Bone2;
        (renderer as SkinnedMeshRenderer).quality = this.SkinnedQuality;
      }
      if (this.Disable)
        renderer.enabled = false;
      else
        renderer.enabled = true;
    }
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component component)
  {
    Renderer renderer = component as Renderer;
    if ((UnityEngine.Object) renderer == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component for reference values is null or is not Renderer Component!");
    double valueForLodLevel = (double) FLOD.GetValueForLODLevel(1f, 0.0f, (float) lodIndex, (float) lodCount);
    this.UseShadows = renderer.shadowCastingMode != 0;
    if (lodIndex >= 0 && renderer.motionVectorGenerationMode != MotionVectorGenerationMode.ForceNoMotion)
      this.MotionVectors = MotionVectorGenerationMode.Camera;
    if (lodCount == 2 && renderer.motionVectorGenerationMode == MotionVectorGenerationMode.Object)
      this.MotionVectors = MotionVectorGenerationMode.Camera;
    SkinnedMeshRenderer skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
    SkinQuality skinQuality = SkinQuality.Auto;
    if ((bool) (UnityEngine.Object) skinnedMeshRenderer)
      skinQuality = skinnedMeshRenderer.quality;
    if (valueForLodLevel < 0.60000002384185791)
      this.SkinnedQuality = skinQuality == SkinQuality.Bone4 ? SkinQuality.Bone2 : SkinQuality.Auto;
    if (valueForLodLevel < 0.40000000596046448)
      this.SkinnedQuality = SkinQuality.Bone1;
    if (valueForLodLevel < 0.550000011920929)
      this.UseShadows = false;
    if (lodIndex != lodCount - 2)
      return;
    this.UseShadows = false;
    if (lodCount != 2)
      this.MotionVectors = MotionVectorGenerationMode.ForceNoMotion;
    this.SkinnedQuality = SkinQuality.Bone1;
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
    this.UseShadows = false;
    this.MotionVectors = MotionVectorGenerationMode.ForceNoMotion;
    this.SkinnedQuality = SkinQuality.Bone1;
    this.targetParamValue = 0.0f;
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
  }

  public void AssignSettingsAsForHidden(Component component)
  {
    FLOD.AssignDefaultHiddenParams((ILODInstance) this);
    this.UseShadows = false;
    this.MotionVectors = MotionVectorGenerationMode.ForceNoMotion;
    this.SkinnedQuality = SkinQuality.Bone1;
    this.targetParamValue = 0.0f;
  }

  public ILODInstance GetCopy()
  {
    LODI_Renderer copy = this.MemberwiseClone() as LODI_Renderer;
    copy.targetParamValue = this.targetParamValue;
    copy.ColorParameter = this.ColorParameter;
    copy.shaderParam = this.shaderParam;
    copy.DrawingVersion = this.DrawingVersion;
    return (ILODInstance) copy;
  }

  public void InterpolateBetween(ILODInstance a, ILODInstance b, float transitionToB)
  {
    FLOD.DoBaseInterpolation((ILODInstance) this, a, b, transitionToB);
    LODI_Renderer lodiRenderer1 = a as LODI_Renderer;
    LODI_Renderer lodiRenderer2 = b as LODI_Renderer;
    this.DrawingVersion = b.DrawingVersion;
    this.targetParamValue = Mathf.Lerp(lodiRenderer1.targetParamValue, lodiRenderer2.targetParamValue, transitionToB);
  }
}
