// Decompiled with JetBrains decompiler
// Type: Spine.PathConstraintPositionTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class PathConstraintPositionTimeline : CurveTimeline
{
  public const int ENTRIES = 2;
  protected const int PREV_TIME = -2;
  protected const int PREV_VALUE = -1;
  protected const int VALUE = 1;
  internal int pathConstraintIndex;
  internal float[] frames;

  public PathConstraintPositionTimeline(int frameCount)
    : base(frameCount)
  {
    this.frames = new float[frameCount * 2];
  }

  public override int PropertyId => 184549376 /*0x0B000000*/ + this.pathConstraintIndex;

  public int PathConstraintIndex
  {
    set
    {
      this.pathConstraintIndex = value >= 0 ? value : throw new ArgumentOutOfRangeException("index must be >= 0.");
    }
    get => this.pathConstraintIndex;
  }

  public float[] Frames
  {
    get => this.frames;
    set => this.frames = value;
  }

  public void SetFrame(int frameIndex, float time, float position)
  {
    frameIndex *= 2;
    this.frames[frameIndex] = time;
    this.frames[frameIndex + 1] = position;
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
    PathConstraint pathConstraint = skeleton.pathConstraints.Items[this.pathConstraintIndex];
    float[] frames = this.frames;
    if ((double) time < (double) frames[0])
    {
      if (blend != MixBlend.Setup)
      {
        if (blend != MixBlend.First)
          return;
        pathConstraint.position += (pathConstraint.data.position - pathConstraint.position) * alpha;
      }
      else
        pathConstraint.position = pathConstraint.data.position;
    }
    else
    {
      float num1;
      if ((double) time >= (double) frames[frames.Length - 2])
      {
        num1 = frames[frames.Length - 1];
      }
      else
      {
        int index = Animation.BinarySearch(frames, time, 2);
        float num2 = frames[index - 1];
        float num3 = frames[index];
        float curvePercent = this.GetCurvePercent(index / 2 - 1, (float) (1.0 - ((double) time - (double) num3) / ((double) frames[index - 2] - (double) num3)));
        num1 = num2 + (frames[index + 1] - num2) * curvePercent;
      }
      if (blend == MixBlend.Setup)
        pathConstraint.position = pathConstraint.data.position + (num1 - pathConstraint.data.position) * alpha;
      else
        pathConstraint.position += (num1 - pathConstraint.position) * alpha;
    }
  }
}
