// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.AttachmentTools.AttachmentRegionExtensions
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules.AttachmentTools;

public static class AttachmentRegionExtensions
{
  public static AtlasRegion GetRegion(this Attachment attachment)
  {
    return attachment is IHasRendererObject hasRendererObject ? hasRendererObject.RendererObject as AtlasRegion : (AtlasRegion) null;
  }

  public static AtlasRegion GetRegion(this RegionAttachment regionAttachment)
  {
    return regionAttachment.RendererObject as AtlasRegion;
  }

  public static AtlasRegion GetRegion(this MeshAttachment meshAttachment)
  {
    return meshAttachment.RendererObject as AtlasRegion;
  }

  public static void SetRegion(this Attachment attachment, AtlasRegion region, bool updateOffset = true)
  {
    if (attachment is RegionAttachment attachment1)
      AttachmentRegionExtensions.SetRegion(attachment1, region, updateOffset);
    if (!(attachment is MeshAttachment attachment2))
      return;
    AttachmentRegionExtensions.SetRegion(attachment2, region, updateOffset);
  }

  public static void SetRegion(
    this RegionAttachment attachment,
    AtlasRegion region,
    bool updateOffset = true)
  {
    attachment.RendererObject = region != null ? (object) region : throw new ArgumentNullException(nameof (region));
    attachment.SetUVs(region.u, region.v, region.u2, region.v2, region.rotate);
    attachment.regionOffsetX = region.offsetX;
    attachment.regionOffsetY = region.offsetY;
    attachment.regionWidth = (float) region.width;
    attachment.regionHeight = (float) region.height;
    attachment.regionOriginalWidth = (float) region.originalWidth;
    attachment.regionOriginalHeight = (float) region.originalHeight;
    if (!updateOffset)
      return;
    attachment.UpdateOffset();
  }

  public static void SetRegion(this MeshAttachment attachment, AtlasRegion region, bool updateUVs = true)
  {
    attachment.RendererObject = region != null ? (object) region : throw new ArgumentNullException(nameof (region));
    attachment.RegionU = region.u;
    attachment.RegionV = region.v;
    attachment.RegionU2 = region.u2;
    attachment.RegionV2 = region.v2;
    attachment.RegionRotate = region.rotate;
    attachment.regionOffsetX = region.offsetX;
    attachment.regionOffsetY = region.offsetY;
    attachment.regionWidth = (float) region.width;
    attachment.regionHeight = (float) region.height;
    attachment.regionOriginalWidth = (float) region.originalWidth;
    attachment.regionOriginalHeight = (float) region.originalHeight;
    if (!updateUVs)
      return;
    attachment.UpdateUVs();
  }

  public static RegionAttachment ToRegionAttachment(
    this Sprite sprite,
    Material material,
    float rotation = 0.0f)
  {
    return sprite.ToRegionAttachment(material.ToSpineAtlasPage(), rotation);
  }

  public static RegionAttachment ToRegionAttachment(
    this Sprite sprite,
    AtlasPage page,
    float rotation = 0.0f)
  {
    if ((UnityEngine.Object) sprite == (UnityEngine.Object) null)
      throw new ArgumentNullException(nameof (sprite));
    AtlasRegion region = page != null ? sprite.ToAtlasRegion(page) : throw new ArgumentNullException(nameof (page));
    float num = 1f / sprite.pixelsPerUnit;
    string name = sprite.name;
    double scale = (double) num;
    double rotation1 = (double) rotation;
    return region.ToRegionAttachment(name, (float) scale, (float) rotation1);
  }

  public static RegionAttachment ToRegionAttachmentPMAClone(
    this Sprite sprite,
    Shader shader,
    TextureFormat textureFormat = TextureFormat.RGBA32,
    bool mipmaps = false,
    Material materialPropertySource = null,
    float rotation = 0.0f)
  {
    if ((UnityEngine.Object) sprite == (UnityEngine.Object) null)
      throw new ArgumentNullException(nameof (sprite));
    if ((UnityEngine.Object) shader == (UnityEngine.Object) null)
      throw new ArgumentNullException(nameof (shader));
    AtlasRegion atlasRegionPmaClone = sprite.ToAtlasRegionPMAClone(shader, textureFormat, mipmaps, materialPropertySource);
    float num = 1f / sprite.pixelsPerUnit;
    string name = sprite.name;
    double scale = (double) num;
    double rotation1 = (double) rotation;
    return atlasRegionPmaClone.ToRegionAttachment(name, (float) scale, (float) rotation1);
  }

  public static RegionAttachment ToRegionAttachmentPMAClone(
    this Sprite sprite,
    Material materialPropertySource,
    TextureFormat textureFormat = TextureFormat.RGBA32,
    bool mipmaps = false,
    float rotation = 0.0f)
  {
    return sprite.ToRegionAttachmentPMAClone(materialPropertySource.shader, textureFormat, mipmaps, materialPropertySource, rotation);
  }

  public static RegionAttachment ToRegionAttachment(
    this AtlasRegion region,
    string attachmentName,
    float scale = 0.01f,
    float rotation = 0.0f)
  {
    if (string.IsNullOrEmpty(attachmentName))
      throw new ArgumentException("attachmentName can't be null or empty.", nameof (attachmentName));
    if (region == null)
      throw new ArgumentNullException(nameof (region));
    RegionAttachment attachment = new RegionAttachment(attachmentName);
    attachment.RendererObject = (object) region;
    attachment.SetUVs(region.u, region.v, region.u2, region.v2, region.rotate);
    attachment.regionOffsetX = region.offsetX;
    attachment.regionOffsetY = region.offsetY;
    attachment.regionWidth = (float) region.width;
    attachment.regionHeight = (float) region.height;
    attachment.regionOriginalWidth = (float) region.originalWidth;
    attachment.regionOriginalHeight = (float) region.originalHeight;
    attachment.Path = region.name;
    attachment.scaleX = 1f;
    attachment.scaleY = 1f;
    attachment.rotation = rotation;
    attachment.r = 1f;
    attachment.g = 1f;
    attachment.b = 1f;
    attachment.a = 1f;
    attachment.width = attachment.regionOriginalWidth * scale;
    attachment.height = attachment.regionOriginalHeight * scale;
    attachment.SetColor(Color.white);
    attachment.UpdateOffset();
    return attachment;
  }

  public static void SetScale(this RegionAttachment regionAttachment, Vector2 scale)
  {
    regionAttachment.scaleX = scale.x;
    regionAttachment.scaleY = scale.y;
  }

  public static void SetScale(this RegionAttachment regionAttachment, float x, float y)
  {
    regionAttachment.scaleX = x;
    regionAttachment.scaleY = y;
  }

  public static void SetPositionOffset(this RegionAttachment regionAttachment, Vector2 offset)
  {
    regionAttachment.x = offset.x;
    regionAttachment.y = offset.y;
  }

  public static void SetPositionOffset(this RegionAttachment regionAttachment, float x, float y)
  {
    regionAttachment.x = x;
    regionAttachment.y = y;
  }

  public static void SetRotation(this RegionAttachment regionAttachment, float rotation)
  {
    regionAttachment.rotation = rotation;
  }
}
