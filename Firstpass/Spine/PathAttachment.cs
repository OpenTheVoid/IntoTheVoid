// Decompiled with JetBrains decompiler
// Type: Spine.PathAttachment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public class PathAttachment(string name) : VertexAttachment(name)
{
  internal float[] lengths;
  internal bool closed;
  internal bool constantSpeed;

  public float[] Lengths
  {
    get => this.lengths;
    set => this.lengths = value;
  }

  public bool Closed
  {
    get => this.closed;
    set => this.closed = value;
  }

  public bool ConstantSpeed
  {
    get => this.constantSpeed;
    set => this.constantSpeed = value;
  }
}
