// Decompiled with JetBrains decompiler
// Type: Spine.TransformConstraint
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class TransformConstraint : IConstraint, IUpdatable
{
  internal TransformConstraintData data;
  internal ExposedList<Bone> bones;
  internal Bone target;
  internal float rotateMix;
  internal float translateMix;
  internal float scaleMix;
  internal float shearMix;

  public TransformConstraint(TransformConstraintData data, Skeleton skeleton)
  {
    if (data == null)
      throw new ArgumentNullException(nameof (data), "data cannot be null.");
    if (skeleton == null)
      throw new ArgumentNullException(nameof (skeleton), "skeleton cannot be null.");
    this.data = data;
    this.rotateMix = data.rotateMix;
    this.translateMix = data.translateMix;
    this.scaleMix = data.scaleMix;
    this.shearMix = data.shearMix;
    this.bones = new ExposedList<Bone>();
    foreach (BoneData bone in data.bones)
      this.bones.Add(skeleton.FindBone(bone.name));
    this.target = skeleton.FindBone(data.target.name);
  }

  public TransformConstraint(TransformConstraint constraint, Skeleton skeleton)
  {
    if (constraint == null)
      throw new ArgumentNullException("constraint cannot be null.");
    if (skeleton == null)
      throw new ArgumentNullException("skeleton cannot be null.");
    this.data = constraint.data;
    this.bones = new ExposedList<Bone>(constraint.Bones.Count);
    foreach (Bone bone in constraint.Bones)
      this.bones.Add(skeleton.Bones.Items[bone.data.index]);
    this.target = skeleton.Bones.Items[constraint.target.data.index];
    this.rotateMix = constraint.rotateMix;
    this.translateMix = constraint.translateMix;
    this.scaleMix = constraint.scaleMix;
    this.shearMix = constraint.shearMix;
  }

  public void Apply() => this.Update();

  public void Update()
  {
    if (this.data.local)
    {
      if (this.data.relative)
        this.ApplyRelativeLocal();
      else
        this.ApplyAbsoluteLocal();
    }
    else if (this.data.relative)
      this.ApplyRelativeWorld();
    else
      this.ApplyAbsoluteWorld();
  }

  private void ApplyAbsoluteWorld()
  {
    float rotateMix = this.rotateMix;
    float translateMix = this.translateMix;
    float scaleMix = this.scaleMix;
    float shearMix = this.shearMix;
    Bone target = this.target;
    float a1 = target.a;
    float b1 = target.b;
    float c1 = target.c;
    float d1 = target.d;
    float num1 = (double) a1 * (double) d1 - (double) b1 * (double) c1 > 0.0 ? (float) Math.PI / 180f : -1f * (float) Math.PI / 180f;
    float num2 = this.data.offsetRotation * num1;
    float num3 = this.data.offsetShearY * num1;
    ExposedList<Bone> bones = this.bones;
    int index = 0;
    for (int count = bones.Count; index < count; ++index)
    {
      Bone bone = bones.Items[index];
      bool flag = false;
      if ((double) rotateMix != 0.0)
      {
        float a2 = bone.a;
        float b2 = bone.b;
        float c2 = bone.c;
        float d2 = bone.d;
        float num4 = MathUtils.Atan2(c1, a1) - MathUtils.Atan2(c2, a2) + num2;
        if ((double) num4 > 3.1415927410125732)
          num4 -= 6.28318548f;
        else if ((double) num4 < -3.1415927410125732)
          num4 += 6.28318548f;
        float radians = num4 * rotateMix;
        float num5 = MathUtils.Cos(radians);
        float num6 = MathUtils.Sin(radians);
        bone.a = (float) ((double) num5 * (double) a2 - (double) num6 * (double) c2);
        bone.b = (float) ((double) num5 * (double) b2 - (double) num6 * (double) d2);
        bone.c = (float) ((double) num6 * (double) a2 + (double) num5 * (double) c2);
        bone.d = (float) ((double) num6 * (double) b2 + (double) num5 * (double) d2);
        flag = true;
      }
      if ((double) translateMix != 0.0)
      {
        float worldX;
        float worldY;
        target.LocalToWorld(this.data.offsetX, this.data.offsetY, out worldX, out worldY);
        bone.worldX += (worldX - bone.worldX) * translateMix;
        bone.worldY += (worldY - bone.worldY) * translateMix;
        flag = true;
      }
      if ((double) scaleMix > 0.0)
      {
        float num7 = (float) Math.Sqrt((double) bone.a * (double) bone.a + (double) bone.c * (double) bone.c);
        if ((double) num7 != 0.0)
          num7 = (num7 + ((float) Math.Sqrt((double) a1 * (double) a1 + (double) c1 * (double) c1) - num7 + this.data.offsetScaleX) * scaleMix) / num7;
        bone.a *= num7;
        bone.c *= num7;
        float num8 = (float) Math.Sqrt((double) bone.b * (double) bone.b + (double) bone.d * (double) bone.d);
        if ((double) num8 != 0.0)
          num8 = (num8 + ((float) Math.Sqrt((double) b1 * (double) b1 + (double) d1 * (double) d1) - num8 + this.data.offsetScaleY) * scaleMix) / num8;
        bone.b *= num8;
        bone.d *= num8;
        flag = true;
      }
      if ((double) shearMix > 0.0)
      {
        float b3 = bone.b;
        float d3 = bone.d;
        float num9 = MathUtils.Atan2(d3, b3);
        float num10 = (float) ((double) MathUtils.Atan2(d1, b1) - (double) MathUtils.Atan2(c1, a1) - ((double) num9 - (double) MathUtils.Atan2(bone.c, bone.a)));
        if ((double) num10 > 3.1415927410125732)
          num10 -= 6.28318548f;
        else if ((double) num10 < -3.1415927410125732)
          num10 += 6.28318548f;
        float radians = num9 + (num10 + num3) * shearMix;
        float num11 = (float) Math.Sqrt((double) b3 * (double) b3 + (double) d3 * (double) d3);
        bone.b = MathUtils.Cos(radians) * num11;
        bone.d = MathUtils.Sin(radians) * num11;
        flag = true;
      }
      if (flag)
        bone.appliedValid = false;
    }
  }

  private void ApplyRelativeWorld()
  {
    float rotateMix = this.rotateMix;
    float translateMix = this.translateMix;
    float scaleMix = this.scaleMix;
    float shearMix = this.shearMix;
    Bone target = this.target;
    float a1 = target.a;
    float b1 = target.b;
    float c1 = target.c;
    float d1 = target.d;
    float num1 = (double) a1 * (double) d1 - (double) b1 * (double) c1 > 0.0 ? (float) Math.PI / 180f : -1f * (float) Math.PI / 180f;
    float num2 = this.data.offsetRotation * num1;
    float num3 = this.data.offsetShearY * num1;
    ExposedList<Bone> bones = this.bones;
    int index = 0;
    for (int count = bones.Count; index < count; ++index)
    {
      Bone bone = bones.Items[index];
      bool flag = false;
      if ((double) rotateMix != 0.0)
      {
        float a2 = bone.a;
        float b2 = bone.b;
        float c2 = bone.c;
        float d2 = bone.d;
        float num4 = MathUtils.Atan2(c1, a1) + num2;
        if ((double) num4 > 3.1415927410125732)
          num4 -= 6.28318548f;
        else if ((double) num4 < -3.1415927410125732)
          num4 += 6.28318548f;
        float radians = num4 * rotateMix;
        float num5 = MathUtils.Cos(radians);
        float num6 = MathUtils.Sin(radians);
        bone.a = (float) ((double) num5 * (double) a2 - (double) num6 * (double) c2);
        bone.b = (float) ((double) num5 * (double) b2 - (double) num6 * (double) d2);
        bone.c = (float) ((double) num6 * (double) a2 + (double) num5 * (double) c2);
        bone.d = (float) ((double) num6 * (double) b2 + (double) num5 * (double) d2);
        flag = true;
      }
      if ((double) translateMix != 0.0)
      {
        float worldX;
        float worldY;
        target.LocalToWorld(this.data.offsetX, this.data.offsetY, out worldX, out worldY);
        bone.worldX += worldX * translateMix;
        bone.worldY += worldY * translateMix;
        flag = true;
      }
      if ((double) scaleMix > 0.0)
      {
        float num7 = (float) ((Math.Sqrt((double) a1 * (double) a1 + (double) c1 * (double) c1) - 1.0 + (double) this.data.offsetScaleX) * (double) scaleMix + 1.0);
        bone.a *= num7;
        bone.c *= num7;
        float num8 = (float) ((Math.Sqrt((double) b1 * (double) b1 + (double) d1 * (double) d1) - 1.0 + (double) this.data.offsetScaleY) * (double) scaleMix + 1.0);
        bone.b *= num8;
        bone.d *= num8;
        flag = true;
      }
      if ((double) shearMix > 0.0)
      {
        float num9 = MathUtils.Atan2(d1, b1) - MathUtils.Atan2(c1, a1);
        if ((double) num9 > 3.1415927410125732)
          num9 -= 6.28318548f;
        else if ((double) num9 < -3.1415927410125732)
          num9 += 6.28318548f;
        float b3 = bone.b;
        float d3 = bone.d;
        float radians = MathUtils.Atan2(d3, b3) + (num9 - 1.57079637f + num3) * shearMix;
        float num10 = (float) Math.Sqrt((double) b3 * (double) b3 + (double) d3 * (double) d3);
        bone.b = MathUtils.Cos(radians) * num10;
        bone.d = MathUtils.Sin(radians) * num10;
        flag = true;
      }
      if (flag)
        bone.appliedValid = false;
    }
  }

  private void ApplyAbsoluteLocal()
  {
    float rotateMix = this.rotateMix;
    float translateMix = this.translateMix;
    float scaleMix = this.scaleMix;
    float shearMix = this.shearMix;
    Bone target = this.target;
    if (!target.appliedValid)
      target.UpdateAppliedTransform();
    Bone[] items = this.bones.Items;
    int index = 0;
    for (int count = this.bones.Count; index < count; ++index)
    {
      Bone bone = items[index];
      if (!bone.appliedValid)
        bone.UpdateAppliedTransform();
      float arotation = bone.arotation;
      if ((double) rotateMix != 0.0)
      {
        float num1 = target.arotation - arotation + this.data.offsetRotation;
        float num2 = num1 - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num1 / 360.0)) * 360);
        arotation += num2 * rotateMix;
      }
      float ax = bone.ax;
      float ay = bone.ay;
      if ((double) translateMix != 0.0)
      {
        ax += (target.ax - ax + this.data.offsetX) * translateMix;
        ay += (target.ay - ay + this.data.offsetY) * translateMix;
      }
      float scaleX = bone.ascaleX;
      float scaleY = bone.ascaleY;
      if ((double) scaleMix != 0.0)
      {
        if ((double) scaleX != 0.0)
          scaleX = (scaleX + (target.ascaleX - scaleX + this.data.offsetScaleX) * scaleMix) / scaleX;
        if ((double) scaleY != 0.0)
          scaleY = (scaleY + (target.ascaleY - scaleY + this.data.offsetScaleY) * scaleMix) / scaleY;
      }
      float ashearY = bone.ashearY;
      if ((double) shearMix != 0.0)
      {
        float num3 = target.ashearY - ashearY + this.data.offsetShearY;
        float num4 = num3 - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num3 / 360.0)) * 360);
        ashearY += num4 * shearMix;
      }
      bone.UpdateWorldTransform(ax, ay, arotation, scaleX, scaleY, bone.ashearX, ashearY);
    }
  }

  private void ApplyRelativeLocal()
  {
    float rotateMix = this.rotateMix;
    float translateMix = this.translateMix;
    float scaleMix = this.scaleMix;
    float shearMix = this.shearMix;
    Bone target = this.target;
    if (!target.appliedValid)
      target.UpdateAppliedTransform();
    Bone[] items = this.bones.Items;
    int index = 0;
    for (int count = this.bones.Count; index < count; ++index)
    {
      Bone bone = items[index];
      if (!bone.appliedValid)
        bone.UpdateAppliedTransform();
      float arotation = bone.arotation;
      if ((double) rotateMix != 0.0)
        arotation += (target.arotation + this.data.offsetRotation) * rotateMix;
      float ax = bone.ax;
      float ay = bone.ay;
      if ((double) translateMix != 0.0)
      {
        ax += (target.ax + this.data.offsetX) * translateMix;
        ay += (target.ay + this.data.offsetY) * translateMix;
      }
      float ascaleX = bone.ascaleX;
      float ascaleY = bone.ascaleY;
      if ((double) scaleMix != 0.0)
      {
        ascaleX *= (float) (((double) target.ascaleX - 1.0 + (double) this.data.offsetScaleX) * (double) scaleMix + 1.0);
        ascaleY *= (float) (((double) target.ascaleY - 1.0 + (double) this.data.offsetScaleY) * (double) scaleMix + 1.0);
      }
      float ashearY = bone.ashearY;
      if ((double) shearMix != 0.0)
        ashearY += (target.ashearY + this.data.offsetShearY) * shearMix;
      bone.UpdateWorldTransform(ax, ay, arotation, ascaleX, ascaleY, bone.ashearX, ashearY);
    }
  }

  public int Order => this.data.order;

  public ExposedList<Bone> Bones => this.bones;

  public Bone Target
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

  public TransformConstraintData Data => this.data;

  public override string ToString() => this.data.name;
}
