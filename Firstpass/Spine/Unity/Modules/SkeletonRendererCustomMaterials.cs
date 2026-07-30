// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.SkeletonRendererCustomMaterials
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules;

[ExecuteAlways]
public class SkeletonRendererCustomMaterials : MonoBehaviour
{
  public SkeletonRenderer skeletonRenderer;
  [SerializeField]
  protected List<SkeletonRendererCustomMaterials.SlotMaterialOverride> customSlotMaterials = new List<SkeletonRendererCustomMaterials.SlotMaterialOverride>();
  [SerializeField]
  protected List<SkeletonRendererCustomMaterials.AtlasMaterialOverride> customMaterialOverrides = new List<SkeletonRendererCustomMaterials.AtlasMaterialOverride>();

  private void SetCustomSlotMaterials()
  {
    if ((UnityEngine.Object) this.skeletonRenderer == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "skeletonRenderer == null");
    }
    else
    {
      for (int index = 0; index < this.customSlotMaterials.Count; ++index)
      {
        SkeletonRendererCustomMaterials.SlotMaterialOverride customSlotMaterial = this.customSlotMaterials[index];
        if (!customSlotMaterial.overrideDisabled && !string.IsNullOrEmpty(customSlotMaterial.slotName))
          this.skeletonRenderer.CustomSlotMaterials[this.skeletonRenderer.skeleton.FindSlot(customSlotMaterial.slotName)] = customSlotMaterial.material;
      }
    }
  }

  private void RemoveCustomSlotMaterials()
  {
    if ((UnityEngine.Object) this.skeletonRenderer == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "skeletonRenderer == null");
    }
    else
    {
      for (int index = 0; index < this.customSlotMaterials.Count; ++index)
      {
        SkeletonRendererCustomMaterials.SlotMaterialOverride customSlotMaterial = this.customSlotMaterials[index];
        if (!string.IsNullOrEmpty(customSlotMaterial.slotName))
        {
          Spine.Slot slot = this.skeletonRenderer.skeleton.FindSlot(customSlotMaterial.slotName);
          Material material;
          if (this.skeletonRenderer.CustomSlotMaterials.TryGetValue(slot, out material) && !((UnityEngine.Object) material != (UnityEngine.Object) customSlotMaterial.material))
            this.skeletonRenderer.CustomSlotMaterials.Remove(slot);
        }
      }
    }
  }

  private void SetCustomMaterialOverrides()
  {
    if ((UnityEngine.Object) this.skeletonRenderer == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "skeletonRenderer == null");
    }
    else
    {
      for (int index = 0; index < this.customMaterialOverrides.Count; ++index)
      {
        SkeletonRendererCustomMaterials.AtlasMaterialOverride materialOverride = this.customMaterialOverrides[index];
        if (!materialOverride.overrideDisabled)
          this.skeletonRenderer.CustomMaterialOverride[materialOverride.originalMaterial] = materialOverride.replacementMaterial;
      }
    }
  }

  private void RemoveCustomMaterialOverrides()
  {
    if ((UnityEngine.Object) this.skeletonRenderer == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "skeletonRenderer == null");
    }
    else
    {
      for (int index = 0; index < this.customMaterialOverrides.Count; ++index)
      {
        SkeletonRendererCustomMaterials.AtlasMaterialOverride materialOverride = this.customMaterialOverrides[index];
        Material material;
        if (this.skeletonRenderer.CustomMaterialOverride.TryGetValue(materialOverride.originalMaterial, out material) && !((UnityEngine.Object) material != (UnityEngine.Object) materialOverride.replacementMaterial))
          this.skeletonRenderer.CustomMaterialOverride.Remove(materialOverride.originalMaterial);
      }
    }
  }

  private void OnEnable()
  {
    if ((UnityEngine.Object) this.skeletonRenderer == (UnityEngine.Object) null)
      this.skeletonRenderer = this.GetComponent<SkeletonRenderer>();
    if ((UnityEngine.Object) this.skeletonRenderer == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "skeletonRenderer == null");
    }
    else
    {
      this.skeletonRenderer.Initialize(false);
      this.SetCustomMaterialOverrides();
      this.SetCustomSlotMaterials();
    }
  }

  private void OnDisable()
  {
    if ((UnityEngine.Object) this.skeletonRenderer == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "skeletonRenderer == null");
    }
    else
    {
      this.RemoveCustomMaterialOverrides();
      this.RemoveCustomSlotMaterials();
    }
  }

  [Serializable]
  public struct SlotMaterialOverride : 
    IEquatable<SkeletonRendererCustomMaterials.SlotMaterialOverride>
  {
    public bool overrideDisabled;
    [SpineSlot("", "", false, true, false)]
    public string slotName;
    public Material material;

    public bool Equals(
      SkeletonRendererCustomMaterials.SlotMaterialOverride other)
    {
      return this.overrideDisabled == other.overrideDisabled && this.slotName == other.slotName && (UnityEngine.Object) this.material == (UnityEngine.Object) other.material;
    }
  }

  [Serializable]
  public struct AtlasMaterialOverride : 
    IEquatable<SkeletonRendererCustomMaterials.AtlasMaterialOverride>
  {
    public bool overrideDisabled;
    public Material originalMaterial;
    public Material replacementMaterial;

    public bool Equals(
      SkeletonRendererCustomMaterials.AtlasMaterialOverride other)
    {
      return this.overrideDisabled == other.overrideDisabled && (UnityEngine.Object) this.originalMaterial == (UnityEngine.Object) other.originalMaterial && (UnityEngine.Object) this.replacementMaterial == (UnityEngine.Object) other.replacementMaterial;
    }
  }
}
