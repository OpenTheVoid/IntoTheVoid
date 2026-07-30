// Decompiled with JetBrains decompiler
// Type: Spine.TextureLoader
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public interface TextureLoader
{
  void Load(AtlasPage page, string path);

  void Unload(object texture);
}
