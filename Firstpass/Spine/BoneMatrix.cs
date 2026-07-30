// Decompiled with JetBrains decompiler
// Type: Spine.BoneMatrix
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public struct BoneMatrix
{
  public float a;
  public float b;
  public float c;
  public float d;
  public float x;
  public float y;

  public static BoneMatrix CalculateSetupWorld(BoneData boneData)
  {
    if (boneData == null)
      return new BoneMatrix();
    if (boneData.parent == null)
      return BoneMatrix.GetInheritedInternal(boneData, new BoneMatrix());
    BoneMatrix setupWorld = BoneMatrix.CalculateSetupWorld(boneData.parent);
    return BoneMatrix.GetInheritedInternal(boneData, setupWorld);
  }

  private static BoneMatrix GetInheritedInternal(BoneData boneData, BoneMatrix parentMatrix)
  {
    if (boneData.parent == null)
      return new BoneMatrix(boneData);
    float x1 = parentMatrix.a;
    float x2 = parentMatrix.b;
    float y1 = parentMatrix.c;
    float y2 = parentMatrix.d;
    BoneMatrix inheritedInternal = new BoneMatrix();
    inheritedInternal.x = (float) ((double) x1 * (double) boneData.x + (double) x2 * (double) boneData.y) + parentMatrix.x;
    inheritedInternal.y = (float) ((double) y1 * (double) boneData.x + (double) y2 * (double) boneData.y) + parentMatrix.y;
    switch (boneData.transformMode)
    {
      case TransformMode.Normal:
        double degrees1 = (double) boneData.rotation + 90.0 + (double) boneData.shearY;
        float num1 = MathUtils.CosDeg(boneData.rotation + boneData.shearX) * boneData.scaleX;
        float num2 = MathUtils.CosDeg((float) degrees1) * boneData.scaleY;
        float num3 = MathUtils.SinDeg(boneData.rotation + boneData.shearX) * boneData.scaleX;
        float num4 = MathUtils.SinDeg((float) degrees1) * boneData.scaleY;
        inheritedInternal.a = (float) ((double) x1 * (double) num1 + (double) x2 * (double) num3);
        inheritedInternal.b = (float) ((double) x1 * (double) num2 + (double) x2 * (double) num4);
        inheritedInternal.c = (float) ((double) y1 * (double) num1 + (double) y2 * (double) num3);
        inheritedInternal.d = (float) ((double) y1 * (double) num2 + (double) y2 * (double) num4);
        break;
      case TransformMode.NoRotationOrReflection:
        float num5 = (float) ((double) x1 * (double) x1 + (double) y1 * (double) y1);
        float num6;
        if ((double) num5 > 9.9999997473787516E-05)
        {
          float num7 = Math.Abs((float) ((double) x1 * (double) y2 - (double) x2 * (double) y1)) / num5;
          x2 = y1 * num7;
          y2 = x1 * num7;
          num6 = MathUtils.Atan2(y1, x1) * 57.2957764f;
        }
        else
        {
          x1 = 0.0f;
          y1 = 0.0f;
          num6 = (float) (90.0 - (double) MathUtils.Atan2(y2, x2) * 57.2957763671875);
        }
        float degrees2 = boneData.rotation + boneData.shearX - num6;
        double degrees3 = (double) boneData.rotation + (double) boneData.shearY - (double) num6 + 90.0;
        float num8 = MathUtils.CosDeg(degrees2) * boneData.scaleX;
        float num9 = MathUtils.CosDeg((float) degrees3) * boneData.scaleY;
        float num10 = MathUtils.SinDeg(degrees2) * boneData.scaleX;
        float num11 = MathUtils.SinDeg((float) degrees3) * boneData.scaleY;
        inheritedInternal.a = (float) ((double) x1 * (double) num8 - (double) x2 * (double) num10);
        inheritedInternal.b = (float) ((double) x1 * (double) num9 - (double) x2 * (double) num11);
        inheritedInternal.c = (float) ((double) y1 * (double) num8 + (double) y2 * (double) num10);
        inheritedInternal.d = (float) ((double) y1 * (double) num9 + (double) y2 * (double) num11);
        break;
      case TransformMode.NoScale:
      case TransformMode.NoScaleOrReflection:
        float num12 = MathUtils.CosDeg(boneData.rotation);
        float num13 = MathUtils.SinDeg(boneData.rotation);
        float num14 = (float) ((double) x1 * (double) num12 + (double) x2 * (double) num13);
        float num15 = (float) ((double) y1 * (double) num12 + (double) y2 * (double) num13);
        float num16 = (float) Math.Sqrt((double) num14 * (double) num14 + (double) num15 * (double) num15);
        if ((double) num16 > 9.9999997473787516E-06)
          num16 = 1f / num16;
        float x3 = num14 * num16;
        float y3 = num15 * num16;
        float num17 = (float) Math.Sqrt((double) x3 * (double) x3 + (double) y3 * (double) y3);
        double radians = 1.5707963705062866 + (double) MathUtils.Atan2(y3, x3);
        float num18 = MathUtils.Cos((float) radians) * num17;
        float num19 = MathUtils.Sin((float) radians) * num17;
        float num20 = MathUtils.CosDeg(boneData.shearX) * boneData.scaleX;
        float num21 = MathUtils.CosDeg(90f + boneData.shearY) * boneData.scaleY;
        float num22 = MathUtils.SinDeg(boneData.shearX) * boneData.scaleX;
        float num23 = MathUtils.SinDeg(90f + boneData.shearY) * boneData.scaleY;
        if ((boneData.transformMode != TransformMode.NoScaleOrReflection ? ((double) x1 * (double) y2 - (double) x2 * (double) y1 < 0.0 ? 1 : 0) : 0) != 0)
        {
          num18 = -num18;
          num19 = -num19;
        }
        inheritedInternal.a = (float) ((double) x3 * (double) num20 + (double) num18 * (double) num22);
        inheritedInternal.b = (float) ((double) x3 * (double) num21 + (double) num18 * (double) num23);
        inheritedInternal.c = (float) ((double) y3 * (double) num20 + (double) num19 * (double) num22);
        inheritedInternal.d = (float) ((double) y3 * (double) num21 + (double) num19 * (double) num23);
        break;
      case TransformMode.OnlyTranslation:
        float degrees4 = boneData.rotation + 90f + boneData.shearY;
        inheritedInternal.a = MathUtils.CosDeg(boneData.rotation + boneData.shearX) * boneData.scaleX;
        inheritedInternal.b = MathUtils.CosDeg(degrees4) * boneData.scaleY;
        inheritedInternal.c = MathUtils.SinDeg(boneData.rotation + boneData.shearX) * boneData.scaleX;
        inheritedInternal.d = MathUtils.SinDeg(degrees4) * boneData.scaleY;
        break;
    }
    return inheritedInternal;
  }

  public BoneMatrix(BoneData boneData)
  {
    float degrees1 = boneData.rotation + 90f + boneData.shearY;
    float degrees2 = boneData.rotation + boneData.shearX;
    this.a = MathUtils.CosDeg(degrees2) * boneData.scaleX;
    this.c = MathUtils.SinDeg(degrees2) * boneData.scaleX;
    this.b = MathUtils.CosDeg(degrees1) * boneData.scaleY;
    this.d = MathUtils.SinDeg(degrees1) * boneData.scaleY;
    this.x = boneData.x;
    this.y = boneData.y;
  }

  public BoneMatrix(Bone bone)
  {
    float degrees1 = bone.rotation + 90f + bone.shearY;
    float degrees2 = bone.rotation + bone.shearX;
    this.a = MathUtils.CosDeg(degrees2) * bone.scaleX;
    this.c = MathUtils.SinDeg(degrees2) * bone.scaleX;
    this.b = MathUtils.CosDeg(degrees1) * bone.scaleY;
    this.d = MathUtils.SinDeg(degrees1) * bone.scaleY;
    this.x = bone.x;
    this.y = bone.y;
  }

  public BoneMatrix TransformMatrix(BoneMatrix local)
  {
    return new BoneMatrix()
    {
      a = (float) ((double) this.a * (double) local.a + (double) this.b * (double) local.c),
      b = (float) ((double) this.a * (double) local.b + (double) this.b * (double) local.d),
      c = (float) ((double) this.c * (double) local.a + (double) this.d * (double) local.c),
      d = (float) ((double) this.c * (double) local.b + (double) this.d * (double) local.d),
      x = (float) ((double) this.a * (double) local.x + (double) this.b * (double) local.y) + this.x,
      y = (float) ((double) this.c * (double) local.x + (double) this.d * (double) local.y) + this.y
    };
  }
}
