// Decompiled with JetBrains decompiler
// Type: Spine.IkConstraintTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class IkConstraintTimeline : CurveTimeline
{
  public const int ENTRIES = 5;
  private const int PREV_TIME = -5;
  private const int PREV_MIX = -4;
  private const int PREV_BEND_DIRECTION = -3;
  private const int PREV_COMPRESS = -2;
  private const int PREV_STRETCH = -1;
  private const int MIX = 1;
  private const int BEND_DIRECTION = 2;
  private const int COMPRESS = 3;
  private const int STRETCH = 4;
  internal int ikConstraintIndex;
  internal float[] frames;

  public IkConstraintTimeline(int frameCount)
    : base(frameCount)
  {
    this.frames = new float[frameCount * 5];
  }

  public override int PropertyId => 150994944 /*0x09000000*/ + this.ikConstraintIndex;

  public int IkConstraintIndex
  {
    set
    {
      this.ikConstraintIndex = value >= 0 ? value : throw new ArgumentOutOfRangeException("index must be >= 0.");
    }
    get => this.ikConstraintIndex;
  }

  public float[] Frames
  {
    get => this.frames;
    set => this.frames = value;
  }

  public void SetFrame(
    int frameIndex,
    float time,
    float mix,
    int bendDirection,
    bool compress,
    bool stretch)
  {
    frameIndex *= 5;
    this.frames[frameIndex] = time;
    this.frames[frameIndex + 1] = mix;
    this.frames[frameIndex + 2] = (float) bendDirection;
    this.frames[frameIndex + 3] = compress ? 1f : 0.0f;
    this.frames[frameIndex + 4] = stretch ? 1f : 0.0f;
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
    IkConstraint ikConstraint = skeleton.ikConstraints.Items[this.ikConstraintIndex];
    float[] frames = this.frames;
    if ((double) time < (double) frames[0])
    {
      if (blend != MixBlend.Setup)
      {
        if (blend != MixBlend.First)
          return;
        ikConstraint.mix += (ikConstraint.data.mix - ikConstraint.mix) * alpha;
        ikConstraint.bendDirection = ikConstraint.data.bendDirection;
        ikConstraint.compress = ikConstraint.data.compress;
        ikConstraint.stretch = ikConstraint.data.stretch;
      }
      else
      {
        ikConstraint.mix = ikConstraint.data.mix;
        ikConstraint.bendDirection = ikConstraint.data.bendDirection;
        ikConstraint.compress = ikConstraint.data.compress;
        ikConstraint.stretch = ikConstraint.data.stretch;
      }
    }
    else if ((double) time >= (double) frames[frames.Length - 5])
    {
      if (blend == MixBlend.Setup)
      {
        ikConstraint.mix = ikConstraint.data.mix + (frames[frames.Length - 4] - ikConstraint.data.mix) * alpha;
        if (direction == MixDirection.Out)
        {
          ikConstraint.bendDirection = ikConstraint.data.bendDirection;
          ikConstraint.compress = ikConstraint.data.compress;
          ikConstraint.stretch = ikConstraint.data.stretch;
        }
        else
        {
          ikConstraint.bendDirection = (int) frames[frames.Length - 3];
          ikConstraint.compress = (double) frames[frames.Length - 2] != 0.0;
          ikConstraint.stretch = (double) frames[frames.Length - 1] != 0.0;
        }
      }
      else
      {
        ikConstraint.mix += (frames[frames.Length - 4] - ikConstraint.mix) * alpha;
        if (direction != MixDirection.In)
          return;
        ikConstraint.bendDirection = (int) frames[frames.Length - 3];
        ikConstraint.compress = (double) frames[frames.Length - 2] != 0.0;
        ikConstraint.stretch = (double) frames[frames.Length - 1] != 0.0;
      }
    }
    else
    {
      int index = Animation.BinarySearch(frames, time, 5);
      float num1 = frames[index - 4];
      float num2 = frames[index];
      float curvePercent = this.GetCurvePercent(index / 5 - 1, (float) (1.0 - ((double) time - (double) num2) / ((double) frames[index - 5] - (double) num2)));
      if (blend == MixBlend.Setup)
      {
        ikConstraint.mix = ikConstraint.data.mix + (num1 + (frames[index + 1] - num1) * curvePercent - ikConstraint.data.mix) * alpha;
        if (direction == MixDirection.Out)
        {
          ikConstraint.bendDirection = ikConstraint.data.bendDirection;
          ikConstraint.compress = ikConstraint.data.compress;
          ikConstraint.stretch = ikConstraint.data.stretch;
        }
        else
        {
          ikConstraint.bendDirection = (int) frames[index - 3];
          ikConstraint.compress = (double) frames[index - 2] != 0.0;
          ikConstraint.stretch = (double) frames[index - 1] != 0.0;
        }
      }
      else
      {
        ikConstraint.mix += (num1 + (frames[index + 1] - num1) * curvePercent - ikConstraint.mix) * alpha;
        if (direction != MixDirection.In)
          return;
        ikConstraint.bendDirection = (int) frames[index - 3];
        ikConstraint.compress = (double) frames[index - 2] != 0.0;
        ikConstraint.stretch = (double) frames[index - 1] != 0.0;
      }
    }
  }
}
