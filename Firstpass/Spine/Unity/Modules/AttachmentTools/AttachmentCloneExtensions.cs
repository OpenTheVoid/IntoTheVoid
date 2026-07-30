// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.AttachmentTools.AttachmentCloneExtensions
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules.AttachmentTools;

public static class AttachmentCloneExtensions
{
  public static Attachment GetClone(this Attachment o, bool cloneMeshesAsLinked)
  {
    switch (o)
    {
      case RegionAttachment o1:
        return (Attachment) o1.GetClone();
      case MeshAttachment o2:
        return !cloneMeshesAsLinked ? (Attachment) o2.GetClone() : (Attachment) o2.GetLinkedClone();
      case BoundingBoxAttachment o3:
        return (Attachment) o3.GetClone();
      case PathAttachment o4:
        return (Attachment) o4.GetClone();
      case PointAttachment o5:
        return (Attachment) o5.GetClone();
      case ClippingAttachment o6:
        return (Attachment) o6.GetClone();
      default:
        return (Attachment) null;
    }
  }

  public static RegionAttachment GetClone(this RegionAttachment o)
  {
    return new RegionAttachment(o.Name)
    {
      x = o.x,
      y = o.y,
      rotation = o.rotation,
      scaleX = o.scaleX,
      scaleY = o.scaleY,
      width = o.width,
      height = o.height,
      r = o.r,
      g = o.g,
      b = o.b,
      a = o.a,
      Path = o.Path,
      RendererObject = o.RendererObject,
      regionOffsetX = o.regionOffsetX,
      regionOffsetY = o.regionOffsetY,
      regionWidth = o.regionWidth,
      regionHeight = o.regionHeight,
      regionOriginalWidth = o.regionOriginalWidth,
      regionOriginalHeight = o.regionOriginalHeight,
      uvs = o.uvs.Clone() as float[],
      offset = o.offset.Clone() as float[]
    };
  }

  public static ClippingAttachment GetClone(this ClippingAttachment o)
  {
    ClippingAttachment dest = new ClippingAttachment(o.Name)
    {
      endSlot = o.endSlot
    };
    AttachmentCloneExtensions.CloneVertexAttachment((VertexAttachment) o, (VertexAttachment) dest);
    return dest;
  }

  public static PointAttachment GetClone(this PointAttachment o)
  {
    return new PointAttachment(o.Name)
    {
      rotation = o.rotation,
      x = o.x,
      y = o.y
    };
  }

  public static BoundingBoxAttachment GetClone(this BoundingBoxAttachment o)
  {
    BoundingBoxAttachment dest = new BoundingBoxAttachment(o.Name);
    AttachmentCloneExtensions.CloneVertexAttachment((VertexAttachment) o, (VertexAttachment) dest);
    return dest;
  }

  public static MeshAttachment GetLinkedClone(this MeshAttachment o, bool inheritDeform = true)
  {
    return o.GetLinkedMesh(o.Name, o.RendererObject as AtlasRegion, inheritDeform, true);
  }

  public static MeshAttachment GetClone(this MeshAttachment o)
  {
    MeshAttachment dest = new MeshAttachment(o.Name)
    {
      r = o.r,
      g = o.g,
      b = o.b,
      a = o.a,
      inheritDeform = o.inheritDeform,
      Path = o.Path,
      RendererObject = o.RendererObject,
      regionOffsetX = o.regionOffsetX,
      regionOffsetY = o.regionOffsetY,
      regionWidth = o.regionWidth,
      regionHeight = o.regionHeight,
      regionOriginalWidth = o.regionOriginalWidth,
      regionOriginalHeight = o.regionOriginalHeight,
      RegionU = o.RegionU,
      RegionV = o.RegionV,
      RegionU2 = o.RegionU2,
      RegionV2 = o.RegionV2,
      RegionRotate = o.RegionRotate,
      uvs = o.uvs.Clone() as float[]
    };
    if (o.ParentMesh != null)
    {
      dest.ParentMesh = o.ParentMesh;
    }
    else
    {
      AttachmentCloneExtensions.CloneVertexAttachment((VertexAttachment) o, (VertexAttachment) dest);
      dest.regionUVs = o.regionUVs.Clone() as float[];
      dest.triangles = o.triangles.Clone() as int[];
      dest.hulllength = o.hulllength;
      dest.Edges = o.Edges == null ? (int[]) null : o.Edges.Clone() as int[];
      dest.Width = o.Width;
      dest.Height = o.Height;
    }
    return dest;
  }

  public static PathAttachment GetClone(this PathAttachment o)
  {
    PathAttachment dest = new PathAttachment(o.Name)
    {
      lengths = o.lengths.Clone() as float[],
      closed = o.closed,
      constantSpeed = o.constantSpeed
    };
    AttachmentCloneExtensions.CloneVertexAttachment((VertexAttachment) o, (VertexAttachment) dest);
    return dest;
  }

  private static void CloneVertexAttachment(VertexAttachment src, VertexAttachment dest)
  {
    dest.worldVerticesLength = src.worldVerticesLength;
    if (src.bones != null)
      dest.bones = src.bones.Clone() as int[];
    if (src.vertices == null)
      return;
    dest.vertices = src.vertices.Clone() as float[];
  }

  public static MeshAttachment GetLinkedMesh(
    this MeshAttachment o,
    string newLinkedMeshName,
    AtlasRegion region,
    bool inheritDeform = true,
    bool copyOriginalProperties = false)
  {
    if (region == null)
      throw new ArgumentNullException(nameof (region));
    if (o.ParentMesh != null)
      o = o.ParentMesh;
    MeshAttachment attachment = new MeshAttachment(newLinkedMeshName);
    AttachmentRegionExtensions.SetRegion(attachment, region, false);
    attachment.Path = newLinkedMeshName;
    if (copyOriginalProperties)
    {
      attachment.r = o.r;
      attachment.g = o.g;
      attachment.b = o.b;
      attachment.a = o.a;
    }
    else
    {
      attachment.r = 1f;
      attachment.g = 1f;
      attachment.b = 1f;
      attachment.a = 1f;
    }
    attachment.inheritDeform = inheritDeform;
    attachment.ParentMesh = o;
    attachment.UpdateUVs();
    return attachment;
  }

  public static MeshAttachment GetLinkedMesh(
    this MeshAttachment o,
    Sprite sprite,
    Shader shader,
    bool inheritDeform = true,
    Material materialPropertySource = null)
  {
    Material material = new Material(shader);
    if ((UnityEngine.Object) materialPropertySource != (UnityEngine.Object) null)
    {
      material.CopyPropertiesFromMaterial(materialPropertySource);
      material.shaderKeywords = materialPropertySource.shaderKeywords;
    }
    return o.GetLinkedMesh(sprite.name, sprite.ToAtlasRegion(), inheritDeform);
  }

  public static MeshAttachment GetLinkedMesh(
    this MeshAttachment o,
    Sprite sprite,
    Material materialPropertySource,
    bool inheritDeform = true)
  {
    return o.GetLinkedMesh(sprite, materialPropertySource.shader, inheritDeform, materialPropertySource);
  }

  public static Attachment GetRemappedClone(
    this Attachment o,
    Sprite sprite,
    Material sourceMaterial,
    bool premultiplyAlpha = true,
    bool cloneMeshAsLinked = true,
    bool useOriginalRegionSize = false)
  {
    AtlasRegion atlasRegion1;
    if (!premultiplyAlpha)
      atlasRegion1 = sprite.ToAtlasRegion(new Material(sourceMaterial)
      {
        mainTexture = (Texture) sprite.texture
      });
    else
      atlasRegion1 = sprite.ToAtlasRegionPMAClone(sourceMaterial);
    AtlasRegion atlasRegion2 = atlasRegion1;
    return o.GetRemappedClone(atlasRegion2, cloneMeshAsLinked, useOriginalRegionSize, 1f / sprite.pixelsPerUnit);
  }

  public static Attachment GetRemappedClone(
    this Attachment o,
    AtlasRegion atlasRegion,
    bool cloneMeshAsLinked = true,
    bool useOriginalRegionSize = false,
    float scale = 0.01f)
  {
    switch (o)
    {
      case RegionAttachment o1:
        RegionAttachment clone = o1.GetClone();
        AttachmentRegionExtensions.SetRegion(clone, atlasRegion, false);
        if (!useOriginalRegionSize)
        {
          clone.width = (float) atlasRegion.width * scale;
          clone.height = (float) atlasRegion.height * scale;
        }
        clone.UpdateOffset();
        return (Attachment) clone;
      case MeshAttachment o2:
        MeshAttachment attachment = cloneMeshAsLinked ? o2.GetLinkedClone(cloneMeshAsLinked) : o2.GetClone();
        AttachmentRegionExtensions.SetRegion(attachment, atlasRegion);
        return (Attachment) attachment;
      default:
        return o.GetClone(true);
    }
  }
}
