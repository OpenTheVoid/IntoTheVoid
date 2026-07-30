// Decompiled with JetBrains decompiler
// Type: Spine.BoneData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class BoneData
{
  internal int index;
  internal string name;
  internal BoneData parent;
  internal float length;
  internal float x;
  internal float y;
  internal float rotation;
  internal float scaleX = 1f;
  internal float scaleY = 1f;
  internal float shearX;
  internal float shearY;
  internal TransformMode transformMode;

  public int Index => this.index;

  public string Name => this.name;

  public BoneData Parent => this.parent;

  public float Length
  {
    get => this.length;
    set => this.length = value;
  }

  public float X
  {
    get => this.x;
    set => this.x = value;
  }

  public float Y
  {
    get => this.y;
    set => this.y = value;
  }

  public float Rotation
  {
    get => this.rotation;
    set => this.rotation = value;
  }

  public float ScaleX
  {
    get => this.scaleX;
    set => this.scaleX = value;
  }

  public float ScaleY
  {
    get => this.scaleY;
    set => this.scaleY = value;
  }

  public float ShearX
  {
    get => this.shearX;
    set => this.shearX = value;
  }

  public float ShearY
  {
    get => this.shearY;
    set => this.shearY = value;
  }

  public TransformMode TransformMode
  {
    get => this.transformMode;
    set => this.transformMode = value;
  }

  public BoneData(int index, string name, BoneData parent)
  {
    if (index < 0)
      throw new ArgumentException("index must be >= 0", nameof (index));
    if (name == null)
      throw new ArgumentNullException(nameof (name), "name cannot be null.");
    this.index = index;
    this.name = name;
    this.parent = parent;
  }

  public override string ToString() => this.name;
}
