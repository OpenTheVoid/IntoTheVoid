// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.SlotBlendModes
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules;

[DisallowMultipleComponent]
public class SlotBlendModes : MonoBehaviour
{
  private static Dictionary<SlotBlendModes.MaterialTexturePair, SlotBlendModes.MaterialWithRefcount> materialTable;
  public Material multiplyMaterialSource;
  public Material screenMaterialSource;
  private Texture2D texture;
  private SlotBlendModes.SlotMaterialTextureTuple[] slotsWithCustomMaterial = new SlotBlendModes.SlotMaterialTextureTuple[0];

  internal static Dictionary<SlotBlendModes.MaterialTexturePair, SlotBlendModes.MaterialWithRefcount> MaterialTable
  {
    get
    {
      if (SlotBlendModes.materialTable == null)
        SlotBlendModes.materialTable = new Dictionary<SlotBlendModes.MaterialTexturePair, SlotBlendModes.MaterialWithRefcount>();
      return SlotBlendModes.materialTable;
    }
  }

  internal static Material GetOrAddMaterialFor(Material materialSource, Texture2D texture)
  {
    if ((Object) materialSource == (Object) null || (Object) texture == (Object) null)
      return (Material) null;
    Dictionary<SlotBlendModes.MaterialTexturePair, SlotBlendModes.MaterialWithRefcount> materialTable = SlotBlendModes.MaterialTable;
    SlotBlendModes.MaterialTexturePair key = new SlotBlendModes.MaterialTexturePair()
    {
      material = materialSource,
      texture2D = texture
    };
    SlotBlendModes.MaterialWithRefcount materialWithRefcount;
    if (!materialTable.TryGetValue(key, out materialWithRefcount))
    {
      materialWithRefcount = new SlotBlendModes.MaterialWithRefcount(new Material(materialSource));
      Material materialClone = materialWithRefcount.materialClone;
      materialClone.name = $"(Clone){texture.name}-{materialSource.name}";
      materialClone.mainTexture = (Texture) texture;
      materialTable[key] = materialWithRefcount;
    }
    else
      ++materialWithRefcount.refcount;
    return materialWithRefcount.materialClone;
  }

  internal static SlotBlendModes.MaterialWithRefcount GetExistingMaterialFor(
    Material materialSource,
    Texture2D texture)
  {
    if ((Object) materialSource == (Object) null || (Object) texture == (Object) null)
      return (SlotBlendModes.MaterialWithRefcount) null;
    SlotBlendModes.MaterialWithRefcount materialWithRefcount;
    return !SlotBlendModes.MaterialTable.TryGetValue(new SlotBlendModes.MaterialTexturePair()
    {
      material = materialSource,
      texture2D = texture
    }, out materialWithRefcount) ? (SlotBlendModes.MaterialWithRefcount) null : materialWithRefcount;
  }

  internal static void RemoveMaterialFromTable(Material materialSource, Texture2D texture)
  {
    SlotBlendModes.MaterialTable.Remove(new SlotBlendModes.MaterialTexturePair()
    {
      material = materialSource,
      texture2D = texture
    });
  }

  public bool Applied { get; private set; }

  private void Start()
  {
    if (this.Applied)
      return;
    this.Apply();
  }

  private void OnDestroy()
  {
    if (!this.Applied)
      return;
    this.Remove();
  }

  public void Apply()
  {
    this.GetTexture();
    if ((Object) this.texture == (Object) null)
      return;
    SkeletonRenderer component = this.GetComponent<SkeletonRenderer>();
    if ((Object) component == (Object) null)
      return;
    Dictionary<Spine.Slot, Material> customSlotMaterials = component.CustomSlotMaterials;
    int length = 0;
    foreach (Spine.Slot slot in component.Skeleton.Slots)
    {
      switch (slot.data.blendMode)
      {
        case BlendMode.Multiply:
          if ((Object) this.multiplyMaterialSource != (Object) null)
          {
            customSlotMaterials[slot] = SlotBlendModes.GetOrAddMaterialFor(this.multiplyMaterialSource, this.texture);
            ++length;
            continue;
          }
          continue;
        case BlendMode.Screen:
          if ((Object) this.screenMaterialSource != (Object) null)
          {
            customSlotMaterials[slot] = SlotBlendModes.GetOrAddMaterialFor(this.screenMaterialSource, this.texture);
            ++length;
            continue;
          }
          continue;
        default:
          continue;
      }
    }
    this.slotsWithCustomMaterial = new SlotBlendModes.SlotMaterialTextureTuple[length];
    int num = 0;
    foreach (Spine.Slot slot in component.Skeleton.Slots)
    {
      switch (slot.data.blendMode)
      {
        case BlendMode.Multiply:
          if ((Object) this.multiplyMaterialSource != (Object) null)
          {
            this.slotsWithCustomMaterial[num++] = new SlotBlendModes.SlotMaterialTextureTuple(slot, this.multiplyMaterialSource, this.texture);
            continue;
          }
          continue;
        case BlendMode.Screen:
          if ((Object) this.screenMaterialSource != (Object) null)
          {
            this.slotsWithCustomMaterial[num++] = new SlotBlendModes.SlotMaterialTextureTuple(slot, this.screenMaterialSource, this.texture);
            continue;
          }
          continue;
        default:
          continue;
      }
    }
    this.Applied = true;
    component.LateUpdate();
  }

  public void Remove()
  {
    this.GetTexture();
    if ((Object) this.texture == (Object) null)
      return;
    SkeletonRenderer component = this.GetComponent<SkeletonRenderer>();
    if ((Object) component == (Object) null)
      return;
    Dictionary<Spine.Slot, Material> customSlotMaterials = component.CustomSlotMaterials;
    foreach (SlotBlendModes.SlotMaterialTextureTuple materialTextureTuple in this.slotsWithCustomMaterial)
    {
      Spine.Slot slot = materialTextureTuple.slot;
      Material material1 = materialTextureTuple.material;
      Texture2D texture2D = materialTextureTuple.texture2D;
      SlotBlendModes.MaterialWithRefcount existingMaterialFor = SlotBlendModes.GetExistingMaterialFor(material1, texture2D);
      if (--existingMaterialFor.refcount == 0)
        SlotBlendModes.RemoveMaterialFromTable(material1, texture2D);
      Material material2;
      if (customSlotMaterials.TryGetValue(slot, out material2))
      {
        Material materialClone = existingMaterialFor == null ? (Material) null : existingMaterialFor.materialClone;
        if (material2 == materialClone)
          customSlotMaterials.Remove(slot);
      }
    }
    this.slotsWithCustomMaterial = (SlotBlendModes.SlotMaterialTextureTuple[]) null;
    this.Applied = false;
    if (!component.valid)
      return;
    component.LateUpdate();
  }

  public void GetTexture()
  {
    if (!((Object) this.texture == (Object) null))
      return;
    SkeletonRenderer component = this.GetComponent<SkeletonRenderer>();
    if ((Object) component == (Object) null)
      return;
    SkeletonDataAsset skeletonDataAsset = component.skeletonDataAsset;
    if ((Object) skeletonDataAsset == (Object) null)
      return;
    AtlasAssetBase atlasAsset = skeletonDataAsset.atlasAssets[0];
    if ((Object) atlasAsset == (Object) null)
      return;
    Material primaryMaterial = atlasAsset.PrimaryMaterial;
    if ((Object) primaryMaterial == (Object) null)
      return;
    this.texture = primaryMaterial.mainTexture as Texture2D;
  }

  public struct MaterialTexturePair
  {
    public Texture2D texture2D;
    public Material material;
  }

  internal class MaterialWithRefcount
  {
    public Material materialClone;
    public int refcount = 1;

    public MaterialWithRefcount(Material mat) => this.materialClone = mat;
  }

  internal struct SlotMaterialTextureTuple(Spine.Slot slot, Material material, Texture2D texture)
  {
    public Spine.Slot slot = slot;
    public Texture2D texture2D = texture;
    public Material material = material;
  }
}
