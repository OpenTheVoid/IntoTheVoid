// Decompiled with JetBrains decompiler
// Type: Spine.SkeletonData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class SkeletonData
{
  internal string name;
  internal ExposedList<BoneData> bones = new ExposedList<BoneData>();
  internal ExposedList<SlotData> slots = new ExposedList<SlotData>();
  internal ExposedList<Skin> skins = new ExposedList<Skin>();
  internal Skin defaultSkin;
  internal ExposedList<EventData> events = new ExposedList<EventData>();
  internal ExposedList<Animation> animations = new ExposedList<Animation>();
  internal ExposedList<IkConstraintData> ikConstraints = new ExposedList<IkConstraintData>();
  internal ExposedList<TransformConstraintData> transformConstraints = new ExposedList<TransformConstraintData>();
  internal ExposedList<PathConstraintData> pathConstraints = new ExposedList<PathConstraintData>();
  internal float width;
  internal float height;
  internal string version;
  internal string hash;
  internal float fps;
  internal string imagesPath;
  internal string audioPath;

  public string Name
  {
    get => this.name;
    set => this.name = value;
  }

  public ExposedList<BoneData> Bones => this.bones;

  public ExposedList<SlotData> Slots => this.slots;

  public ExposedList<Skin> Skins
  {
    get => this.skins;
    set => this.skins = value;
  }

  public Skin DefaultSkin
  {
    get => this.defaultSkin;
    set => this.defaultSkin = value;
  }

  public ExposedList<EventData> Events
  {
    get => this.events;
    set => this.events = value;
  }

  public ExposedList<Animation> Animations
  {
    get => this.animations;
    set => this.animations = value;
  }

  public ExposedList<IkConstraintData> IkConstraints
  {
    get => this.ikConstraints;
    set => this.ikConstraints = value;
  }

  public ExposedList<TransformConstraintData> TransformConstraints
  {
    get => this.transformConstraints;
    set => this.transformConstraints = value;
  }

  public ExposedList<PathConstraintData> PathConstraints
  {
    get => this.pathConstraints;
    set => this.pathConstraints = value;
  }

  public float Width
  {
    get => this.width;
    set => this.width = value;
  }

  public float Height
  {
    get => this.height;
    set => this.height = value;
  }

  public string Version
  {
    get => this.version;
    set => this.version = value;
  }

  public string Hash
  {
    get => this.hash;
    set => this.hash = value;
  }

  public string ImagesPath
  {
    get => this.imagesPath;
    set => this.imagesPath = value;
  }

  public string AudioPath
  {
    get => this.audioPath;
    set => this.audioPath = value;
  }

  public float Fps
  {
    get => this.fps;
    set => this.fps = value;
  }

  public BoneData FindBone(string boneName)
  {
    if (boneName == null)
      throw new ArgumentNullException(nameof (boneName), "boneName cannot be null.");
    ExposedList<BoneData> bones = this.bones;
    BoneData[] items = bones.Items;
    int index = 0;
    for (int count = bones.Count; index < count; ++index)
    {
      BoneData bone = items[index];
      if (bone.name == boneName)
        return bone;
    }
    return (BoneData) null;
  }

  public int FindBoneIndex(string boneName)
  {
    if (boneName == null)
      throw new ArgumentNullException(nameof (boneName), "boneName cannot be null.");
    ExposedList<BoneData> bones = this.bones;
    BoneData[] items = bones.Items;
    int boneIndex = 0;
    for (int count = bones.Count; boneIndex < count; ++boneIndex)
    {
      if (items[boneIndex].name == boneName)
        return boneIndex;
    }
    return -1;
  }

  public SlotData FindSlot(string slotName)
  {
    if (slotName == null)
      throw new ArgumentNullException(nameof (slotName), "slotName cannot be null.");
    ExposedList<SlotData> slots = this.slots;
    int index = 0;
    for (int count = slots.Count; index < count; ++index)
    {
      SlotData slot = slots.Items[index];
      if (slot.name == slotName)
        return slot;
    }
    return (SlotData) null;
  }

  public int FindSlotIndex(string slotName)
  {
    if (slotName == null)
      throw new ArgumentNullException(nameof (slotName), "slotName cannot be null.");
    ExposedList<SlotData> slots = this.slots;
    int slotIndex = 0;
    for (int count = slots.Count; slotIndex < count; ++slotIndex)
    {
      if (slots.Items[slotIndex].name == slotName)
        return slotIndex;
    }
    return -1;
  }

  public Skin FindSkin(string skinName)
  {
    if (skinName == null)
      throw new ArgumentNullException(nameof (skinName), "skinName cannot be null.");
    foreach (Skin skin in this.skins)
    {
      if (skin.name == skinName)
        return skin;
    }
    return (Skin) null;
  }

  public EventData FindEvent(string eventDataName)
  {
    if (eventDataName == null)
      throw new ArgumentNullException(nameof (eventDataName), "eventDataName cannot be null.");
    foreach (EventData eventData in this.events)
    {
      if (eventData.name == eventDataName)
        return eventData;
    }
    return (EventData) null;
  }

  public Animation FindAnimation(string animationName)
  {
    if (animationName == null)
      throw new ArgumentNullException(nameof (animationName), "animationName cannot be null.");
    ExposedList<Animation> animations = this.animations;
    int index = 0;
    for (int count = animations.Count; index < count; ++index)
    {
      Animation animation = animations.Items[index];
      if (animation.name == animationName)
        return animation;
    }
    return (Animation) null;
  }

  public IkConstraintData FindIkConstraint(string constraintName)
  {
    if (constraintName == null)
      throw new ArgumentNullException(nameof (constraintName), "constraintName cannot be null.");
    ExposedList<IkConstraintData> ikConstraints = this.ikConstraints;
    int index = 0;
    for (int count = ikConstraints.Count; index < count; ++index)
    {
      IkConstraintData ikConstraint = ikConstraints.Items[index];
      if (ikConstraint.name == constraintName)
        return ikConstraint;
    }
    return (IkConstraintData) null;
  }

  public TransformConstraintData FindTransformConstraint(string constraintName)
  {
    if (constraintName == null)
      throw new ArgumentNullException(nameof (constraintName), "constraintName cannot be null.");
    ExposedList<TransformConstraintData> transformConstraints = this.transformConstraints;
    int index = 0;
    for (int count = transformConstraints.Count; index < count; ++index)
    {
      TransformConstraintData transformConstraint = transformConstraints.Items[index];
      if (transformConstraint.name == constraintName)
        return transformConstraint;
    }
    return (TransformConstraintData) null;
  }

  public PathConstraintData FindPathConstraint(string constraintName)
  {
    if (constraintName == null)
      throw new ArgumentNullException(nameof (constraintName), "constraintName cannot be null.");
    ExposedList<PathConstraintData> pathConstraints = this.pathConstraints;
    int index = 0;
    for (int count = pathConstraints.Count; index < count; ++index)
    {
      PathConstraintData pathConstraint = pathConstraints.Items[index];
      if (pathConstraint.name.Equals(constraintName))
        return pathConstraint;
    }
    return (PathConstraintData) null;
  }

  public int FindPathConstraintIndex(string pathConstraintName)
  {
    if (pathConstraintName == null)
      throw new ArgumentNullException(nameof (pathConstraintName), "pathConstraintName cannot be null.");
    ExposedList<PathConstraintData> pathConstraints = this.pathConstraints;
    int pathConstraintIndex = 0;
    for (int count = pathConstraints.Count; pathConstraintIndex < count; ++pathConstraintIndex)
    {
      if (pathConstraints.Items[pathConstraintIndex].name.Equals(pathConstraintName))
        return pathConstraintIndex;
    }
    return -1;
  }

  public override string ToString() => this.name ?? base.ToString();
}
