// Decompiled with JetBrains decompiler
// Type: Spine.AttachmentLoader
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public interface AttachmentLoader
{
  RegionAttachment NewRegionAttachment(Skin skin, string name, string path);

  MeshAttachment NewMeshAttachment(Skin skin, string name, string path);

  BoundingBoxAttachment NewBoundingBoxAttachment(Skin skin, string name);

  PathAttachment NewPathAttachment(Skin skin, string name);

  PointAttachment NewPointAttachment(Skin skin, string name);

  ClippingAttachment NewClippingAttachment(Skin skin, string name);
}
