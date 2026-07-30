// Decompiled with JetBrains decompiler
// Type: Spine.ShearTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public class ShearTimeline(int frameCount) : TranslateTimeline(frameCount), IBoneTimeline
{
  public override int PropertyId => 50331648 /*0x03000000*/ + this.boneIndex;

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
        bone.shearX += (bone.data.shearX - bone.shearX) * alpha;
        bone.shearY += (bone.data.shearY - bone.shearY) * alpha;
      }
      else
      {
        bone.shearX = bone.data.shearX;
        bone.shearY = bone.data.shearY;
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
          bone.shearX = bone.data.shearX + num1 * alpha;
          bone.shearY = bone.data.shearY + num2 * alpha;
          break;
        case MixBlend.First:
        case MixBlend.Replace:
          bone.shearX += (bone.data.shearX + num1 - bone.shearX) * alpha;
          bone.shearY += (bone.data.shearY + num2 - bone.shearY) * alpha;
          break;
        case MixBlend.Add:
          bone.shearX += num1 * alpha;
          bone.shearY += num2 * alpha;
          break;
      }
    }
  }
}
