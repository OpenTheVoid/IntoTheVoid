// Decompiled with JetBrains decompiler
// Type: Spine.Unity.RegionlessAttachmentLoader
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity;

public class RegionlessAttachmentLoader : AttachmentLoader
{
  private static AtlasRegion emptyRegion;

  private static AtlasRegion EmptyRegion
  {
    get
    {
      if (RegionlessAttachmentLoader.emptyRegion == null)
      {
        AtlasRegion atlasRegion = new AtlasRegion();
        atlasRegion.name = "Empty AtlasRegion";
        AtlasPage atlasPage = new AtlasPage();
        atlasPage.name = "Empty AtlasPage";
        Material material = new Material(Shader.Find("Spine/Special/HiddenPass"));
        material.name = "NoRender Material";
        atlasPage.rendererObject = (object) material;
        atlasRegion.page = atlasPage;
        RegionlessAttachmentLoader.emptyRegion = atlasRegion;
      }
      return RegionlessAttachmentLoader.emptyRegion;
    }
  }

  public RegionAttachment NewRegionAttachment(Skin skin, string name, string path)
  {
    return new RegionAttachment(name)
    {
      RendererObject = (object) RegionlessAttachmentLoader.EmptyRegion
    };
  }

  public MeshAttachment NewMeshAttachment(Skin skin, string name, string path)
  {
    return new MeshAttachment(name)
    {
      RendererObject = (object) RegionlessAttachmentLoader.EmptyRegion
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
}
