// Decompiled with JetBrains decompiler
// Type: Spine.TransformConstraintData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class TransformConstraintData
{
  internal string name;
  internal int order;
  internal ExposedList<BoneData> bones = new ExposedList<BoneData>();
  internal BoneData target;
  internal float rotateMix;
  internal float translateMix;
  internal float scaleMix;
  internal float shearMix;
  internal float offsetRotation;
  internal float offsetX;
  internal float offsetY;
  internal float offsetScaleX;
  internal float offsetScaleY;
  internal float offsetShearY;
  internal bool relative;
  internal bool local;

  public string Name => this.name;

  public int Order
  {
    get => this.order;
    set => this.order = value;
  }

  public ExposedList<BoneData> Bones => this.bones;

  public BoneData Target
  {
    get => this.target;
    set => this.target = value;
  }

  public float RotateMix
  {
    get => this.rotateMix;
    set => this.rotateMix = value;
  }

  public float TranslateMix
  {
    get => this.translateMix;
    set => this.translateMix = value;
  }

  public float ScaleMix
  {
    get => this.scaleMix;
    set => this.scaleMix = value;
  }

  public float ShearMix
  {
    get => this.shearMix;
    set => this.shearMix = value;
  }

  public float OffsetRotation
  {
    get => this.offsetRotation;
    set => this.offsetRotation = value;
  }

  public float OffsetX
  {
    get => this.offsetX;
    set => this.offsetX = value;
  }

  public float OffsetY
  {
    get => this.offsetY;
    set => this.offsetY = value;
  }

  public float OffsetScaleX
  {
    get => this.offsetScaleX;
    set => this.offsetScaleX = value;
  }

  public float OffsetScaleY
  {
    get => this.offsetScaleY;
    set => this.offsetScaleY = value;
  }

  public float OffsetShearY
  {
    get => this.offsetShearY;
    set => this.offsetShearY = value;
  }

  public bool Relative
  {
    get => this.relative;
    set => this.relative = value;
  }

  public bool Local
  {
    get => this.local;
    set => this.local = value;
  }

  public TransformConstraintData(string name)
  {
    this.name = name != null ? name : throw new ArgumentNullException(nameof (name), "name cannot be null.");
  }

  public override string ToString() => this.name;
}
