// Decompiled with JetBrains decompiler
// Type: Spine.PathConstraintMixTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class PathConstraintMixTimeline : CurveTimeline
{
  public const int ENTRIES = 3;
  private const int PREV_TIME = -3;
  private const int PREV_ROTATE = -2;
  private const int PREV_TRANSLATE = -1;
  private const int ROTATE = 1;
  private const int TRANSLATE = 2;
  internal int pathConstraintIndex;
  internal float[] frames;

  public PathConstraintMixTimeline(int frameCount)
    : base(frameCount)
  {
    this.frames = new float[frameCount * 3];
  }

  public override int PropertyId => 218103808 /*0x0D000000*/ + this.pathConstraintIndex;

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

  public void SetFrame(int frameIndex, float time, float rotateMix, float translateMix)
  {
    frameIndex *= 3;
    this.frames[frameIndex] = time;
    this.frames[frameIndex + 1] = rotateMix;
    this.frames[frameIndex + 2] = translateMix;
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
        pathConstraint.rotateMix += (pathConstraint.data.rotateMix - pathConstraint.rotateMix) * alpha;
        pathConstraint.translateMix += (pathConstraint.data.translateMix - pathConstraint.translateMix) * alpha;
      }
      else
      {
        pathConstraint.rotateMix = pathConstraint.data.rotateMix;
        pathConstraint.translateMix = pathConstraint.data.translateMix;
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
      if (blend == MixBlend.Setup)
      {
        pathConstraint.rotateMix = pathConstraint.data.rotateMix + (num1 - pathConstraint.data.rotateMix) * alpha;
        pathConstraint.translateMix = pathConstraint.data.translateMix + (num2 - pathConstraint.data.translateMix) * alpha;
      }
      else
      {
        pathConstraint.rotateMix += (num1 - pathConstraint.rotateMix) * alpha;
        pathConstraint.translateMix += (num2 - pathConstraint.translateMix) * alpha;
      }
    }
  }
}
