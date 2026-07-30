// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.LODI_UnityLOD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public sealed class LODI_UnityLOD : ILODInstance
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
  private LODGroup cmp;
  [Tooltip("Which LOD level from LOD Group should be applied on this Optimizer LOD Level")]
  public int UnityLODLevel;
  public string shaderParam = "_Transparency";
  public bool ColorParameter;
  public float shaderVisibleValue = 1f;
  public float shaderInvisibleValue;
  public float crossfadeHelper;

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

  public string HeaderText => "Unity LODGroup Settings";

  public float ToCullDelay => 0.0f;

  public bool SupportVersions => true;

  public int DrawingVersion
  {
    get => this._version;
    set => this._version = value;
  }

  public Texture Icon => (Texture) null;

  public Component TargetComponent => (Component) this.cmp;

  public bool LockSettings
  {
    get => this._Locked;
    set => this._Locked = value;
  }

  public void SetSameValuesAsComponent(Component component)
  {
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component is null instead of Unity LODGroup!");
    else
      this.cmp = component as LODGroup;
    this.UnityLODLevel = 0;
  }

  public void ApplySettingsToTheComponent(Component component, ILODInstance initialSettingsRef)
  {
    LODI_UnityLOD lodiUnityLod = initialSettingsRef as LODI_UnityLOD;
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Debug.Log((object) "[OPTIMIZERS] Target component is null");
    else if (lodiUnityLod == null)
    {
      Debug.Log((object) "[OPTIMIZERS] Target LOD is not UnityLODGroup or is null");
    }
    else
    {
      LODGroup lodGroup = component as LODGroup;
      LOD[] loDs = lodGroup.GetLODs();
      lodGroup.enabled = false;
      if (this.Disable)
      {
        for (int index1 = 0; index1 < loDs.Length; ++index1)
        {
          for (int index2 = 0; index2 < loDs[index1].renderers.Length; ++index2)
          {
            if ((UnityEngine.Object) loDs[index1].renderers[index2] != (UnityEngine.Object) null)
              loDs[index1].renderers[index2].enabled = false;
          }
        }
      }
      else
      {
        if ((double) this.crossfadeHelper > 0.0 && (double) this.crossfadeHelper < 1.0)
          return;
        if ((double) this.crossfadeHelper <= 0.0)
        {
          for (int index3 = 0; index3 < loDs.Length; ++index3)
          {
            if (index3 != this.UnityLODLevel)
            {
              for (int index4 = 0; index4 < loDs[index3].renderers.Length; ++index4)
              {
                if ((UnityEngine.Object) loDs[index3].renderers[index4] != (UnityEngine.Object) null)
                  loDs[index3].renderers[index4].enabled = false;
              }
            }
          }
        }
        if (this.UnityLODLevel >= loDs.Length)
          return;
        for (int index = 0; index < loDs[this.UnityLODLevel].renderers.Length; ++index)
        {
          if ((UnityEngine.Object) loDs[this.UnityLODLevel].renderers[index] != (UnityEngine.Object) null)
            loDs[this.UnityLODLevel].renderers[index].enabled = true;
        }
      }
    }
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component component)
  {
    LODGroup lodGroup = component as LODGroup;
    if ((UnityEngine.Object) lodGroup == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component for reference values is null or is not LODGroup Component!");
    this.UnityLODLevel = lodIndex + 1;
    if (this.UnityLODLevel > lodGroup.lodCount - 1)
      this.UnityLODLevel = lodGroup.lodCount - 1;
    this.cmp = lodGroup;
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
    LODGroup lodGroup = component as LODGroup;
    if (!((UnityEngine.Object) lodGroup != (UnityEngine.Object) null))
      return;
    this.cmp = lodGroup;
    this.UnityLODLevel = lodGroup.lodCount;
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
    this.UnityLODLevel = 0;
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    this.cmp = component as LODGroup;
  }

  public void AssignSettingsAsForHidden(Component component)
  {
    FLOD.AssignDefaultHiddenParams((ILODInstance) this);
    LODGroup lodGroup = component as LODGroup;
    if (!((UnityEngine.Object) lodGroup != (UnityEngine.Object) null))
      return;
    this.UnityLODLevel = lodGroup.lodCount;
    this.cmp = lodGroup;
  }

  public ILODInstance GetCopy()
  {
    LODI_UnityLOD copy = this.MemberwiseClone() as LODI_UnityLOD;
    copy.cmp = this.cmp;
    copy.UnityLODLevel = this.UnityLODLevel;
    copy.shaderVisibleValue = this.shaderVisibleValue;
    copy.shaderInvisibleValue = this.shaderInvisibleValue;
    copy.ColorParameter = this.ColorParameter;
    copy.shaderParam = this.shaderParam;
    copy.DrawingVersion = this.DrawingVersion;
    return (ILODInstance) copy;
  }

  public void InterpolateBetween(ILODInstance a, ILODInstance b, float transitionToB)
  {
    FLOD.DoBaseInterpolation((ILODInstance) this, a, b, transitionToB);
    LODI_UnityLOD pre = a as LODI_UnityLOD;
    LODI_UnityLOD next = b as LODI_UnityLOD;
    this.DrawingVersion = b.DrawingVersion;
    this.crossfadeHelper = transitionToB;
    pre.crossfadeHelper = 1f - transitionToB;
    next.crossfadeHelper = 1f - transitionToB;
    LODI_UnityLOD.ApplyCrossfade(pre, next, transitionToB);
  }

  private static void ApplyCrossfade(LODI_UnityLOD pre, LODI_UnityLOD next, float toNew)
  {
    if (pre.UnityLODLevel != next.UnityLODLevel && (UnityEngine.Object) pre.cmp != (UnityEngine.Object) null && pre.UnityLODLevel < pre.cmp.lodCount)
    {
      foreach (Renderer renderer in pre.cmp.GetLODs()[pre.UnityLODLevel].renderers)
      {
        if ((double) toNew < 1.0)
          renderer.enabled = true;
        if (renderer.materials.Length != 0)
        {
          foreach (Material material in renderer.materials)
          {
            if (material.HasProperty(pre.shaderParam))
            {
              if (pre.ColorParameter)
              {
                Color color = material.GetColor(pre.shaderParam) with
                {
                  a = pre.GetFadeMaterialValueToVisible(1f - toNew)
                };
                material.SetColor(pre.shaderParam, color);
              }
              else
                material.SetFloat(pre.shaderParam, pre.GetFadeMaterialValueToVisible(1f - toNew));
            }
          }
        }
      }
    }
    if (!((UnityEngine.Object) next.cmp != (UnityEngine.Object) null) || next.UnityLODLevel >= next.cmp.lodCount)
      return;
    foreach (Renderer renderer in next.cmp.GetLODs()[next.UnityLODLevel].renderers)
    {
      renderer.enabled = true;
      if (renderer.materials.Length != 0)
      {
        foreach (Material material in renderer.materials)
        {
          if (material.HasProperty(next.shaderParam))
          {
            if (next.ColorParameter)
            {
              Color color = material.GetColor(next.shaderParam) with
              {
                a = next.GetFadeMaterialValueToVisible(toNew)
              };
              material.SetColor(next.shaderParam, color);
            }
            else
              material.SetFloat(next.shaderParam, next.GetFadeMaterialValueToVisible(toNew));
          }
        }
      }
    }
  }

  private float GetFadeMaterialValueToVisible(float progress)
  {
    return Mathf.LerpUnclamped(this.shaderInvisibleValue, this.shaderVisibleValue, progress);
  }
}
