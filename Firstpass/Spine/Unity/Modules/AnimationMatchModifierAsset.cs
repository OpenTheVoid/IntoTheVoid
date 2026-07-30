// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.AnimationMatchModifierAsset
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Spine.Unity.Modules;

public class AnimationMatchModifierAsset : SkeletonDataModifierAsset
{
  public bool matchAllAnimations = true;

  public override void Apply(SkeletonData skeletonData)
  {
    if (!this.matchAllAnimations)
      return;
    AnimationMatchModifierAsset.AnimationTools.MatchAnimationTimelines((IEnumerable<Animation>) skeletonData.animations, skeletonData);
  }

  public static class AnimationTools
  {
    public static void MatchAnimationTimelines(
      IEnumerable<Animation> animations,
      SkeletonData skeletonData)
    {
      if (animations == null)
        return;
      if (skeletonData == null)
        throw new ArgumentNullException(nameof (skeletonData), "Timelines can't be matched without a SkeletonData source.");
      Dictionary<int, Timeline> dictionary = new Dictionary<int, Timeline>();
      foreach (Animation animation in animations)
      {
        foreach (Timeline timeline in animation.timelines)
        {
          if (!(timeline is EventTimeline))
          {
            int propertyId = timeline.PropertyId;
            if (!dictionary.ContainsKey(propertyId))
              dictionary.Add(propertyId, AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline(timeline, skeletonData));
          }
        }
      }
      List<int> intList = new List<int>((IEnumerable<int>) dictionary.Keys);
      HashSet<int> intSet = new HashSet<int>();
      foreach (Animation animation in animations)
      {
        intSet.Clear();
        foreach (Timeline timeline in animation.timelines)
        {
          if (!(timeline is EventTimeline))
            intSet.Add(timeline.PropertyId);
        }
        ExposedList<Timeline> timelines = animation.timelines;
        foreach (int key in intList)
        {
          if (!intSet.Contains(key))
            timelines.Add(dictionary[key]);
        }
      }
      dictionary.Clear();
      intList.Clear();
      intSet.Clear();
    }

    private static Timeline GetFillerTimeline(Timeline timeline, SkeletonData skeletonData)
    {
      switch (timeline.PropertyId >> 24)
      {
        case 0:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((RotateTimeline) timeline, skeletonData);
        case 1:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((TranslateTimeline) timeline, skeletonData);
        case 2:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((ScaleTimeline) timeline, skeletonData);
        case 3:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((ShearTimeline) timeline, skeletonData);
        case 4:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((AttachmentTimeline) timeline, skeletonData);
        case 5:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((ColorTimeline) timeline, skeletonData);
        case 6:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((DeformTimeline) timeline, skeletonData);
        case 8:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((DrawOrderTimeline) timeline, skeletonData);
        case 9:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((IkConstraintTimeline) timeline, skeletonData);
        case 10:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((TransformConstraintTimeline) timeline, skeletonData);
        case 11:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((PathConstraintPositionTimeline) timeline, skeletonData);
        case 12:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((PathConstraintSpacingTimeline) timeline, skeletonData);
        case 13:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((PathConstraintMixTimeline) timeline, skeletonData);
        case 14:
          return (Timeline) AnimationMatchModifierAsset.AnimationTools.GetFillerTimeline((TwoColorTimeline) timeline, skeletonData);
        default:
          return (Timeline) null;
      }
    }

    private static RotateTimeline GetFillerTimeline(
      RotateTimeline timeline,
      SkeletonData skeletonData)
    {
      RotateTimeline fillerTimeline = new RotateTimeline(1);
      fillerTimeline.boneIndex = timeline.boneIndex;
      fillerTimeline.SetFrame(0, 0.0f, 0.0f);
      return fillerTimeline;
    }

    private static TranslateTimeline GetFillerTimeline(
      TranslateTimeline timeline,
      SkeletonData skeletonData)
    {
      TranslateTimeline fillerTimeline = new TranslateTimeline(1);
      fillerTimeline.boneIndex = timeline.boneIndex;
      fillerTimeline.SetFrame(0, 0.0f, 0.0f, 0.0f);
      return fillerTimeline;
    }

    private static ScaleTimeline GetFillerTimeline(
      ScaleTimeline timeline,
      SkeletonData skeletonData)
    {
      ScaleTimeline fillerTimeline = new ScaleTimeline(1);
      fillerTimeline.boneIndex = timeline.boneIndex;
      fillerTimeline.SetFrame(0, 0.0f, 0.0f, 0.0f);
      return fillerTimeline;
    }

    private static ShearTimeline GetFillerTimeline(
      ShearTimeline timeline,
      SkeletonData skeletonData)
    {
      ShearTimeline fillerTimeline = new ShearTimeline(1);
      fillerTimeline.boneIndex = timeline.boneIndex;
      fillerTimeline.SetFrame(0, 0.0f, 0.0f, 0.0f);
      return fillerTimeline;
    }

    private static AttachmentTimeline GetFillerTimeline(
      AttachmentTimeline timeline,
      SkeletonData skeletonData)
    {
      AttachmentTimeline fillerTimeline = new AttachmentTimeline(1);
      fillerTimeline.slotIndex = timeline.slotIndex;
      SlotData slotData = skeletonData.slots.Items[fillerTimeline.slotIndex];
      fillerTimeline.SetFrame(0, 0.0f, slotData.attachmentName);
      return fillerTimeline;
    }

    private static ColorTimeline GetFillerTimeline(
      ColorTimeline timeline,
      SkeletonData skeletonData)
    {
      ColorTimeline fillerTimeline = new ColorTimeline(1);
      fillerTimeline.slotIndex = timeline.slotIndex;
      SlotData slotData = skeletonData.slots.Items[fillerTimeline.slotIndex];
      fillerTimeline.SetFrame(0, 0.0f, slotData.r, slotData.g, slotData.b, slotData.a);
      return fillerTimeline;
    }

    private static TwoColorTimeline GetFillerTimeline(
      TwoColorTimeline timeline,
      SkeletonData skeletonData)
    {
      TwoColorTimeline fillerTimeline = new TwoColorTimeline(1);
      fillerTimeline.slotIndex = timeline.slotIndex;
      SlotData slotData = skeletonData.slots.Items[fillerTimeline.slotIndex];
      fillerTimeline.SetFrame(0, 0.0f, slotData.r, slotData.g, slotData.b, slotData.a, slotData.r2, slotData.g2, slotData.b2);
      return fillerTimeline;
    }

    private static DeformTimeline GetFillerTimeline(
      DeformTimeline timeline,
      SkeletonData skeletonData)
    {
      DeformTimeline fillerTimeline = new DeformTimeline(1);
      fillerTimeline.slotIndex = timeline.slotIndex;
      fillerTimeline.attachment = timeline.attachment;
      if (fillerTimeline.attachment.IsWeighted())
        fillerTimeline.SetFrame(0, 0.0f, new float[fillerTimeline.attachment.vertices.Length]);
      else
        fillerTimeline.SetFrame(0, 0.0f, fillerTimeline.attachment.vertices.Clone() as float[]);
      return fillerTimeline;
    }

    private static DrawOrderTimeline GetFillerTimeline(
      DrawOrderTimeline timeline,
      SkeletonData skeletonData)
    {
      DrawOrderTimeline fillerTimeline = new DrawOrderTimeline(1);
      fillerTimeline.SetFrame(0, 0.0f, (int[]) null);
      return fillerTimeline;
    }

    private static IkConstraintTimeline GetFillerTimeline(
      IkConstraintTimeline timeline,
      SkeletonData skeletonData)
    {
      IkConstraintTimeline fillerTimeline = new IkConstraintTimeline(1);
      IkConstraintData ikConstraintData = skeletonData.ikConstraints.Items[timeline.ikConstraintIndex];
      fillerTimeline.SetFrame(0, 0.0f, ikConstraintData.mix, ikConstraintData.bendDirection, ikConstraintData.compress, ikConstraintData.stretch);
      return fillerTimeline;
    }

    private static TransformConstraintTimeline GetFillerTimeline(
      TransformConstraintTimeline timeline,
      SkeletonData skeletonData)
    {
      TransformConstraintTimeline fillerTimeline = new TransformConstraintTimeline(1);
      TransformConstraintData transformConstraintData = skeletonData.transformConstraints.Items[timeline.transformConstraintIndex];
      fillerTimeline.SetFrame(0, 0.0f, transformConstraintData.rotateMix, transformConstraintData.translateMix, transformConstraintData.scaleMix, transformConstraintData.shearMix);
      return fillerTimeline;
    }

    private static PathConstraintPositionTimeline GetFillerTimeline(
      PathConstraintPositionTimeline timeline,
      SkeletonData skeletonData)
    {
      PathConstraintPositionTimeline fillerTimeline = new PathConstraintPositionTimeline(1);
      fillerTimeline.SetFrame(0, 0.0f, skeletonData.pathConstraints.Items[timeline.pathConstraintIndex].position);
      return fillerTimeline;
    }

    private static PathConstraintSpacingTimeline GetFillerTimeline(
      PathConstraintSpacingTimeline timeline,
      SkeletonData skeletonData)
    {
      PathConstraintSpacingTimeline fillerTimeline = new PathConstraintSpacingTimeline(1);
      fillerTimeline.SetFrame(0, 0.0f, skeletonData.pathConstraints.Items[timeline.pathConstraintIndex].spacing);
      return fillerTimeline;
    }

    private static PathConstraintMixTimeline GetFillerTimeline(
      PathConstraintMixTimeline timeline,
      SkeletonData skeletonData)
    {
      PathConstraintMixTimeline fillerTimeline = new PathConstraintMixTimeline(1);
      PathConstraintData pathConstraintData = skeletonData.pathConstraints.Items[timeline.pathConstraintIndex];
      fillerTimeline.SetFrame(0, 0.0f, pathConstraintData.rotateMix, pathConstraintData.translateMix);
      return fillerTimeline;
    }
  }
}
