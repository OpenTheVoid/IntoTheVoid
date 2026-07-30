// Decompiled with JetBrains decompiler
// Type: Spine.PathConstraintSpacingTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public class PathConstraintSpacingTimeline(int frameCount) : PathConstraintPositionTimeline(frameCount)
{
  public override int PropertyId => 201326592 /*0x0C000000*/ + this.pathConstraintIndex;

  public override void Apply(
    Skeleton skeleton,
    float lastTime,
    float time,
    ExposedList<Event> events,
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
        pathConstraint.spacing += (pathConstraint.data.spacing - pathConstraint.spacing) * alpha;
      }
      else
        pathConstraint.spacing = pathConstraint.data.spacing;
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
        pathConstraint.spacing = pathConstraint.data.spacing + (num1 - pathConstraint.data.spacing) * alpha;
      else
        pathConstraint.spacing += (num1 - pathConstraint.spacing) * alpha;
    }
  }
}
