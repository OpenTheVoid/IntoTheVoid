// Decompiled with JetBrains decompiler
// Type: Spine.Bone
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class Bone : IUpdatable
{
  public static bool yDown;
  internal BoneData data;
  internal Skeleton skeleton;
  internal Bone parent;
  internal ExposedList<Bone> children = new ExposedList<Bone>();
  internal float x;
  internal float y;
  internal float rotation;
  internal float scaleX;
  internal float scaleY;
  internal float shearX;
  internal float shearY;
  internal float ax;
  internal float ay;
  internal float arotation;
  internal float ascaleX;
  internal float ascaleY;
  internal float ashearX;
  internal float ashearY;
  internal bool appliedValid;
  internal float a;
  internal float b;
  internal float worldX;
  internal float c;
  internal float d;
  internal float worldY;
  internal bool sorted;

  public BoneData Data => this.data;

  public Skeleton Skeleton => this.skeleton;

  public Bone Parent => this.parent;

  public ExposedList<Bone> Children => this.children;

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

  public float AppliedRotation
  {
    get => this.arotation;
    set => this.arotation = value;
  }

  public float AX
  {
    get => this.ax;
    set => this.ax = value;
  }

  public float AY
  {
    get => this.ay;
    set => this.ay = value;
  }

  public float AScaleX
  {
    get => this.ascaleX;
    set => this.ascaleX = value;
  }

  public float AScaleY
  {
    get => this.ascaleY;
    set => this.ascaleY = value;
  }

  public float AShearX
  {
    get => this.ashearX;
    set => this.ashearX = value;
  }

  public float AShearY
  {
    get => this.ashearY;
    set => this.ashearY = value;
  }

  public float A => this.a;

  public float B => this.b;

  public float C => this.c;

  public float D => this.d;

  public float WorldX => this.worldX;

  public float WorldY => this.worldY;

  public float WorldRotationX => MathUtils.Atan2(this.c, this.a) * 57.2957764f;

  public float WorldRotationY => MathUtils.Atan2(this.d, this.b) * 57.2957764f;

  public float WorldScaleX
  {
    get => (float) Math.Sqrt((double) this.a * (double) this.a + (double) this.c * (double) this.c);
  }

  public float WorldScaleY
  {
    get => (float) Math.Sqrt((double) this.b * (double) this.b + (double) this.d * (double) this.d);
  }

  public Bone(BoneData data, Skeleton skeleton, Bone parent)
  {
    if (data == null)
      throw new ArgumentNullException(nameof (data), "data cannot be null.");
    if (skeleton == null)
      throw new ArgumentNullException(nameof (skeleton), "skeleton cannot be null.");
    this.data = data;
    this.skeleton = skeleton;
    this.parent = parent;
    this.SetToSetupPose();
  }

  public void Update()
  {
    this.UpdateWorldTransform(this.x, this.y, this.rotation, this.scaleX, this.scaleY, this.shearX, this.shearY);
  }

  public void UpdateWorldTransform()
  {
    this.UpdateWorldTransform(this.x, this.y, this.rotation, this.scaleX, this.scaleY, this.shearX, this.shearY);
  }

  public void UpdateWorldTransform(
    float x,
    float y,
    float rotation,
    float scaleX,
    float scaleY,
    float shearX,
    float shearY)
  {
    this.ax = x;
    this.ay = y;
    this.arotation = rotation;
    this.ascaleX = scaleX;
    this.ascaleY = scaleY;
    this.ashearX = shearX;
    this.ashearY = shearY;
    this.appliedValid = true;
    Skeleton skeleton = this.skeleton;
    Bone parent = this.parent;
    if (parent == null)
    {
      float degrees = rotation + 90f + shearY;
      float scaleX1 = skeleton.scaleX;
      float scaleY1 = skeleton.scaleY;
      this.a = MathUtils.CosDeg(rotation + shearX) * scaleX * scaleX1;
      this.b = MathUtils.CosDeg(degrees) * scaleY * scaleX1;
      this.c = MathUtils.SinDeg(rotation + shearX) * scaleX * scaleY1;
      this.d = MathUtils.SinDeg(degrees) * scaleY * scaleY1;
      this.worldX = x * scaleX1 + skeleton.x;
      this.worldY = y * scaleY1 + skeleton.y;
    }
    else
    {
      float x1 = parent.a;
      float x2 = parent.b;
      float y1 = parent.c;
      float y2 = parent.d;
      this.worldX = (float) ((double) x1 * (double) x + (double) x2 * (double) y) + parent.worldX;
      this.worldY = (float) ((double) y1 * (double) x + (double) y2 * (double) y) + parent.worldY;
      switch (this.data.transformMode)
      {
        case TransformMode.Normal:
          double degrees1 = (double) rotation + 90.0 + (double) shearY;
          float num1 = MathUtils.CosDeg(rotation + shearX) * scaleX;
          float num2 = MathUtils.CosDeg((float) degrees1) * scaleY;
          float num3 = MathUtils.SinDeg(rotation + shearX) * scaleX;
          float num4 = MathUtils.SinDeg((float) degrees1) * scaleY;
          this.a = (float) ((double) x1 * (double) num1 + (double) x2 * (double) num3);
          this.b = (float) ((double) x1 * (double) num2 + (double) x2 * (double) num4);
          this.c = (float) ((double) y1 * (double) num1 + (double) y2 * (double) num3);
          this.d = (float) ((double) y1 * (double) num2 + (double) y2 * (double) num4);
          return;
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
          float degrees2 = rotation + shearX - num6;
          double degrees3 = (double) rotation + (double) shearY - (double) num6 + 90.0;
          float num8 = MathUtils.CosDeg(degrees2) * scaleX;
          float num9 = MathUtils.CosDeg((float) degrees3) * scaleY;
          float num10 = MathUtils.SinDeg(degrees2) * scaleX;
          float num11 = MathUtils.SinDeg((float) degrees3) * scaleY;
          this.a = (float) ((double) x1 * (double) num8 - (double) x2 * (double) num10);
          this.b = (float) ((double) x1 * (double) num9 - (double) x2 * (double) num11);
          this.c = (float) ((double) y1 * (double) num8 + (double) y2 * (double) num10);
          this.d = (float) ((double) y1 * (double) num9 + (double) y2 * (double) num11);
          break;
        case TransformMode.NoScale:
        case TransformMode.NoScaleOrReflection:
          float num12 = MathUtils.CosDeg(rotation);
          float num13 = MathUtils.SinDeg(rotation);
          float num14 = (float) ((double) x1 * (double) num12 + (double) x2 * (double) num13) / skeleton.scaleX;
          float num15 = (float) ((double) y1 * (double) num12 + (double) y2 * (double) num13) / skeleton.scaleY;
          float num16 = (float) Math.Sqrt((double) num14 * (double) num14 + (double) num15 * (double) num15);
          if ((double) num16 > 9.9999997473787516E-06)
            num16 = 1f / num16;
          float x3 = num14 * num16;
          float y3 = num15 * num16;
          float num17 = (float) Math.Sqrt((double) x3 * (double) x3 + (double) y3 * (double) y3);
          if (this.data.transformMode == TransformMode.NoScale && (double) x1 * (double) y2 - (double) x2 * (double) y1 < 0.0 != ((double) skeleton.scaleX < 0.0 != (double) skeleton.scaleY < 0.0))
            num17 = -num17;
          double radians = 1.5707963705062866 + (double) MathUtils.Atan2(y3, x3);
          float num18 = MathUtils.Cos((float) radians) * num17;
          float num19 = MathUtils.Sin((float) radians) * num17;
          float num20 = MathUtils.CosDeg(shearX) * scaleX;
          float num21 = MathUtils.CosDeg(90f + shearY) * scaleY;
          float num22 = MathUtils.SinDeg(shearX) * scaleX;
          float num23 = MathUtils.SinDeg(90f + shearY) * scaleY;
          this.a = (float) ((double) x3 * (double) num20 + (double) num18 * (double) num22);
          this.b = (float) ((double) x3 * (double) num21 + (double) num18 * (double) num23);
          this.c = (float) ((double) y3 * (double) num20 + (double) num19 * (double) num22);
          this.d = (float) ((double) y3 * (double) num21 + (double) num19 * (double) num23);
          break;
        case TransformMode.OnlyTranslation:
          float degrees4 = rotation + 90f + shearY;
          this.a = MathUtils.CosDeg(rotation + shearX) * scaleX;
          this.b = MathUtils.CosDeg(degrees4) * scaleY;
          this.c = MathUtils.SinDeg(rotation + shearX) * scaleX;
          this.d = MathUtils.SinDeg(degrees4) * scaleY;
          break;
      }
      this.a *= skeleton.scaleX;
      this.b *= skeleton.scaleX;
      this.c *= skeleton.scaleY;
      this.d *= skeleton.scaleY;
    }
  }

  public void SetToSetupPose()
  {
    BoneData data = this.data;
    this.x = data.x;
    this.y = data.y;
    this.rotation = data.rotation;
    this.scaleX = data.scaleX;
    this.scaleY = data.scaleY;
    this.shearX = data.shearX;
    this.shearY = data.shearY;
  }

  internal void UpdateAppliedTransform()
  {
    this.appliedValid = true;
    Bone parent = this.parent;
    if (parent == null)
    {
      this.ax = this.worldX;
      this.ay = this.worldY;
      this.arotation = MathUtils.Atan2(this.c, this.a) * 57.2957764f;
      this.ascaleX = (float) Math.Sqrt((double) this.a * (double) this.a + (double) this.c * (double) this.c);
      this.ascaleY = (float) Math.Sqrt((double) this.b * (double) this.b + (double) this.d * (double) this.d);
      this.ashearX = 0.0f;
      this.ashearY = MathUtils.Atan2((float) ((double) this.a * (double) this.b + (double) this.c * (double) this.d), (float) ((double) this.a * (double) this.d - (double) this.b * (double) this.c)) * 57.2957764f;
    }
    else
    {
      float a = parent.a;
      float b = parent.b;
      float c = parent.c;
      float d = parent.d;
      float num1 = (float) (1.0 / ((double) a * (double) d - (double) b * (double) c));
      float num2 = this.worldX - parent.worldX;
      float num3 = this.worldY - parent.worldY;
      this.ax = (float) ((double) num2 * (double) d * (double) num1 - (double) num3 * (double) b * (double) num1);
      this.ay = (float) ((double) num3 * (double) a * (double) num1 - (double) num2 * (double) c * (double) num1);
      double num4 = (double) num1 * (double) d;
      float num5 = num1 * a;
      float num6 = num1 * b;
      float num7 = num1 * c;
      float x1 = (float) (num4 * (double) this.a - (double) num6 * (double) this.c);
      float x2 = (float) (num4 * (double) this.b - (double) num6 * (double) this.d);
      float y1 = (float) ((double) num5 * (double) this.c - (double) num7 * (double) this.a);
      float y2 = (float) ((double) num5 * (double) this.d - (double) num7 * (double) this.b);
      this.ashearX = 0.0f;
      this.ascaleX = (float) Math.Sqrt((double) x1 * (double) x1 + (double) y1 * (double) y1);
      if ((double) this.ascaleX > 9.9999997473787516E-05)
      {
        float x3 = (float) ((double) x1 * (double) y2 - (double) x2 * (double) y1);
        this.ascaleY = x3 / this.ascaleX;
        this.ashearY = MathUtils.Atan2((float) ((double) x1 * (double) x2 + (double) y1 * (double) y2), x3) * 57.2957764f;
        this.arotation = MathUtils.Atan2(y1, x1) * 57.2957764f;
      }
      else
      {
        this.ascaleX = 0.0f;
        this.ascaleY = (float) Math.Sqrt((double) x2 * (double) x2 + (double) y2 * (double) y2);
        this.ashearY = 0.0f;
        this.arotation = (float) (90.0 - (double) MathUtils.Atan2(y2, x2) * 57.2957763671875);
      }
    }
  }

  public void WorldToLocal(float worldX, float worldY, out float localX, out float localY)
  {
    float a = this.a;
    float b = this.b;
    float c = this.c;
    float d = this.d;
    float num1 = (float) (1.0 / ((double) a * (double) d - (double) b * (double) c));
    float num2 = worldX - this.worldX;
    float num3 = worldY - this.worldY;
    localX = (float) ((double) num2 * (double) d * (double) num1 - (double) num3 * (double) b * (double) num1);
    localY = (float) ((double) num3 * (double) a * (double) num1 - (double) num2 * (double) c * (double) num1);
  }

  public void LocalToWorld(float localX, float localY, out float worldX, out float worldY)
  {
    worldX = (float) ((double) localX * (double) this.a + (double) localY * (double) this.b) + this.worldX;
    worldY = (float) ((double) localX * (double) this.c + (double) localY * (double) this.d) + this.worldY;
  }

  public float WorldToLocalRotationX
  {
    get
    {
      Bone parent = this.parent;
      if (parent == null)
        return this.arotation;
      float a1 = parent.a;
      float b = parent.b;
      float c1 = parent.c;
      float d = parent.d;
      float a2 = this.a;
      float c2 = this.c;
      return MathUtils.Atan2((float) ((double) a1 * (double) c2 - (double) c1 * (double) a2), (float) ((double) d * (double) a2 - (double) b * (double) c2)) * 57.2957764f;
    }
  }

  public float WorldToLocalRotationY
  {
    get
    {
      Bone parent = this.parent;
      if (parent == null)
        return this.arotation;
      float a = parent.a;
      float b1 = parent.b;
      float c = parent.c;
      float d1 = parent.d;
      float b2 = this.b;
      float d2 = this.d;
      return MathUtils.Atan2((float) ((double) a * (double) d2 - (double) c * (double) b2), (float) ((double) d1 * (double) b2 - (double) b1 * (double) d2)) * 57.2957764f;
    }
  }

  public float WorldToLocalRotation(float worldRotation)
  {
    float num1 = MathUtils.SinDeg(worldRotation);
    float num2 = MathUtils.CosDeg(worldRotation);
    return MathUtils.Atan2((float) ((double) this.a * (double) num1 - (double) this.c * (double) num2), (float) ((double) this.d * (double) num2 - (double) this.b * (double) num1)) * 57.2957764f + this.rotation - this.shearX;
  }

  public float LocalToWorldRotation(float localRotation)
  {
    localRotation -= this.rotation - this.shearX;
    float num1 = MathUtils.SinDeg(localRotation);
    float num2 = MathUtils.CosDeg(localRotation);
    return MathUtils.Atan2((float) ((double) num2 * (double) this.c + (double) num1 * (double) this.d), (float) ((double) num2 * (double) this.a + (double) num1 * (double) this.b)) * 57.2957764f;
  }

  public void RotateWorld(float degrees)
  {
    float a = this.a;
    float b = this.b;
    float c = this.c;
    float d = this.d;
    float num1 = MathUtils.CosDeg(degrees);
    float num2 = MathUtils.SinDeg(degrees);
    this.a = (float) ((double) num1 * (double) a - (double) num2 * (double) c);
    this.b = (float) ((double) num1 * (double) b - (double) num2 * (double) d);
    this.c = (float) ((double) num2 * (double) a + (double) num1 * (double) c);
    this.d = (float) ((double) num2 * (double) b + (double) num1 * (double) d);
    this.appliedValid = false;
  }

  public override string ToString() => this.data.name;
}
