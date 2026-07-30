// Decompiled with JetBrains decompiler
// Type: Spine.TransformConstraintTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class TransformConstraintTimeline : CurveTimeline
{
  public const int ENTRIES = 5;
  private const int PREV_TIME = -5;
  private const int PREV_ROTATE = -4;
  private const int PREV_TRANSLATE = -3;
  private const int PREV_SCALE = -2;
  private const int PREV_SHEAR = -1;
  private const int ROTATE = 1;
  private const int TRANSLATE = 2;
  private const int SCALE = 3;
  private const int SHEAR = 4;
  internal int transformConstraintIndex;
  internal float[] frames;

  public TransformConstraintTimeline(int frameCount)
    : base(frameCount)
  {
    this.frames = new float[frameCount * 5];
  }

  public override int PropertyId => 167772160 /*0x0A000000*/ + this.transformConstraintIndex;

  public int TransformConstraintIndex
  {
    set
    {
      this.transformConstraintIndex = value >= 0 ? value : throw new ArgumentOutOfRangeException("index must be >= 0.");
    }
    get => this.transformConstraintIndex;
  }

  public float[] Frames
  {
    get => this.frames;
    set => this.frames = value;
  }

  public void SetFrame(
    int frameIndex,
    float time,
    float rotateMix,
    float translateMix,
    float scaleMix,
    float shearMix)
  {
    frameIndex *= 5;
    this.frames[frameIndex] = time;
    this.frames[frameIndex + 1] = rotateMix;
    this.frames[frameIndex + 2] = translateMix;
    this.frames[frameIndex + 3] = scaleMix;
    this.frames[frameIndex + 4] = shearMix;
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
    TransformConstraint transformConstraint = skeleton.transformConstraints.Items[this.transformConstraintIndex];
    float[] frames = this.frames;
    if ((double) time < (double) frames[0])
    {
      TransformConstraintData data = transformConstraint.data;
      if (blend != MixBlend.Setup)
      {
        if (blend != MixBlend.First)
          return;
        transformConstraint.rotateMix += (data.rotateMix - transformConstraint.rotateMix) * alpha;
        transformConstraint.translateMix += (data.translateMix - transformConstraint.translateMix) * alpha;
        transformConstraint.scaleMix += (data.scaleMix - transformConstraint.scaleMix) * alpha;
        transformConstraint.shearMix += (data.shearMix - transformConstraint.shearMix) * alpha;
      }
      else
      {
        transformConstraint.rotateMix = data.rotateMix;
        transformConstraint.translateMix = data.translateMix;
        transformConstraint.scaleMix = data.scaleMix;
        transformConstraint.shearMix = data.shearMix;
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
      if (blend == MixBlend.Setup)
      {
        TransformConstraintData data = transformConstraint.data;
        transformConstraint.rotateMix = data.rotateMix + (num1 - data.rotateMix) * alpha;
        transformConstraint.translateMix = data.translateMix + (num2 - data.translateMix) * alpha;
        transformConstraint.scaleMix = data.scaleMix + (num3 - data.scaleMix) * alpha;
        transformConstraint.shearMix = data.shearMix + (num4 - data.shearMix) * alpha;
      }
      else
      {
        transformConstraint.rotateMix += (num1 - transformConstraint.rotateMix) * alpha;
        transformConstraint.translateMix += (num2 - transformConstraint.translateMix) * alpha;
        transformConstraint.scaleMix += (num3 - transformConstraint.scaleMix) * alpha;
        transformConstraint.shearMix += (num4 - transformConstraint.shearMix) * alpha;
      }
    }
  }
}
