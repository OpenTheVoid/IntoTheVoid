// Decompiled with JetBrains decompiler
// Type: Spine.CurveTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public abstract class CurveTimeline : Timeline
{
  protected const float LINEAR = 0.0f;
  protected const float STEPPED = 1f;
  protected const float BEZIER = 2f;
  protected const int BEZIER_SIZE = 19;
  internal float[] curves;

  public int FrameCount => this.curves.Length / 19 + 1;

  public CurveTimeline(int frameCount)
  {
    this.curves = frameCount > 0 ? new float[(frameCount - 1) * 19] : throw new ArgumentOutOfRangeException("frameCount must be > 0: ");
  }

  public abstract void Apply(
    Skeleton skeleton,
    float lastTime,
    float time,
    ExposedList<Event> firedEvents,
    float alpha,
    MixBlend blend,
    MixDirection direction);

  public abstract int PropertyId { get; }

  public void SetLinear(int frameIndex) => this.curves[frameIndex * 19] = 0.0f;

  public void SetStepped(int frameIndex) => this.curves[frameIndex * 19] = 1f;

  public float GetCurveType(int frameIndex)
  {
    int index = frameIndex * 19;
    if (index == this.curves.Length)
      return 0.0f;
    float curve = this.curves[index];
    if ((double) curve == 0.0)
      return 0.0f;
    return (double) curve == 1.0 ? 1f : 2f;
  }

  public void SetCurve(int frameIndex, float cx1, float cy1, float cx2, float cy2)
  {
    float num1 = (float) ((-(double) cx1 * 2.0 + (double) cx2) * 0.029999999329447746);
    float num2 = (float) ((-(double) cy1 * 2.0 + (double) cy2) * 0.029999999329447746);
    float num3 = (float) ((((double) cx1 - (double) cx2) * 3.0 + 1.0) * (3.0 / 500.0));
    float num4 = (float) ((((double) cy1 - (double) cy2) * 3.0 + 1.0) * (3.0 / 500.0));
    float num5 = num1 * 2f + num3;
    float num6 = num2 * 2f + num4;
    float num7 = (float) ((double) cx1 * 0.30000001192092896 + (double) num1 + (double) num3 * 0.1666666716337204);
    float num8 = (float) ((double) cy1 * 0.30000001192092896 + (double) num2 + (double) num4 * 0.1666666716337204);
    int num9 = frameIndex * 19;
    float[] curves = this.curves;
    float[] numArray = curves;
    int index1 = num9;
    int index2 = index1 + 1;
    numArray[index1] = 2f;
    float num10 = num7;
    float num11 = num8;
    for (int index3 = index2 + 19 - 1; index2 < index3; index2 += 2)
    {
      curves[index2] = num10;
      curves[index2 + 1] = num11;
      num7 += num5;
      num8 += num6;
      num5 += num3;
      num6 += num4;
      num10 += num7;
      num11 += num8;
    }
  }

  public float GetCurvePercent(int frameIndex, float percent)
  {
    percent = MathUtils.Clamp(percent, 0.0f, 1f);
    float[] curves = this.curves;
    int index1 = frameIndex * 19;
    float num1 = curves[index1];
    if ((double) num1 == 0.0)
      return percent;
    if ((double) num1 == 1.0)
      return 0.0f;
    int index2 = index1 + 1;
    float num2 = 0.0f;
    int num3 = index2;
    for (int index3 = index2 + 19 - 1; index2 < index3; index2 += 2)
    {
      num2 = curves[index2];
      if ((double) num2 >= (double) percent)
      {
        if (index2 == num3)
          return curves[index2 + 1] * percent / num2;
        float num4 = curves[index2 - 2];
        float num5 = curves[index2 - 1];
        return num5 + (float) (((double) curves[index2 + 1] - (double) num5) * ((double) percent - (double) num4) / ((double) num2 - (double) num4));
      }
    }
    float num6 = curves[index2 - 1];
    return num6 + (float) ((1.0 - (double) num6) * ((double) percent - (double) num2) / (1.0 - (double) num2));
  }
}
