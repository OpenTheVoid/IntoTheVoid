// Decompiled with JetBrains decompiler
// Type: Spine.TranslateTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class TranslateTimeline : CurveTimeline, IBoneTimeline
{
  public const int ENTRIES = 3;
  protected const int PREV_TIME = -3;
  protected const int PREV_X = -2;
  protected const int PREV_Y = -1;
  protected const int X = 1;
  protected const int Y = 2;
  internal int boneIndex;
  internal float[] frames;

  public TranslateTimeline(int frameCount)
    : base(frameCount)
  {
    this.frames = new float[frameCount * 3];
  }

  public override int PropertyId => 16777216 /*0x01000000*/ + this.boneIndex;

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

  public void SetFrame(int frameIndex, float time, float x, float y)
  {
    frameIndex *= 3;
    this.frames[frameIndex] = time;
    this.frames[frameIndex + 1] = x;
    this.frames[frameIndex + 2] = y;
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
        bone.x += (bone.data.x - bone.x) * alpha;
        bone.y += (bone.data.y - bone.y) * alpha;
      }
      else
      {
        bone.x = bone.data.x;
        bone.y = bone.data.y;
      }
    }
    else
    {
      float num1;
      float num2;
      if ((double) time >= (double) frames[frames.Length - 3])
      {
        num1 = frames[frames.Length - 2];
        num2 = frames[frames.Length - 1];
      }
      else
      {
        int index = Animation.BinarySearch(frames, time, 3);
        float num3 = frames[index - 2];
        float num4 = frames[index - 1];
        float num5 = frames[index];
        float curvePercent = this.GetCurvePercent(index / 3 - 1, (float) (1.0 - ((double) time - (double) num5) / ((double) frames[index - 3] - (double) num5)));
        num1 = num3 + (frames[index + 1] - num3) * curvePercent;
        num2 = num4 + (frames[index + 2] - num4) * curvePercent;
      }
      switch (blend)
      {
        case MixBlend.Setup:
          bone.x = bone.data.x + num1 * alpha;
          bone.y = bone.data.y + num2 * alpha;
          break;
        case MixBlend.First:
        case MixBlend.Replace:
          bone.x += (bone.data.x + num1 - bone.x) * alpha;
          bone.y += (bone.data.y + num2 - bone.y) * alpha;
          break;
        case MixBlend.Add:
          bone.x += num1 * alpha;
          bone.y += num2 * alpha;
          break;
      }
    }
  }
}
