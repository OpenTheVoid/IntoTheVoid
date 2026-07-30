// Decompiled with JetBrains decompiler
// Type: Spine.ColorTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class ColorTimeline : CurveTimeline, ISlotTimeline
{
  public const int ENTRIES = 5;
  protected const int PREV_TIME = -5;
  protected const int PREV_R = -4;
  protected const int PREV_G = -3;
  protected const int PREV_B = -2;
  protected const int PREV_A = -1;
  protected const int R = 1;
  protected const int G = 2;
  protected const int B = 3;
  protected const int A = 4;
  internal int slotIndex;
  internal float[] frames;

  public ColorTimeline(int frameCount)
    : base(frameCount)
  {
    this.frames = new float[frameCount * 5];
  }

  public override int PropertyId => 83886080 /*0x05000000*/ + this.slotIndex;

  public int SlotIndex
  {
    set
    {
      this.slotIndex = value >= 0 ? value : throw new ArgumentOutOfRangeException("index must be >= 0.");
    }
    get => this.slotIndex;
  }

  public float[] Frames
  {
    get => this.frames;
    set => this.frames = value;
  }

  public void SetFrame(int frameIndex, float time, float r, float g, float b, float a)
  {
    frameIndex *= 5;
    this.frames[frameIndex] = time;
    this.frames[frameIndex + 1] = r;
    this.frames[frameIndex + 2] = g;
    this.frames[frameIndex + 3] = b;
    this.frames[frameIndex + 4] = a;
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
        slot.r += (data.r - slot.r) * alpha;
        slot.g += (data.g - slot.g) * alpha;
        slot.b += (data.b - slot.b) * alpha;
        slot.a += (data.a - slot.a) * alpha;
      }
      else
      {
        slot.r = data.r;
        slot.g = data.g;
        slot.b = data.b;
        slot.a = data.a;
      }
    }
    else
    {
      float num1;
      float num2;
      float num3;
      float num4;
      if ((double) time >= (double) frames[frames.Length - 5])
      {
        int length = frames.Length;
        num1 = frames[length - 4];
        num2 = frames[length - 3];
        num3 = frames[length - 2];
        num4 = frames[length - 1];
      }
      else
      {
        int index = Animation.BinarySearch(frames, time, 5);
        float num5 = frames[index - 4];
        float num6 = frames[index - 3];
        float num7 = frames[index - 2];
        float num8 = frames[index - 1];
        float num9 = frames[index];
        float curvePercent = this.GetCurvePercent(index / 5 - 1, (float) (1.0 - ((double) time - (double) num9) / ((double) frames[index - 5] - (double) num9)));
        num1 = num5 + (frames[index + 1] - num5) * curvePercent;
        num2 = num6 + (frames[index + 2] - num6) * curvePercent;
        num3 = num7 + (frames[index + 3] - num7) * curvePercent;
        num4 = num8 + (frames[index + 4] - num8) * curvePercent;
      }
      if ((double) alpha == 1.0)
      {
        slot.r = num1;
        slot.g = num2;
        slot.b = num3;
        slot.a = num4;
      }
      else
      {
        float r;
        float g;
        float b;
        float a;
        if (blend == MixBlend.Setup)
        {
          r = slot.data.r;
          g = slot.data.g;
          b = slot.data.b;
          a = slot.data.a;
        }
        else
        {
          r = slot.r;
          g = slot.g;
          b = slot.b;
          a = slot.a;
        }
        slot.r = r + (num1 - r) * alpha;
        slot.g = g + (num2 - g) * alpha;
        slot.b = b + (num3 - b) * alpha;
        slot.a = a + (num4 - a) * alpha;
      }
    }
  }
}
