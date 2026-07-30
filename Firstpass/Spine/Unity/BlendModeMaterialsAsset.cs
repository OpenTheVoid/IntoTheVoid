// Decompiled with JetBrains decompiler
// Type: Spine.Unity.BlendModeMaterialsAsset
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

[CreateAssetMenu(menuName = "Spine/SkeletonData Modifiers/Blend Mode Materials", order = 200)]
public class BlendModeMaterialsAsset : SkeletonDataModifierAsset
{
  public Material multiplyMaterialTemplate;
  public Material screenMaterialTemplate;
  public Material additiveMaterialTemplate;
  public bool applyAdditiveMaterial;

  public override void Apply(SkeletonData skeletonData)
  {
    BlendModeMaterialsAsset.ApplyMaterials(skeletonData, this.multiplyMaterialTemplate, this.screenMaterialTemplate, this.additiveMaterialTemplate, this.applyAdditiveMaterial);
  }

  public static void ApplyMaterials(
    SkeletonData skeletonData,
    Material multiplyTemplate,
    Material screenTemplate,
    Material additiveTemplate,
    bool includeAdditiveSlots)
  {
    if (skeletonData == null)
      throw new ArgumentNullException(nameof (skeletonData));
    using (BlendModeMaterialsAsset.AtlasMaterialCache atlasMaterialCache = new BlendModeMaterialsAsset.AtlasMaterialCache())
    {
      List<Attachment> attachments = new List<Attachment>();
      SlotData[] items = skeletonData.Slots.Items;
      int slotIndex = 0;
      for (int count = skeletonData.Slots.Count; slotIndex < count; ++slotIndex)
      {
        SlotData slotData = items[slotIndex];
        if (slotData.blendMode != BlendMode.Normal && (includeAdditiveSlots || slotData.blendMode != BlendMode.Additive))
        {
          attachments.Clear();
          foreach (Skin skin in skeletonData.Skins)
            skin.FindAttachmentsForSlot(slotIndex, attachments);
          Material materialTemplate = (Material) null;
          switch (slotData.blendMode)
          {
            case BlendMode.Additive:
              materialTemplate = additiveTemplate;
              break;
            case BlendMode.Multiply:
              materialTemplate = multiplyTemplate;
              break;
            case BlendMode.Screen:
              materialTemplate = screenTemplate;
              break;
          }
          if (!((UnityEngine.Object) materialTemplate == (UnityEngine.Object) null))
          {
            foreach (Attachment attachment in attachments)
            {
              if (attachment is IHasRendererObject hasRendererObject)
                hasRendererObject.RendererObject = (object) atlasMaterialCache.CloneAtlasRegionWithMaterial((AtlasRegion) hasRendererObject.RendererObject, materialTemplate);
            }
          }
        }
      }
    }
  }

  private class AtlasMaterialCache : IDisposable
  {
    private readonly Dictionary<KeyValuePair<AtlasPage, Material>, AtlasPage> cache = new Dictionary<KeyValuePair<AtlasPage, Material>, AtlasPage>();

    public AtlasRegion CloneAtlasRegionWithMaterial(
      AtlasRegion originalRegion,
      Material materialTemplate)
    {
      AtlasRegion atlasRegion = originalRegion.Clone();
      atlasRegion.page = this.GetAtlasPageWithMaterial(originalRegion.page, materialTemplate);
      return atlasRegion;
    }

    private AtlasPage GetAtlasPageWithMaterial(AtlasPage originalPage, Material materialTemplate)
    {
      if (originalPage == null)
        throw new ArgumentNullException(nameof (originalPage));
      AtlasPage pageWithMaterial = (AtlasPage) null;
      KeyValuePair<AtlasPage, Material> key = new KeyValuePair<AtlasPage, Material>(originalPage, materialTemplate);
      this.cache.TryGetValue(key, out pageWithMaterial);
      if (pageWithMaterial == null)
      {
        pageWithMaterial = originalPage.Clone();
        Material rendererObject = originalPage.rendererObject as Material;
        AtlasPage atlasPage = pageWithMaterial;
        Material material = new Material(materialTemplate);
        material.name = $"{rendererObject.name} {materialTemplate.name}";
        material.mainTexture = rendererObject.mainTexture;
        atlasPage.rendererObject = (object) material;
        this.cache.Add(key, pageWithMaterial);
      }
      return pageWithMaterial;
    }

    public void Dispose() => this.cache.Clear();
  }
}
