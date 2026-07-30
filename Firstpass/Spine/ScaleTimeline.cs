// Decompiled with JetBrains decompiler
// Type: Spine.ScaleTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class ScaleTimeline(int frameCount) : TranslateTimeline(frameCount), IBoneTimeline
{
  public override int PropertyId => 33554432 /*0x02000000*/ + this.boneIndex;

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
        bone.scaleX += (bone.data.scaleX - bone.scaleX) * alpha;
        bone.scaleY += (bone.data.scaleY - bone.scaleY) * alpha;
      }
      else
      {
        bone.scaleX = bone.data.scaleX;
        bone.scaleY = bone.data.scaleY;
      }
    }
    else
    {
      float num1;
      float num2;
      if ((double) time >= (double) frames[frames.Length - 3])
      {
        num1 = frames[frames.Length - 2] * bone.data.scaleX;
        num2 = frames[frames.Length - 1] * bone.data.scaleY;
      }
      else
      {
        int index = Animation.BinarySearch(frames, time, 3);
        float num3 = frames[index - 2];
        float num4 = frames[index - 1];
        float num5 = frames[index];
        float curvePercent = this.GetCurvePercent(index / 3 - 1, (float) (1.0 - ((double) time - (double) num5) / ((double) frames[index - 3] - (double) num5)));
        num1 = (num3 + (frames[index + 1] - num3) * curvePercent) * bone.data.scaleX;
        num2 = (num4 + (frames[index + 2] - num4) * curvePercent) * bone.data.scaleY;
      }
      if ((double) alpha == 1.0)
      {
        if (blend == MixBlend.Add)
        {
          bone.scaleX += num1 - bone.data.scaleX;
          bone.scaleY += num2 - bone.data.scaleY;
        }
        else
        {
          bone.scaleX = num1;
          bone.scaleY = num2;
        }
      }
      else if (direction == MixDirection.Out)
      {
        switch (blend)
        {
          case MixBlend.Setup:
            float scaleX1 = bone.data.scaleX;
            float scaleY1 = bone.data.scaleY;
            bone.scaleX = scaleX1 + (Math.Abs(num1) * (float) Math.Sign(scaleX1) - scaleX1) * alpha;
            bone.scaleY = scaleY1 + (Math.Abs(num2) * (float) Math.Sign(scaleY1) - scaleY1) * alpha;
            break;
          case MixBlend.First:
          case MixBlend.Replace:
            float scaleX2 = bone.scaleX;
            float scaleY2 = bone.scaleY;
            bone.scaleX = scaleX2 + (Math.Abs(num1) * (float) Math.Sign(scaleX2) - scaleX2) * alpha;
            bone.scaleY = scaleY2 + (Math.Abs(num2) * (float) Math.Sign(scaleY2) - scaleY2) * alpha;
            break;
          case MixBlend.Add:
            float scaleX3 = bone.scaleX;
            float scaleY3 = bone.scaleY;
            bone.scaleX = scaleX3 + (Math.Abs(num1) * (float) Math.Sign(scaleX3) - bone.data.scaleX) * alpha;
            bone.scaleY = scaleY3 + (Math.Abs(num2) * (float) Math.Sign(scaleY3) - bone.data.scaleY) * alpha;
            break;
        }
      }
      else
      {
        switch (blend)
        {
          case MixBlend.Setup:
            float num6 = Math.Abs(bone.data.scaleX) * (float) Math.Sign(num1);
            float num7 = Math.Abs(bone.data.scaleY) * (float) Math.Sign(num2);
            bone.scaleX = num6 + (num1 - num6) * alpha;
            bone.scaleY = num7 + (num2 - num7) * alpha;
            break;
          case MixBlend.First:
          case MixBlend.Replace:
            float num8 = Math.Abs(bone.scaleX) * (float) Math.Sign(num1);
            float num9 = Math.Abs(bone.scaleY) * (float) Math.Sign(num2);
            bone.scaleX = num8 + (num1 - num8) * alpha;
            bone.scaleY = num9 + (num2 - num9) * alpha;
            break;
          case MixBlend.Add:
            float num10 = (float) Math.Sign(num1);
            float num11 = (float) Math.Sign(num2);
            bone.scaleX = (float) ((double) Math.Abs(bone.scaleX) * (double) num10 + ((double) num1 - (double) Math.Abs(bone.data.scaleX) * (double) num10) * (double) alpha);
            bone.scaleY = (float) ((double) Math.Abs(bone.scaleY) * (double) num11 + ((double) num2 - (double) Math.Abs(bone.data.scaleY) * (double) num11) * (double) alpha);
            break;
        }
      }
    }
  }
}
