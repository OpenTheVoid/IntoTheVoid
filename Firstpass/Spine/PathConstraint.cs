// Decompiled with JetBrains decompiler
// Type: Spine.PathConstraint
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class PathConstraint : IConstraint, IUpdatable
{
  private const int NONE = -1;
  private const int BEFORE = -2;
  private const int AFTER = -3;
  private const float Epsilon = 1E-05f;
  internal PathConstraintData data;
  internal ExposedList<Bone> bones;
  internal Slot target;
  internal float position;
  internal float spacing;
  internal float rotateMix;
  internal float translateMix;
  internal ExposedList<float> spaces = new ExposedList<float>();
  internal ExposedList<float> positions = new ExposedList<float>();
  internal ExposedList<float> world = new ExposedList<float>();
  internal ExposedList<float> curves = new ExposedList<float>();
  internal ExposedList<float> lengths = new ExposedList<float>();
  internal float[] segments = new float[10];

  public PathConstraint(PathConstraintData data, Skeleton skeleton)
  {
    if (data == null)
      throw new ArgumentNullException(nameof (data), "data cannot be null.");
    if (skeleton == null)
      throw new ArgumentNullException(nameof (skeleton), "skeleton cannot be null.");
    this.data = data;
    this.bones = new ExposedList<Bone>(data.Bones.Count);
    foreach (BoneData bone in data.bones)
      this.bones.Add(skeleton.FindBone(bone.name));
    this.target = skeleton.FindSlot(data.target.name);
    this.position = data.position;
    this.spacing = data.spacing;
    this.rotateMix = data.rotateMix;
    this.translateMix = data.translateMix;
  }

  public PathConstraint(PathConstraint constraint, Skeleton skeleton)
  {
    if (constraint == null)
      throw new ArgumentNullException("constraint cannot be null.");
    if (skeleton == null)
      throw new ArgumentNullException("skeleton cannot be null.");
    this.data = constraint.data;
    this.bones = new ExposedList<Bone>(constraint.Bones.Count);
    foreach (Bone bone in constraint.Bones)
      this.bones.Add(skeleton.Bones.Items[bone.data.index]);
    this.target = skeleton.slots.Items[constraint.target.data.index];
    this.position = constraint.position;
    this.spacing = constraint.spacing;
    this.rotateMix = constraint.rotateMix;
    this.translateMix = constraint.translateMix;
  }

  public void Apply() => this.Update();

  public void Update()
  {
    if (!(this.target.Attachment is PathAttachment attachment))
      return;
    float rotateMix = this.rotateMix;
    float translateMix = this.translateMix;
    int num1 = (double) translateMix > 0.0 ? 1 : 0;
    bool flag1 = (double) rotateMix > 0.0;
    if (num1 == 0 && !flag1)
      return;
    PathConstraintData data = this.data;
    bool percentSpacing = data.spacingMode == SpacingMode.Percent;
    RotateMode rotateMode = data.rotateMode;
    bool tangents = rotateMode == RotateMode.Tangent;
    bool flag2 = rotateMode == RotateMode.ChainScale;
    int count = this.bones.Count;
    int num2 = tangents ? count : count + 1;
    Bone[] items = this.bones.Items;
    ExposedList<float> exposedList1 = this.spaces.Resize(num2);
    ExposedList<float> exposedList2 = (ExposedList<float>) null;
    float spacing = this.spacing;
    if (flag2 || !percentSpacing)
    {
      if (flag2)
        exposedList2 = this.lengths.Resize(count);
      bool flag3 = data.spacingMode == SpacingMode.Length;
      int index = 0;
      int num3 = num2 - 1;
      while (index < num3)
      {
        Bone bone = items[index];
        float length = bone.data.length;
        if ((double) length < 9.9999997473787516E-06)
        {
          if (flag2)
            exposedList2.Items[index] = 0.0f;
          exposedList1.Items[++index] = 0.0f;
        }
        else if (percentSpacing)
        {
          if (flag2)
          {
            double num4 = (double) length * (double) bone.a;
            float num5 = length * bone.c;
            float num6 = (float) Math.Sqrt(num4 * num4 + (double) num5 * (double) num5);
            exposedList2.Items[index] = num6;
          }
          exposedList1.Items[++index] = spacing;
        }
        else
        {
          double num7 = (double) length * (double) bone.a;
          float num8 = length * bone.c;
          float num9 = (float) Math.Sqrt(num7 * num7 + (double) num8 * (double) num8);
          if (flag2)
            exposedList2.Items[index] = num9;
          exposedList1.Items[++index] = (flag3 ? length + spacing : spacing) * num9 / length;
        }
      }
    }
    else
    {
      for (int index = 1; index < num2; ++index)
        exposedList1.Items[index] = spacing;
    }
    float[] worldPositions = this.ComputeWorldPositions(attachment, num2, tangents, data.positionMode == PositionMode.Percent, percentSpacing);
    float num10 = worldPositions[0];
    float num11 = worldPositions[1];
    float offsetRotation = data.offsetRotation;
    bool flag4;
    if ((double) offsetRotation == 0.0)
    {
      flag4 = rotateMode == RotateMode.Chain;
    }
    else
    {
      flag4 = false;
      Bone bone = this.target.bone;
      offsetRotation *= (double) bone.a * (double) bone.d - (double) bone.b * (double) bone.c > 0.0 ? (float) Math.PI / 180f : -1f * (float) Math.PI / 180f;
    }
    int index1 = 0;
    int index2 = 3;
    while (index1 < count)
    {
      Bone bone = items[index1];
      bone.worldX += (num10 - bone.worldX) * translateMix;
      bone.worldY += (num11 - bone.worldY) * translateMix;
      float num12 = worldPositions[index2];
      double num13 = (double) worldPositions[index2 + 1];
      float x = num12 - num10;
      float y = (float) num13 - num11;
      if (flag2)
      {
        float num14 = exposedList2.Items[index1];
        if ((double) num14 >= 9.9999997473787516E-06)
        {
          float num15 = (float) ((Math.Sqrt((double) x * (double) x + (double) y * (double) y) / (double) num14 - 1.0) * (double) rotateMix + 1.0);
          bone.a *= num15;
          bone.c *= num15;
        }
      }
      num10 = num12;
      num11 = (float) num13;
      if (flag1)
      {
        float a = bone.a;
        float b = bone.b;
        float c = bone.c;
        float d = bone.d;
        float radians1 = (!tangents ? ((double) exposedList1.Items[index1 + 1] >= 9.9999997473787516E-06 ? MathUtils.Atan2(y, x) : worldPositions[index2 + 2]) : worldPositions[index2 - 1]) - MathUtils.Atan2(c, a);
        if (flag4)
        {
          float num16 = MathUtils.Cos(radians1);
          float num17 = MathUtils.Sin(radians1);
          float length = bone.data.length;
          num10 += (length * (float) ((double) num16 * (double) a - (double) num17 * (double) c) - x) * rotateMix;
          num11 += (length * (float) ((double) num17 * (double) a + (double) num16 * (double) c) - y) * rotateMix;
        }
        else
          radians1 += offsetRotation;
        if ((double) radians1 > 3.1415927410125732)
          radians1 -= 6.28318548f;
        else if ((double) radians1 < -3.1415927410125732)
          radians1 += 6.28318548f;
        float radians2 = radians1 * rotateMix;
        float num18 = MathUtils.Cos(radians2);
        float num19 = MathUtils.Sin(radians2);
        bone.a = (float) ((double) num18 * (double) a - (double) num19 * (double) c);
        bone.b = (float) ((double) num18 * (double) b - (double) num19 * (double) d);
        bone.c = (float) ((double) num19 * (double) a + (double) num18 * (double) c);
        bone.d = (float) ((double) num19 * (double) b + (double) num18 * (double) d);
      }
      bone.appliedValid = false;
      ++index1;
      index2 += 3;
    }
  }

  private float[] ComputeWorldPositions(
    PathAttachment path,
    int spacesCount,
    bool tangents,
    bool percentPosition,
    bool percentSpacing)
  {
    Slot target = this.target;
    float position = this.position;
    float[] items1 = this.spaces.Items;
    float[] items2 = this.positions.Resize(spacesCount * 3 + 2).Items;
    bool closed = path.Closed;
    int worldVerticesLength = path.WorldVerticesLength;
    int newSize = worldVerticesLength / 6;
    int num1 = -1;
    if (!path.ConstantSpeed)
    {
      float[] lengths = path.Lengths;
      int index1 = newSize - (closed ? 1 : 2);
      float num2 = lengths[index1];
      if (percentPosition)
        position *= num2;
      if (percentSpacing)
      {
        for (int index2 = 1; index2 < spacesCount; ++index2)
          items1[index2] *= num2;
      }
      float[] items3 = this.world.Resize(8).Items;
      int index3 = 0;
      int o = 0;
      int index4 = 0;
      while (index3 < spacesCount)
      {
        float num3 = items1[index3];
        position += num3;
        float p1 = position;
        if (closed)
        {
          p1 %= num2;
          if ((double) p1 < 0.0)
            p1 += num2;
          index4 = 0;
        }
        else
        {
          if ((double) p1 < 0.0)
          {
            if (num1 != -2)
            {
              num1 = -2;
              path.ComputeWorldVertices(target, 2, 4, items3, 0);
            }
            PathConstraint.AddBeforePosition(p1, items3, 0, items2, o);
            goto label_30;
          }
          if ((double) p1 > (double) num2)
          {
            if (num1 != -3)
            {
              num1 = -3;
              path.ComputeWorldVertices(target, worldVerticesLength - 6, 4, items3, 0);
            }
            PathConstraint.AddAfterPosition(p1 - num2, items3, 0, items2, o);
            goto label_30;
          }
        }
        float num4;
        while (true)
        {
          num4 = lengths[index4];
          if ((double) p1 > (double) num4)
            ++index4;
          else
            break;
        }
        float p2;
        if (index4 == 0)
        {
          p2 = p1 / num4;
        }
        else
        {
          float num5 = lengths[index4 - 1];
          p2 = (float) (((double) p1 - (double) num5) / ((double) num4 - (double) num5));
        }
        if (index4 != num1)
        {
          num1 = index4;
          if (closed && index4 == index1)
          {
            path.ComputeWorldVertices(target, worldVerticesLength - 4, 4, items3, 0);
            path.ComputeWorldVertices(target, 0, 4, items3, 4);
          }
          else
            path.ComputeWorldVertices(target, index4 * 6 + 2, 8, items3, 0);
        }
        PathConstraint.AddCurvePosition(p2, items3[0], items3[1], items3[2], items3[3], items3[4], items3[5], items3[6], items3[7], items2, o, tangents || index3 > 0 && (double) num3 < 9.9999997473787516E-06);
label_30:
        ++index3;
        o += 3;
      }
      return items2;
    }
    int num6;
    float[] items4;
    if (closed)
    {
      num6 = worldVerticesLength + 2;
      items4 = this.world.Resize(num6).Items;
      path.ComputeWorldVertices(target, 2, num6 - 4, items4, 0);
      path.ComputeWorldVertices(target, 0, 2, items4, num6 - 4);
      items4[num6 - 2] = items4[0];
      items4[num6 - 1] = items4[1];
    }
    else
    {
      --newSize;
      num6 = worldVerticesLength - 4;
      items4 = this.world.Resize(num6).Items;
      path.ComputeWorldVertices(target, 2, num6, items4, 0);
    }
    float[] items5 = this.curves.Resize(newSize).Items;
    float num7 = 0.0f;
    float x1 = items4[0];
    float y1 = items4[1];
    float cx1 = 0.0f;
    float cy1 = 0.0f;
    float cx2 = 0.0f;
    float cy2 = 0.0f;
    float x2 = 0.0f;
    float y2 = 0.0f;
    int index5 = 0;
    int index6 = 2;
    while (index5 < newSize)
    {
      cx1 = items4[index6];
      cy1 = items4[index6 + 1];
      cx2 = items4[index6 + 2];
      cy2 = items4[index6 + 3];
      x2 = items4[index6 + 4];
      y2 = items4[index6 + 5];
      float num8 = (float) (((double) x1 - (double) cx1 * 2.0 + (double) cx2) * (3.0 / 16.0));
      float num9 = (float) (((double) y1 - (double) cy1 * 2.0 + (double) cy2) * (3.0 / 16.0));
      float num10 = (float) ((((double) cx1 - (double) cx2) * 3.0 - (double) x1 + (double) x2) * (3.0 / 32.0));
      float num11 = (float) ((((double) cy1 - (double) cy2) * 3.0 - (double) y1 + (double) y2) * (3.0 / 32.0));
      float num12 = num8 * 2f + num10;
      float num13 = num9 * 2f + num11;
      float num14 = (float) (((double) cx1 - (double) x1) * 0.75 + (double) num8 + (double) num10 * 0.1666666716337204);
      float num15 = (float) (((double) cy1 - (double) y1) * 0.75 + (double) num9 + (double) num11 * 0.1666666716337204);
      float num16 = num7 + (float) Math.Sqrt((double) num14 * (double) num14 + (double) num15 * (double) num15);
      float num17 = num14 + num12;
      float num18 = num15 + num13;
      float num19 = num12 + num10;
      float num20 = num13 + num11;
      float num21 = num16 + (float) Math.Sqrt((double) num17 * (double) num17 + (double) num18 * (double) num18);
      float num22 = num17 + num19;
      float num23 = num18 + num20;
      float num24 = num21 + (float) Math.Sqrt((double) num22 * (double) num22 + (double) num23 * (double) num23);
      float num25 = num22 + (num19 + num10);
      float num26 = num23 + (num20 + num11);
      num7 = num24 + (float) Math.Sqrt((double) num25 * (double) num25 + (double) num26 * (double) num26);
      items5[index5] = num7;
      x1 = x2;
      y1 = y2;
      ++index5;
      index6 += 6;
    }
    float num27 = !percentPosition ? position * (num7 / path.lengths[newSize - 1]) : position * num7;
    if (percentSpacing)
    {
      for (int index7 = 1; index7 < spacesCount; ++index7)
        items1[index7] *= num7;
    }
    float[] segments = this.segments;
    float num28 = 0.0f;
    int index8 = 0;
    int o1 = 0;
    int index9 = 0;
    int index10 = 0;
    while (index8 < spacesCount)
    {
      float num29 = items1[index8];
      num27 += num29;
      float p = num27;
      if (closed)
      {
        p %= num7;
        if ((double) p < 0.0)
          p += num7;
        index9 = 0;
      }
      else
      {
        if ((double) p < 0.0)
        {
          PathConstraint.AddBeforePosition(p, items4, 0, items2, o1);
          goto label_69;
        }
        if ((double) p > (double) num7)
        {
          PathConstraint.AddAfterPosition(p - num7, items4, num6 - 4, items2, o1);
          goto label_69;
        }
      }
      float num30;
      while (true)
      {
        num30 = items5[index9];
        if ((double) p > (double) num30)
          ++index9;
        else
          break;
      }
      float num31;
      if (index9 == 0)
      {
        num31 = p / num30;
      }
      else
      {
        float num32 = items5[index9 - 1];
        num31 = (float) (((double) p - (double) num32) / ((double) num30 - (double) num32));
      }
      if (index9 != num1)
      {
        num1 = index9;
        int index11 = index9 * 6;
        x1 = items4[index11];
        y1 = items4[index11 + 1];
        cx1 = items4[index11 + 2];
        cy1 = items4[index11 + 3];
        cx2 = items4[index11 + 4];
        cy2 = items4[index11 + 5];
        x2 = items4[index11 + 6];
        y2 = items4[index11 + 7];
        float num33 = (float) (((double) x1 - (double) cx1 * 2.0 + (double) cx2) * 0.029999999329447746);
        float num34 = (float) (((double) y1 - (double) cy1 * 2.0 + (double) cy2) * 0.029999999329447746);
        float num35 = (float) ((((double) cx1 - (double) cx2) * 3.0 - (double) x1 + (double) x2) * (3.0 / 500.0));
        float num36 = (float) ((((double) cy1 - (double) cy2) * 3.0 - (double) y1 + (double) y2) * (3.0 / 500.0));
        float num37 = num33 * 2f + num35;
        float num38 = num34 * 2f + num36;
        float num39 = (float) (((double) cx1 - (double) x1) * 0.30000001192092896 + (double) num33 + (double) num35 * 0.1666666716337204);
        float num40 = (float) (((double) cy1 - (double) y1) * 0.30000001192092896 + (double) num34 + (double) num36 * 0.1666666716337204);
        float num41 = (float) Math.Sqrt((double) num39 * (double) num39 + (double) num40 * (double) num40);
        segments[0] = num41;
        for (int index12 = 1; index12 < 8; ++index12)
        {
          num39 += num37;
          num40 += num38;
          num37 += num35;
          num38 += num36;
          num41 += (float) Math.Sqrt((double) num39 * (double) num39 + (double) num40 * (double) num40);
          segments[index12] = num41;
        }
        float num42 = num39 + num37;
        float num43 = num40 + num38;
        float num44 = num41 + (float) Math.Sqrt((double) num42 * (double) num42 + (double) num43 * (double) num43);
        segments[8] = num44;
        float num45 = num42 + (num37 + num35);
        float num46 = num43 + (num38 + num36);
        num28 = num44 + (float) Math.Sqrt((double) num45 * (double) num45 + (double) num46 * (double) num46);
        segments[9] = num28;
        index10 = 0;
      }
      float num47 = num31 * num28;
      float num48;
      while (true)
      {
        num48 = segments[index10];
        if ((double) num47 > (double) num48)
          ++index10;
        else
          break;
      }
      float num49;
      if (index10 == 0)
      {
        num49 = num47 / num48;
      }
      else
      {
        float num50 = segments[index10 - 1];
        num49 = (float) index10 + (float) (((double) num47 - (double) num50) / ((double) num48 - (double) num50));
      }
      PathConstraint.AddCurvePosition(num49 * 0.1f, x1, y1, cx1, cy1, cx2, cy2, x2, y2, items2, o1, tangents || index8 > 0 && (double) num29 < 9.9999997473787516E-06);
label_69:
      ++index8;
      o1 += 3;
    }
    return items2;
  }

  private static void AddBeforePosition(float p, float[] temp, int i, float[] output, int o)
  {
    float num1 = temp[i];
    float num2 = temp[i + 1];
    float x = temp[i + 2] - num1;
    float radians = MathUtils.Atan2(temp[i + 3] - num2, x);
    output[o] = num1 + p * MathUtils.Cos(radians);
    output[o + 1] = num2 + p * MathUtils.Sin(radians);
    output[o + 2] = radians;
  }

  private static void AddAfterPosition(float p, float[] temp, int i, float[] output, int o)
  {
    float num1 = temp[i + 2];
    float num2 = temp[i + 3];
    float x = num1 - temp[i];
    float radians = MathUtils.Atan2(num2 - temp[i + 1], x);
    output[o] = num1 + p * MathUtils.Cos(radians);
    output[o + 1] = num2 + p * MathUtils.Sin(radians);
    output[o + 2] = radians;
  }

  private static void AddCurvePosition(
    float p,
    float x1,
    float y1,
    float cx1,
    float cy1,
    float cx2,
    float cy2,
    float x2,
    float y2,
    float[] output,
    int o,
    bool tangents)
  {
    if ((double) p < 9.9999997473787516E-06 || float.IsNaN(p))
    {
      output[o] = x1;
      output[o + 1] = y1;
      output[o + 2] = (float) Math.Atan2((double) cy1 - (double) y1, (double) cx1 - (double) x1);
    }
    else
    {
      float num1 = p * p;
      float num2 = num1 * p;
      float num3 = 1f - p;
      float num4 = num3 * num3;
      float num5 = num4 * num3;
      float num6 = num3 * p;
      float num7 = num6 * 3f;
      float num8 = num3 * num7;
      float num9 = num7 * p;
      float num10 = (float) ((double) x1 * (double) num5 + (double) cx1 * (double) num8 + (double) cx2 * (double) num9 + (double) x2 * (double) num2);
      float num11 = (float) ((double) y1 * (double) num5 + (double) cy1 * (double) num8 + (double) cy2 * (double) num9 + (double) y2 * (double) num2);
      output[o] = num10;
      output[o + 1] = num11;
      if (!tangents)
        return;
      if ((double) p < 1.0 / 1000.0)
        output[o + 2] = (float) Math.Atan2((double) cy1 - (double) y1, (double) cx1 - (double) x1);
      else
        output[o + 2] = (float) Math.Atan2((double) num11 - ((double) y1 * (double) num4 + (double) cy1 * (double) num6 * 2.0 + (double) cy2 * (double) num1), (double) num10 - ((double) x1 * (double) num4 + (double) cx1 * (double) num6 * 2.0 + (double) cx2 * (double) num1));
    }
  }

  public int Order => this.data.order;

  public float Position
  {
    get => this.position;
    set => this.position = value;
  }

  public float Spacing
  {
    get => this.spacing;
    set => this.spacing = value;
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

  public ExposedList<Bone> Bones => this.bones;

  public Slot Target
  {
    get => this.target;
    set => this.target = value;
  }

  public PathConstraintData Data => this.data;

  public override string ToString() => this.data.name;
}
