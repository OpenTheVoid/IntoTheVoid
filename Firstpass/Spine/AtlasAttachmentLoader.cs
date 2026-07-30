// Decompiled with JetBrains decompiler
// Type: Spine.AtlasAttachmentLoader
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class AtlasAttachmentLoader : AttachmentLoader
{
  private Atlas[] atlasArray;

  public AtlasAttachmentLoader(params Atlas[] atlasArray)
  {
    this.atlasArray = atlasArray != null ? atlasArray : throw new ArgumentNullException("atlas array cannot be null.");
  }

  public RegionAttachment NewRegionAttachment(Skin skin, string name, string path)
  {
    AtlasRegion region = this.FindRegion(path);
    if (region == null)
      throw new ArgumentException($"Region not found in atlas: {path} (region attachment: {name})");
    RegionAttachment regionAttachment = new RegionAttachment(name);
    regionAttachment.RendererObject = (object) region;
    regionAttachment.SetUVs(region.u, region.v, region.u2, region.v2, region.rotate);
    regionAttachment.regionOffsetX = region.offsetX;
    regionAttachment.regionOffsetY = region.offsetY;
    regionAttachment.regionWidth = (float) region.width;
    regionAttachment.regionHeight = (float) region.height;
    regionAttachment.regionOriginalWidth = (float) region.originalWidth;
    regionAttachment.regionOriginalHeight = (float) region.originalHeight;
    return regionAttachment;
  }

  public MeshAttachment NewMeshAttachment(Skin skin, string name, string path)
  {
    AtlasRegion region = this.FindRegion(path);
    if (region == null)
      throw new ArgumentException($"Region not found in atlas: {path} (region attachment: {name})");
    return new MeshAttachment(name)
    {
      RendererObject = (object) region,
      RegionU = region.u,
      RegionV = region.v,
      RegionU2 = region.u2,
      RegionV2 = region.v2,
      RegionRotate = region.rotate,
      regionOffsetX = region.offsetX,
      regionOffsetY = region.offsetY,
      regionWidth = (float) region.width,
      regionHeight = (float) region.height,
      regionOriginalWidth = (float) region.originalWidth,
      regionOriginalHeight = (float) region.originalHeight
    };
  }

  public BoundingBoxAttachment NewBoundingBoxAttachment(Skin skin, string name)
  {
    return new BoundingBoxAttachment(name);
  }

  public PathAttachment NewPathAttachment(Skin skin, string name) => new PathAttachment(name);

  public PointAttachment NewPointAttachment(Skin skin, string name) => new PointAttachment(name);

  public ClippingAttachment NewClippingAttachment(Skin skin, string name)
  {
    return new ClippingAttachment(name);
  }

  public AtlasRegion FindRegion(string name)
  {
    for (int index = 0; index < this.atlasArray.Length; ++index)
    {
      AtlasRegion region = this.atlasArray[index].FindRegion(name);
      if (region != null)
        return region;
    }
    return (AtlasRegion) null;
  }
}
