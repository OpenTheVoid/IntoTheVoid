// Decompiled with JetBrains decompiler
// Type: Spine.IkConstraintData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Spine;

public class IkConstraintData
{
  internal string name;
  internal int order;
  internal List<BoneData> bones = new List<BoneData>();
  internal BoneData target;
  internal int bendDirection = 1;
  internal bool compress;
  internal bool stretch;
  internal bool uniform;
  internal float mix = 1f;

  public string Name => this.name;

  public int Order
  {
    get => this.order;
    set => this.order = value;
  }

  public List<BoneData> Bones => this.bones;

  public BoneData Target
  {
    get => this.target;
    set => this.target = value;
  }

  public float Mix
  {
    get => this.mix;
    set => this.mix = value;
  }

  public int BendDirection
  {
    get => this.bendDirection;
    set => this.bendDirection = value;
  }

  public bool Compress
  {
    get => this.compress;
    set => this.compress = value;
  }

  public bool Stretch
  {
    get => this.stretch;
    set => this.stretch = value;
  }

  public bool Uniform
  {
    get => this.uniform;
    set => this.uniform = value;
  }

  public IkConstraintData(string name)
  {
    this.name = name != null ? name : throw new ArgumentNullException(nameof (name), "name cannot be null.");
  }

  public override string ToString() => this.name;
}
