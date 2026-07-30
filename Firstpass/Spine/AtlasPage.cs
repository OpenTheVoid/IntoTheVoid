// Decompiled with JetBrains decompiler
// Type: Spine.AtlasPage
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public class AtlasPage
{
  public string name;
  public Format format;
  public TextureFilter minFilter;
  public TextureFilter magFilter;
  public TextureWrap uWrap;
  public TextureWrap vWrap;
  public object rendererObject;
  public int width;
  public int height;

  public AtlasPage Clone() => this.MemberwiseClone() as AtlasPage;
}
