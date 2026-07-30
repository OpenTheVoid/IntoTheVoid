// Decompiled with JetBrains decompiler
// Type: Spine.RotateTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class RotateTimeline : CurveTimeline, IBoneTimeline
{
  public const int ENTRIES = 2;
  internal const int PREV_TIME = -2;
  internal const int PREV_ROTATION = -1;
  internal const int ROTATION = 1;
  internal int boneIndex;
  internal float[] frames;

  public RotateTimeline(int frameCount)
    : base(frameCount)
  {
    this.frames = new float[frameCount << 1];
  }

  public override int PropertyId => this.boneIndex;

  public int BoneIndex
  {
    set
    {
      this.boneIndex = value >= 0 ? value : throw new ArgumentOutOfRangeException("index must be >= 0.");
    }
    get => this.boneIndex;
  }

  public float[] Frames
  {
    get => this.frames;
    set => this.frames = value;
  }

  public void SetFrame(int frameIndex, float time, float degrees)
  {
    frameIndex <<= 1;
    this.frames[frameIndex] = time;
    this.frames[frameIndex + 1] = degrees;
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
    Bone bone = skeleton.bones.Items[this.boneIndex];
    float[] frames = this.frames;
    if ((double) time < (double) frames[0])
    {
      if (blend != MixBlend.Setup)
      {
        if (blend != MixBlend.First)
          return;
        float num = bone.data.rotation - bone.rotation;
        bone.rotation += (num - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num / 360.0)) * 360)) * alpha;
      }
      else
        bone.rotation = bone.data.rotation;
    }
    else if ((double) time >= (double) frames[frames.Length - 2])
    {
      float num1 = frames[frames.Length - 1];
      switch (blend)
      {
        case MixBlend.Setup:
          bone.rotation = bone.data.rotation + num1 * alpha;
          break;
        case MixBlend.First:
        case MixBlend.Replace:
          float num2 = num1 + (bone.data.rotation - bone.rotation);
          num1 = num2 - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num2 / 360.0)) * 360);
          goto case MixBlend.Add;
        case MixBlend.Add:
          bone.rotation += num1 * alpha;
          break;
      }
    }
    else
    {
      int index = Animation.BinarySearch(frames, time, 2);
      float num3 = frames[index - 1];
      float num4 = frames[index];
      float curvePercent = this.GetCurvePercent((index >> 1) - 1, (float) (1.0 - ((double) time - (double) num4) / ((double) frames[index - 2] - (double) num4)));
      float num5 = frames[index + 1] - num3;
      float num6 = num3 + (num5 - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num5 / 360.0)) * 360)) * curvePercent;
      switch (blend)
      {
        case MixBlend.Setup:
          bone.rotation = bone.data.rotation + (num6 - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num6 / 360.0)) * 360)) * alpha;
          break;
        case MixBlend.First:
        case MixBlend.Replace:
          num6 += bone.data.rotation - bone.rotation;
          goto case MixBlend.Add;
        case MixBlend.Add:
          bone.rotation += (num6 - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num6 / 360.0)) * 360)) * alpha;
          break;
      }
    }
  }
}
