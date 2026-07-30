// Decompiled with JetBrains decompiler
// Type: Spine.SkeletonExtensions
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Spine;

public static class SkeletonExtensions
{
  public static bool IsWeighted(this VertexAttachment va)
  {
    return va.bones != null && va.bones.Length != 0;
  }

  public static bool IsRenderable(this Attachment a) => a is IHasRendererObject;

  public static bool InheritsRotation(this TransformMode mode) => ((long) mode & 1L) == 0L;

  public static bool InheritsScale(this TransformMode mode) => ((long) mode & 2L) == 0L;

  internal static void SetPropertyToSetupPose(this Skeleton skeleton, int propertyID)
  {
    int num = propertyID >> 24;
    TimelineType timelineType = (TimelineType) num;
    int slotIndex = propertyID - (num << 24);
    switch (timelineType)
    {
      case TimelineType.Rotate:
        Bone bone1 = skeleton.bones.Items[slotIndex];
        bone1.rotation = bone1.data.rotation;
        break;
      case TimelineType.Translate:
        Bone bone2 = skeleton.bones.Items[slotIndex];
        bone2.x = bone2.data.x;
        bone2.y = bone2.data.y;
        break;
      case TimelineType.Scale:
        Bone bone3 = skeleton.bones.Items[slotIndex];
        bone3.scaleX = bone3.data.scaleX;
        bone3.scaleY = bone3.data.scaleY;
        break;
      case TimelineType.Shear:
        Bone bone4 = skeleton.bones.Items[slotIndex];
        bone4.shearX = bone4.data.shearX;
        bone4.shearY = bone4.data.shearY;
        break;
      case TimelineType.Attachment:
        skeleton.SetSlotAttachmentToSetupPose(slotIndex);
        break;
      case TimelineType.Color:
        skeleton.slots.Items[slotIndex].SetColorToSetupPose();
        break;
      case TimelineType.Deform:
        skeleton.slots.Items[slotIndex].attachmentVertices.Clear();
        break;
      case TimelineType.DrawOrder:
        skeleton.SetDrawOrderToSetupPose();
        break;
      case TimelineType.IkConstraint:
        IkConstraint ikConstraint = skeleton.ikConstraints.Items[slotIndex];
        ikConstraint.mix = ikConstraint.data.mix;
        ikConstraint.bendDirection = ikConstraint.data.bendDirection;
        ikConstraint.stretch = ikConstraint.data.stretch;
        break;
      case TimelineType.TransformConstraint:
        TransformConstraint transformConstraint = skeleton.transformConstraints.Items[slotIndex];
        TransformConstraintData data = transformConstraint.data;
        transformConstraint.rotateMix = data.rotateMix;
        transformConstraint.translateMix = data.translateMix;
        transformConstraint.scaleMix = data.scaleMix;
        transformConstraint.shearMix = data.shearMix;
        break;
      case TimelineType.PathConstraintPosition:
        PathConstraint pathConstraint1 = skeleton.pathConstraints.Items[slotIndex];
        pathConstraint1.position = pathConstraint1.data.position;
        break;
      case TimelineType.PathConstraintSpacing:
        PathConstraint pathConstraint2 = skeleton.pathConstraints.Items[slotIndex];
        pathConstraint2.spacing = pathConstraint2.data.spacing;
        break;
      case TimelineType.PathConstraintMix:
        PathConstraint pathConstraint3 = skeleton.pathConstraints.Items[slotIndex];
        pathConstraint3.rotateMix = pathConstraint3.data.rotateMix;
        pathConstraint3.translateMix = pathConstraint3.data.translateMix;
        break;
      case TimelineType.TwoColor:
        skeleton.slots.Items[slotIndex].SetColorToSetupPose();
        break;
    }
  }

  public static void SetDrawOrderToSetupPose(this Skeleton skeleton)
  {
    Slot[] items1 = skeleton.slots.Items;
    int count = skeleton.slots.Count;
    ExposedList<Slot> drawOrder = skeleton.drawOrder;
    drawOrder.Clear(false);
    drawOrder.EnsureCapacity(count);
    drawOrder.Count = count;
    Slot[] items2 = drawOrder.Items;
    int length = count;
    Array.Copy((Array) items1, (Array) items2, length);
  }

  public static void SetSlotAttachmentsToSetupPose(this Skeleton skeleton)
  {
    Slot[] items = skeleton.slots.Items;
    for (int slotIndex = 0; slotIndex < skeleton.slots.Count; ++slotIndex)
    {
      Slot slot = items[slotIndex];
      string attachmentName = slot.data.attachmentName;
      slot.Attachment = string.IsNullOrEmpty(attachmentName) ? (Attachment) null : skeleton.GetAttachment(slotIndex, attachmentName);
    }
  }

  public static void SetColorToSetupPose(this Slot slot)
  {
    slot.r = slot.data.r;
    slot.g = slot.data.g;
    slot.b = slot.data.b;
    slot.a = slot.data.a;
    slot.r2 = slot.data.r2;
    slot.g2 = slot.data.g2;
    slot.b2 = slot.data.b2;
  }

  public static void SetAttachmentToSetupPose(this Slot slot)
  {
    SlotData data = slot.data;
    slot.Attachment = slot.bone.skeleton.GetAttachment(data.name, data.attachmentName);
  }

  public static void SetSlotAttachmentToSetupPose(this Skeleton skeleton, int slotIndex)
  {
    Slot slot = skeleton.slots.Items[slotIndex];
    string attachmentName = slot.data.attachmentName;
    if (string.IsNullOrEmpty(attachmentName))
    {
      slot.Attachment = (Attachment) null;
    }
    else
    {
      Attachment attachment = skeleton.GetAttachment(slotIndex, attachmentName);
      slot.Attachment = attachment;
    }
  }

  public static void PoseWithAnimation(
    this Skeleton skeleton,
    string animationName,
    float time,
    bool loop = false)
  {
    skeleton.data.FindAnimation(animationName)?.Apply(skeleton, 0.0f, time, loop, (ExposedList<Event>) null, 1f, MixBlend.Setup, MixDirection.In);
  }

  public static void PoseSkeleton(
    this Animation animation,
    Skeleton skeleton,
    float time,
    bool loop = false)
  {
    animation.Apply(skeleton, 0.0f, time, loop, (ExposedList<Event>) null, 1f, MixBlend.Setup, MixDirection.In);
  }

  public static void SetKeyedItemsToSetupPose(this Animation animation, Skeleton skeleton)
  {
    animation.Apply(skeleton, 0.0f, 0.0f, false, (ExposedList<Event>) null, 0.0f, MixBlend.Setup, MixDirection.Out);
  }

  public static void AllowImmediateQueue(this TrackEntry trackEntry)
  {
    if ((double) trackEntry.nextTrackLast >= 0.0)
      return;
    trackEntry.nextTrackLast = 0.0f;
  }

  public static void FindNamesForSlot(
    this Skin skin,
    string slotName,
    SkeletonData skeletonData,
    List<string> results)
  {
    int slotIndex = skeletonData.FindSlotIndex(slotName);
    skin.FindNamesForSlot(slotIndex, results);
  }

  public static void FindAttachmentsForSlot(
    this Skin skin,
    string slotName,
    SkeletonData skeletonData,
    List<Attachment> results)
  {
    int slotIndex = skeletonData.FindSlotIndex(slotName);
    skin.FindAttachmentsForSlot(slotIndex, results);
  }
}
