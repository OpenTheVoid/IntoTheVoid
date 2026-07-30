// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.AtlasRegionAttacher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Spine.Unity.Modules.AttachmentTools;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules;

public class AtlasRegionAttacher : MonoBehaviour
{
  [SerializeField]
  protected SpineAtlasAsset atlasAsset;
  [SerializeField]
  protected bool inheritProperties = true;
  [SerializeField]
  protected List<AtlasRegionAttacher.SlotRegionPair> attachments = new List<AtlasRegionAttacher.SlotRegionPair>();
  private Atlas atlas;

  private void Awake()
  {
    SkeletonRenderer component = this.GetComponent<SkeletonRenderer>();
    component.OnRebuild += new SkeletonRenderer.SkeletonRendererDelegate(this.Apply);
    if (!component.valid)
      return;
    this.Apply(component);
  }

  private void Start()
  {
  }

  private void Apply(SkeletonRenderer skeletonRenderer)
  {
    if (!this.enabled)
      return;
    this.atlas = this.atlasAsset.GetAtlas();
    if (this.atlas == null)
      return;
    float scale = skeletonRenderer.skeletonDataAsset.scale;
    foreach (AtlasRegionAttacher.SlotRegionPair attachment1 in this.attachments)
    {
      Spine.Slot slot = skeletonRenderer.Skeleton.FindSlot(attachment1.slot);
      Attachment attachment2 = slot.Attachment;
      AtlasRegion region = this.atlas.FindRegion(attachment1.region);
      if (region == null)
        slot.Attachment = (Attachment) null;
      else if (this.inheritProperties && attachment2 != null)
      {
        slot.Attachment = attachment2.GetRemappedClone(region, useOriginalRegionSize: true, scale: scale);
      }
      else
      {
        RegionAttachment regionAttachment = region.ToRegionAttachment(region.name, scale);
        slot.Attachment = (Attachment) regionAttachment;
      }
    }
  }

  [Serializable]
  public class SlotRegionPair
  {
    [SpineSlot("", "", false, true, false)]
    public string slot;
    [SpineAtlasRegion("")]
    public string region;
  }
}
