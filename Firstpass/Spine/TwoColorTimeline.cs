// Decompiled with JetBrains decompiler
// Type: Spine.TwoColorTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class TwoColorTimeline : CurveTimeline, ISlotTimeline
{
  public const int ENTRIES = 8;
  protected const int PREV_TIME = -8;
  protected const int PREV_R = -7;
  protected const int PREV_G = -6;
  protected const int PREV_B = -5;
  protected const int PREV_A = -4;
  protected const int PREV_R2 = -3;
  protected const int PREV_G2 = -2;
  protected const int PREV_B2 = -1;
  protected const int R = 1;
  protected const int G = 2;
  protected const int B = 3;
  protected const int A = 4;
  protected const int R2 = 5;
  protected const int G2 = 6;
  protected const int B2 = 7;
  internal int slotIndex;
  internal float[] frames;

  public TwoColorTimeline(int frameCount)
    : base(frameCount)
  {
    this.frames = new float[frameCount * 8];
  }

  public override int PropertyId => 234881024 /*0x0E000000*/ + this.slotIndex;

  public int SlotIndex
  {
    set
    {
      this.slotIndex = value >= 0 ? value : throw new ArgumentOutOfRangeException("index must be >= 0.");
    }
    get => this.slotIndex;
  }

  public float[] Frames => this.frames;

  public void SetFrame(
    int frameIndex,
    float time,
    float r,
    float g,
    float b,
    float a,
    float r2,
    float g2,
    float b2)
  {
    frameIndex *= 8;
    this.frames[frameIndex] = time;
    this.frames[frameIndex + 1] = r;
    this.frames[frameIndex + 2] = g;
    this.frames[frameIndex + 3] = b;
    this.frames[frameIndex + 4] = a;
    this.frames[frameIndex + 5] = r2;
    this.frames[frameIndex + 6] = g2;
    this.frames[frameIndex + 7] = b2;
  }

  public override void Apply(
    Skeleton skeleton,
    float lastTime,
    float time,
    ExposedList<Event> firedEvents,
    float alpha,
    MixBlend blend,
    MixDirection direction)
  {
    Slot slot = skeleton.slots.Items[this.slotIndex];
    float[] frames = this.frames;
    if ((double) time < (double) frames[0])
    {
      SlotData data = slot.data;
      if (blend != MixBlend.Setup)
      {
        if (blend != MixBlend.First)
          return;
        slot.r += (slot.r - data.r) * alpha;
        slot.g += (slot.g - data.g) * alpha;
        slot.b += (slot.b - data.b) * alpha;
        slot.a += (slot.a - data.a) * alpha;
        slot.r2 += (slot.r2 - data.r2) * alpha;
        slot.g2 += (slot.g2 - data.g2) * alpha;
        slot.b2 += (slot.b2 - data.b2) * alpha;
      }
      else
      {
        slot.r = data.r;
        slot.g = data.g;
        slot.b = data.b;
        slot.a = data.a;
        slot.r2 = data.r2;
        slot.g2 = data.g2;
        slot.b2 = data.b2;
      }
    }
    else
    {
      float num1;
      float num2;
      float num3;
      float num4;
      float num5;
      float num6;
      float num7;
      if ((double) time >= (double) frames[frames.Length - 8])
      {
        int length = frames.Length;
        num1 = frames[length - 7];
        num2 = frames[length - 6];
        num3 = frames[length - 5];
        num4 = frames[length - 4];
        num5 = frames[length - 3];
        num6 = frames[length - 2];
        num7 = frames[length - 1];
      }
      else
      {
        int index = Animation.BinarySearch(frames, time, 8);
        float num8 = frames[index - 7];
        float num9 = frames[index - 6];
        float num10 = frames[index - 5];
        float num11 = frames[index - 4];
        float num12 = frames[index - 3];
        float num13 = frames[index - 2];
        float num14 = frames[index - 1];
        float num15 = frames[index];
        float curvePercent = this.GetCurvePercent(index / 8 - 1, (float) (1.0 - ((double) time - (double) num15) / ((double) frames[index - 8] - (double) num15)));
        num1 = num8 + (frames[index + 1] - num8) * curvePercent;
        num2 = num9 + (frames[index + 2] - num9) * curvePercent;
        num3 = num10 + (frames[index + 3] - num10) * curvePercent;
        num4 = num11 + (frames[index + 4] - num11) * curvePercent;
        num5 = num12 + (frames[index + 5] - num12) * curvePercent;
        num6 = num13 + (frames[index + 6] - num13) * curvePercent;
        num7 = num14 + (frames[index + 7] - num14) * curvePercent;
      }
      if ((double) alpha == 1.0)
      {
        slot.r = num1;
        slot.g = num2;
        slot.b = num3;
        slot.a = num4;
        slot.r2 = num5;
        slot.g2 = num6;
        slot.b2 = num7;
      }
      else
      {
        float r;
        float g;
        float b;
        float a;
        float r2;
        float g2;
        float b2;
        if (blend == MixBlend.Setup)
        {
          r = slot.data.r;
          g = slot.data.g;
          b = slot.data.b;
          a = slot.data.a;
          r2 = slot.data.r2;
          g2 = slot.data.g2;
          b2 = slot.data.b2;
        }
        else
        {
          r = slot.r;
          g = slot.g;
          b = slot.b;
          a = slot.a;
          r2 = slot.r2;
          g2 = slot.g2;
          b2 = slot.b2;
        }
        slot.r = r + (num1 - r) * alpha;
        slot.g = g + (num2 - g) * alpha;
        slot.b = b + (num3 - b) * alpha;
        slot.a = a + (num4 - a) * alpha;
        slot.r2 = r2 + (num5 - r2) * alpha;
        slot.g2 = g2 + (num6 - g2) * alpha;
        slot.b2 = b2 + (num7 - b2) * alpha;
      }
    }
  }
}
