// Decompiled with JetBrains decompiler
// Type: Spine.IkConstraint
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class IkConstraint : IConstraint, IUpdatable
{
  internal IkConstraintData data;
  internal ExposedList<Bone> bones = new ExposedList<Bone>();
  internal Bone target;
  internal int bendDirection;
  internal bool compress;
  internal bool stretch;
  internal float mix = 1f;

  public IkConstraint(IkConstraintData data, Skeleton skeleton)
  {
    if (data == null)
      throw new ArgumentNullException(nameof (data), "data cannot be null.");
    if (skeleton == null)
      throw new ArgumentNullException(nameof (skeleton), "skeleton cannot be null.");
    this.data = data;
    this.mix = data.mix;
    this.bendDirection = data.bendDirection;
    this.compress = data.compress;
    this.stretch = data.stretch;
    this.bones = new ExposedList<Bone>(data.bones.Count);
    foreach (BoneData bone in data.bones)
      this.bones.Add(skeleton.FindBone(bone.name));
    this.target = skeleton.FindBone(data.target.name);
  }

  public IkConstraint(IkConstraint constraint, Skeleton skeleton)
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
    this.mix = constraint.mix;
    this.bendDirection = constraint.bendDirection;
    this.compress = constraint.compress;
    this.stretch = constraint.stretch;
  }

  public void Apply() => this.Update();

  public void Update()
  {
    Bone target = this.target;
    ExposedList<Bone> bones = this.bones;
    switch (bones.Count)
    {
      case 1:
        IkConstraint.Apply(bones.Items[0], target.worldX, target.worldY, this.compress, this.stretch, this.data.uniform, this.mix);
        break;
      case 2:
        IkConstraint.Apply(bones.Items[0], bones.Items[1], target.worldX, target.worldY, this.bendDirection, this.stretch, this.mix);
        break;
    }
  }

  public int Order => this.data.order;

  public ExposedList<Bone> Bones => this.bones;

  public Bone Target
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

  public IkConstraintData Data => this.data;

  public override string ToString() => this.data.name;

  public static void Apply(
    Bone bone,
    float targetX,
    float targetY,
    bool compress,
    bool stretch,
    bool uniform,
    float alpha)
  {
    if (!bone.appliedValid)
      bone.UpdateAppliedTransform();
    Bone parent = bone.parent;
    float num1 = (float) (1.0 / ((double) parent.a * (double) parent.d - (double) parent.b * (double) parent.c));
    float num2 = targetX - parent.worldX;
    float num3 = targetY - parent.worldY;
    float x = (float) ((double) num2 * (double) parent.d - (double) num3 * (double) parent.b) * num1 - bone.ax;
    float y = (float) ((double) num3 * (double) parent.a - (double) num2 * (double) parent.c) * num1 - bone.ay;
    float num4 = (float) (Math.Atan2((double) y, (double) x) * 57.2957763671875) - bone.ashearX - bone.arotation;
    if ((double) bone.ascaleX < 0.0)
      num4 += 180f;
    if ((double) num4 > 180.0)
      num4 -= 360f;
    else if ((double) num4 < -180.0)
      num4 += 360f;
    float ascaleX = bone.ascaleX;
    float ascaleY = bone.ascaleY;
    if (compress | stretch)
    {
      float num5 = bone.data.length * ascaleX;
      float num6 = (float) Math.Sqrt((double) x * (double) x + (double) y * (double) y);
      if (compress && (double) num6 < (double) num5 || stretch && (double) num6 > (double) num5 && (double) num5 > 9.9999997473787516E-05)
      {
        float num7 = (float) (((double) num6 / (double) num5 - 1.0) * (double) alpha + 1.0);
        ascaleX *= num7;
        if (uniform)
          ascaleY *= num7;
      }
    }
    bone.UpdateWorldTransform(bone.ax, bone.ay, bone.arotation + num4 * alpha, ascaleX, ascaleY, bone.ashearX, bone.ashearY);
  }

  public static void Apply(
    Bone parent,
    Bone child,
    float targetX,
    float targetY,
    int bendDir,
    bool stretch,
    float alpha)
  {
    if ((double) alpha == 0.0)
    {
      child.UpdateWorldTransform();
    }
    else
    {
      if (!parent.appliedValid)
        parent.UpdateAppliedTransform();
      if (!child.appliedValid)
        child.UpdateAppliedTransform();
      float ax1 = parent.ax;
      float ay = parent.ay;
      float num1 = parent.ascaleX;
      float scaleX = num1;
      float num2 = parent.ascaleY;
      float num3 = child.ascaleX;
      int num4;
      int num5;
      if ((double) num1 < 0.0)
      {
        num1 = -num1;
        num4 = 180;
        num5 = -1;
      }
      else
      {
        num4 = 0;
        num5 = 1;
      }
      if ((double) num2 < 0.0)
      {
        num2 = -num2;
        num5 = -num5;
      }
      int num6;
      if ((double) num3 < 0.0)
      {
        num3 = -num3;
        num6 = 180;
      }
      else
        num6 = 0;
      float ax2 = child.ax;
      float a1 = parent.a;
      float b1 = parent.b;
      float c1 = parent.c;
      float d1 = parent.d;
      int num7 = (double) Math.Abs(num1 - num2) <= 9.9999997473787516E-05 ? 1 : 0;
      float y1;
      float num8;
      float num9;
      if (num7 == 0)
      {
        y1 = 0.0f;
        num8 = a1 * ax2 + parent.worldX;
        num9 = c1 * ax2 + parent.worldY;
      }
      else
      {
        y1 = child.ay;
        num8 = (float) ((double) a1 * (double) ax2 + (double) b1 * (double) y1) + parent.worldX;
        num9 = (float) ((double) c1 * (double) ax2 + (double) d1 * (double) y1) + parent.worldY;
      }
      Bone parent1 = parent.parent;
      float a2 = parent1.a;
      float b2 = parent1.b;
      float c2 = parent1.c;
      float d2 = parent1.d;
      float num10 = (float) (1.0 / ((double) a2 * (double) d2 - (double) b2 * (double) c2));
      float num11 = targetX - parent1.worldX;
      float num12 = targetY - parent1.worldY;
      float x1 = (float) ((double) num11 * (double) d2 - (double) num12 * (double) b2) * num10 - ax1;
      float y2 = (float) ((double) num12 * (double) a2 - (double) num11 * (double) c2) * num10 - ay;
      float d3 = (float) ((double) x1 * (double) x1 + (double) y2 * (double) y2);
      float num13 = num8 - parent1.worldX;
      float num14 = num9 - parent1.worldY;
      double num15 = ((double) num13 * (double) d2 - (double) num14 * (double) b2) * (double) num10 - (double) ax1;
      float num16 = (float) ((double) num14 * (double) a2 - (double) num13 * (double) c2) * num10 - ay;
      float num17 = (float) Math.Sqrt(num15 * num15 + (double) num16 * (double) num16);
      float num18 = child.data.length * num3;
      float a3;
      float num19;
      if (num7 != 0)
      {
        float num20 = num18 * num1;
        float d4 = (float) (((double) d3 - (double) num17 * (double) num17 - (double) num20 * (double) num20) / (2.0 * (double) num17 * (double) num20));
        if ((double) d4 < -1.0)
          d4 = -1f;
        else if ((double) d4 > 1.0)
        {
          d4 = 1f;
          if (stretch && (double) num17 + (double) num20 > 9.9999997473787516E-05)
            scaleX *= (float) ((Math.Sqrt((double) d3) / ((double) num17 + (double) num20) - 1.0) * (double) alpha + 1.0);
        }
        a3 = (float) Math.Acos((double) d4) * (float) bendDir;
        float num21 = num17 + num20 * d4;
        float num22 = num20 * (float) Math.Sin((double) a3);
        num19 = (float) Math.Atan2((double) y2 * (double) num21 - (double) x1 * (double) num22, (double) x1 * (double) num21 + (double) y2 * (double) num22);
      }
      else
      {
        float num23 = num1 * num18;
        float num24 = num2 * num18;
        float num25 = num23 * num23;
        float num26 = num24 * num24;
        float num27 = (float) Math.Atan2((double) y2, (double) x1);
        float num28 = (float) ((double) num26 * (double) num17 * (double) num17 + (double) num25 * (double) d3 - (double) num25 * (double) num26);
        float num29 = -2f * num26 * num17;
        float num30 = num26 - num25;
        float d5 = (float) ((double) num29 * (double) num29 - 4.0 * (double) num30 * (double) num28);
        if ((double) d5 >= 0.0)
        {
          float num31 = (float) Math.Sqrt((double) d5);
          if ((double) num29 < 0.0)
            num31 = -num31;
          float num32 = (float) (-((double) num29 + (double) num31) / 2.0);
          float num33 = num32 / num30;
          float num34 = num28 / num32;
          float x2 = (double) Math.Abs(num33) < (double) Math.Abs(num34) ? num33 : num34;
          if ((double) x2 * (double) x2 <= (double) d3)
          {
            float y3 = (float) Math.Sqrt((double) d3 - (double) x2 * (double) x2) * (float) bendDir;
            num19 = num27 - (float) Math.Atan2((double) y3, (double) x2);
            a3 = (float) Math.Atan2((double) y3 / (double) num2, ((double) x2 - (double) num17) / (double) num1);
            goto label_37;
          }
        }
        float num35 = 3.14159274f;
        float x3 = num17 - num23;
        float num36 = x3 * x3;
        float num37 = 0.0f;
        float num38 = 0.0f;
        float x4 = num17 + num23;
        float num39 = x4 * x4;
        float num40 = 0.0f;
        float d6 = (float) (-(double) num23 * (double) num17 / ((double) num25 - (double) num26));
        if ((double) d6 >= -1.0 && (double) d6 <= 1.0)
        {
          float num41 = (float) Math.Acos((double) d6);
          float num42 = num23 * (float) Math.Cos((double) num41) + num17;
          float num43 = num24 * (float) Math.Sin((double) num41);
          float num44 = (float) ((double) num42 * (double) num42 + (double) num43 * (double) num43);
          if ((double) num44 < (double) num36)
          {
            num35 = num41;
            num36 = num44;
            x3 = num42;
            num37 = num43;
          }
          if ((double) num44 > (double) num39)
          {
            num38 = num41;
            num39 = num44;
            x4 = num42;
            num40 = num43;
          }
        }
        if ((double) d3 <= ((double) num36 + (double) num39) / 2.0)
        {
          num19 = num27 - (float) Math.Atan2((double) num37 * (double) bendDir, (double) x3);
          a3 = num35 * (float) bendDir;
        }
        else
        {
          num19 = num27 - (float) Math.Atan2((double) num40 * (double) bendDir, (double) x4);
          a3 = num38 * (float) bendDir;
        }
      }
label_37:
      float num45 = (float) Math.Atan2((double) y1, (double) ax2) * (float) num5;
      float arotation1 = parent.arotation;
      float num46 = (float) (((double) num19 - (double) num45) * 57.2957763671875) + (float) num4 - arotation1;
      if ((double) num46 > 180.0)
        num46 -= 360f;
      else if ((double) num46 < -180.0)
        num46 += 360f;
      parent.UpdateWorldTransform(ax1, ay, arotation1 + num46 * alpha, scaleX, parent.ascaleY, 0.0f, 0.0f);
      float arotation2 = child.arotation;
      float num47 = ((float) (((double) a3 + (double) num45) * 57.2957763671875) - child.ashearX) * (float) num5 + (float) num6 - arotation2;
      if ((double) num47 > 180.0)
        num47 -= 360f;
      else if ((double) num47 < -180.0)
        num47 += 360f;
      child.UpdateWorldTransform(ax2, y1, arotation2 + num47 * alpha, child.ascaleX, child.ascaleY, child.ashearX, child.ashearY);
    }
  }
}
