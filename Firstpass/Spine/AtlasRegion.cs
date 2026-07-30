// Decompiled with JetBrains decompiler
// Type: Spine.AtlasRegion
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public class AtlasRegion
{
  public AtlasPage page;
  public string name;
  public int x;
  public int y;
  public int width;
  public int height;
  public float u;
  public float v;
  public float u2;
  public float v2;
  public float offsetX;
  public float offsetY;
  public int originalWidth;
  public int originalHeight;
  public int index;
  public bool rotate;
  public int[] splits;
  public int[] pads;

  public AtlasRegion Clone() => this.MemberwiseClone() as AtlasRegion;
}
