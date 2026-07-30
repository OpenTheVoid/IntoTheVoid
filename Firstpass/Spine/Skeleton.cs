// Decompiled with JetBrains decompiler
// Type: Spine.Skeleton
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Spine;

public class Skeleton
{
  internal SkeletonData data;
  internal ExposedList<Bone> bones;
  internal ExposedList<Slot> slots;
  internal ExposedList<Slot> drawOrder;
  internal ExposedList<IkConstraint> ikConstraints;
  internal ExposedList<TransformConstraint> transformConstraints;
  internal ExposedList<PathConstraint> pathConstraints;
  internal ExposedList<IUpdatable> updateCache = new ExposedList<IUpdatable>();
  internal ExposedList<Bone> updateCacheReset = new ExposedList<Bone>();
  internal Skin skin;
  internal float r = 1f;
  internal float g = 1f;
  internal float b = 1f;
  internal float a = 1f;
  internal float time;
  internal float scaleX = 1f;
  internal float scaleY = 1f;
  internal float x;
  internal float y;

  public SkeletonData Data => this.data;

  public ExposedList<Bone> Bones => this.bones;

  public ExposedList<IUpdatable> UpdateCacheList => this.updateCache;

  public ExposedList<Slot> Slots => this.slots;

  public ExposedList<Slot> DrawOrder => this.drawOrder;

  public ExposedList<IkConstraint> IkConstraints => this.ikConstraints;

  public ExposedList<PathConstraint> PathConstraints => this.pathConstraints;

  public ExposedList<TransformConstraint> TransformConstraints => this.transformConstraints;

  public Skin Skin
  {
    get => this.skin;
    set => this.skin = value;
  }

  public float R
  {
    get => this.r;
    set => this.r = value;
  }

  public float G
  {
    get => this.g;
    set => this.g = value;
  }

  public float B
  {
    get => this.b;
    set => this.b = value;
  }

  public float A
  {
    get => this.a;
    set => this.a = value;
  }

  public float Time
  {
    get => this.time;
    set => this.time = value;
  }

  public float X
  {
    get => this.x;
    set => this.x = value;
  }

  public float Y
  {
    get => this.y;
    set => this.y = value;
  }

  public float ScaleX
  {
    get => this.scaleX;
    set => this.scaleX = value;
  }

  public float ScaleY
  {
    get => this.scaleY;
    set => this.scaleY = value;
  }

  [Obsolete("Use ScaleX instead. FlipX is when ScaleX is negative.")]
  public bool FlipX
  {
    get => (double) this.scaleX < 0.0;
    set => this.scaleX = value ? -1f : 1f;
  }

  [Obsolete("Use ScaleY instead. FlipY is when ScaleY is negative.")]
  public bool FlipY
  {
    get => (double) this.scaleY < 0.0;
    set => this.scaleY = value ? -1f : 1f;
  }

  public Bone RootBone => this.bones.Count != 0 ? this.bones.Items[0] : (Bone) null;

  public Skeleton(SkeletonData data)
  {
    this.data = data != null ? data : throw new ArgumentNullException(nameof (data), "data cannot be null.");
    this.bones = new ExposedList<Bone>(data.bones.Count);
    foreach (BoneData bone1 in data.bones)
    {
      Bone bone2;
      if (bone1.parent == null)
      {
        bone2 = new Bone(bone1, this, (Bone) null);
      }
      else
      {
        Bone parent = this.bones.Items[bone1.parent.index];
        bone2 = new Bone(bone1, this, parent);
        parent.children.Add(bone2);
      }
      this.bones.Add(bone2);
    }
    this.slots = new ExposedList<Slot>(data.slots.Count);
    this.drawOrder = new ExposedList<Slot>(data.slots.Count);
    foreach (SlotData slot1 in data.slots)
    {
      Bone bone = this.bones.Items[slot1.boneData.index];
      Slot slot2 = new Slot(slot1, bone);
      this.slots.Add(slot2);
      this.drawOrder.Add(slot2);
    }
    this.ikConstraints = new ExposedList<IkConstraint>(data.ikConstraints.Count);
    foreach (IkConstraintData ikConstraint in data.ikConstraints)
      this.ikConstraints.Add(new IkConstraint(ikConstraint, this));
    this.transformConstraints = new ExposedList<TransformConstraint>(data.transformConstraints.Count);
    foreach (TransformConstraintData transformConstraint in data.transformConstraints)
      this.transformConstraints.Add(new TransformConstraint(transformConstraint, this));
    this.pathConstraints = new ExposedList<PathConstraint>(data.pathConstraints.Count);
    foreach (PathConstraintData pathConstraint in data.pathConstraints)
      this.pathConstraints.Add(new PathConstraint(pathConstraint, this));
    this.UpdateCache();
    this.UpdateWorldTransform();
  }

  public void UpdateCache()
  {
    this.updateCache.Clear();
    this.updateCacheReset.Clear();
    ExposedList<Bone> bones = this.bones;
    int index1 = 0;
    for (int count = bones.Count; index1 < count; ++index1)
      bones.Items[index1].sorted = false;
    ExposedList<IkConstraint> ikConstraints = this.ikConstraints;
    ExposedList<TransformConstraint> transformConstraints = this.transformConstraints;
    ExposedList<PathConstraint> pathConstraints = this.pathConstraints;
    int count1 = ikConstraints.Count;
    int count2 = transformConstraints.Count;
    int count3 = pathConstraints.Count;
    int num = count1 + count2 + count3;
    for (int index2 = 0; index2 < num; ++index2)
    {
      for (int index3 = 0; index3 < count1; ++index3)
      {
        IkConstraint constraint = ikConstraints.Items[index3];
        if (constraint.data.order == index2)
        {
          this.SortIkConstraint(constraint);
          goto label_20;
        }
      }
      for (int index4 = 0; index4 < count2; ++index4)
      {
        TransformConstraint constraint = transformConstraints.Items[index4];
        if (constraint.data.order == index2)
        {
          this.SortTransformConstraint(constraint);
          goto label_20;
        }
      }
      for (int index5 = 0; index5 < count3; ++index5)
      {
        PathConstraint constraint = pathConstraints.Items[index5];
        if (constraint.data.order == index2)
        {
          this.SortPathConstraint(constraint);
          break;
        }
      }
      continue;
label_20:;
    }
    int index6 = 0;
    for (int count4 = bones.Count; index6 < count4; ++index6)
      this.SortBone(bones.Items[index6]);
  }

  private void SortIkConstraint(IkConstraint constraint)
  {
    this.SortBone(constraint.target);
    ExposedList<Bone> bones = constraint.bones;
    Bone bone1 = bones.Items[0];
    this.SortBone(bone1);
    if (bones.Count > 1)
    {
      Bone bone2 = bones.Items[bones.Count - 1];
      if (!this.updateCache.Contains((IUpdatable) bone2))
        this.updateCacheReset.Add(bone2);
    }
    this.updateCache.Add((IUpdatable) constraint);
    Skeleton.SortReset(bone1.children);
    bones.Items[bones.Count - 1].sorted = true;
  }

  private void SortPathConstraint(PathConstraint constraint)
  {
    Slot target = constraint.target;
    int index1 = target.data.index;
    Bone bone = target.bone;
    if (this.skin != null)
      this.SortPathConstraintAttachment(this.skin, index1, bone);
    if (this.data.defaultSkin != null && this.data.defaultSkin != this.skin)
      this.SortPathConstraintAttachment(this.data.defaultSkin, index1, bone);
    int index2 = 0;
    for (int count = this.data.skins.Count; index2 < count; ++index2)
      this.SortPathConstraintAttachment(this.data.skins.Items[index2], index1, bone);
    Attachment attachment = target.attachment;
    if (attachment is PathAttachment)
      this.SortPathConstraintAttachment(attachment, bone);
    ExposedList<Bone> bones = constraint.bones;
    int count1 = bones.Count;
    for (int index3 = 0; index3 < count1; ++index3)
      this.SortBone(bones.Items[index3]);
    this.updateCache.Add((IUpdatable) constraint);
    for (int index4 = 0; index4 < count1; ++index4)
      Skeleton.SortReset(bones.Items[index4].children);
    for (int index5 = 0; index5 < count1; ++index5)
      bones.Items[index5].sorted = true;
  }

  private void SortTransformConstraint(TransformConstraint constraint)
  {
    this.SortBone(constraint.target);
    ExposedList<Bone> bones = constraint.bones;
    int count = bones.Count;
    if (constraint.data.local)
    {
      for (int index = 0; index < count; ++index)
      {
        Bone bone = bones.Items[index];
        this.SortBone(bone.parent);
        if (!this.updateCache.Contains((IUpdatable) bone))
          this.updateCacheReset.Add(bone);
      }
    }
    else
    {
      for (int index = 0; index < count; ++index)
        this.SortBone(bones.Items[index]);
    }
    this.updateCache.Add((IUpdatable) constraint);
    for (int index = 0; index < count; ++index)
      Skeleton.SortReset(bones.Items[index].children);
    for (int index = 0; index < count; ++index)
      bones.Items[index].sorted = true;
  }

  private void SortPathConstraintAttachment(Skin skin, int slotIndex, Bone slotBone)
  {
    foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> attachment in skin.Attachments)
    {
      if (attachment.Key.slotIndex == slotIndex)
        this.SortPathConstraintAttachment(attachment.Value, slotBone);
    }
  }

  private void SortPathConstraintAttachment(Attachment attachment, Bone slotBone)
  {
    if (!(attachment is PathAttachment))
      return;
    int[] bones1 = ((VertexAttachment) attachment).bones;
    if (bones1 == null)
    {
      this.SortBone(slotBone);
    }
    else
    {
      ExposedList<Bone> bones2 = this.bones;
      int num1 = 0;
      int length = bones1.Length;
      while (num1 < length)
      {
        int num2 = bones1[num1++] + num1;
        while (num1 < num2)
          this.SortBone(bones2.Items[bones1[num1++]]);
      }
    }
  }

  private void SortBone(Bone bone)
  {
    if (bone.sorted)
      return;
    Bone parent = bone.parent;
    if (parent != null)
      this.SortBone(parent);
    bone.sorted = true;
    this.updateCache.Add((IUpdatable) bone);
  }

  private static void SortReset(ExposedList<Bone> bones)
  {
    Bone[] items = bones.Items;
    int index = 0;
    for (int count = bones.Count; index < count; ++index)
    {
      Bone bone = items[index];
      if (bone.sorted)
        Skeleton.SortReset(bone.children);
      bone.sorted = false;
    }
  }

  public void UpdateWorldTransform()
  {
    ExposedList<Bone> updateCacheReset = this.updateCacheReset;
    Bone[] items1 = updateCacheReset.Items;
    int index1 = 0;
    for (int count = updateCacheReset.Count; index1 < count; ++index1)
    {
      Bone bone = items1[index1];
      bone.ax = bone.x;
      bone.ay = bone.y;
      bone.arotation = bone.rotation;
      bone.ascaleX = bone.scaleX;
      bone.ascaleY = bone.scaleY;
      bone.ashearX = bone.shearX;
      bone.ashearY = bone.shearY;
      bone.appliedValid = true;
    }
    IUpdatable[] items2 = this.updateCache.Items;
    int index2 = 0;
    for (int count = this.updateCache.Count; index2 < count; ++index2)
      items2[index2].Update();
  }

  public void UpdateWorldTransform(Bone parent)
  {
    ExposedList<Bone> updateCacheReset = this.updateCacheReset;
    Bone[] items1 = updateCacheReset.Items;
    int index1 = 0;
    for (int count = updateCacheReset.Count; index1 < count; ++index1)
    {
      Bone bone = items1[index1];
      bone.ax = bone.x;
      bone.ay = bone.y;
      bone.arotation = bone.rotation;
      bone.ascaleX = bone.scaleX;
      bone.ascaleY = bone.scaleY;
      bone.ashearX = bone.shearX;
      bone.ashearY = bone.shearY;
      bone.appliedValid = true;
    }
    Bone rootBone = this.RootBone;
    float a = parent.a;
    float b = parent.b;
    float c = parent.c;
    float d = parent.d;
    rootBone.worldX = (float) ((double) a * (double) this.x + (double) b * (double) this.y) + parent.worldX;
    rootBone.worldY = (float) ((double) c * (double) this.x + (double) d * (double) this.y) + parent.worldY;
    double degrees = (double) rootBone.rotation + 90.0 + (double) rootBone.shearY;
    float num1 = MathUtils.CosDeg(rootBone.rotation + rootBone.shearX) * rootBone.scaleX;
    float num2 = MathUtils.CosDeg((float) degrees) * rootBone.scaleY;
    float num3 = MathUtils.SinDeg(rootBone.rotation + rootBone.shearX) * rootBone.scaleX;
    float num4 = MathUtils.SinDeg((float) degrees) * rootBone.scaleY;
    rootBone.a = (float) ((double) a * (double) num1 + (double) b * (double) num3) * this.scaleX;
    rootBone.b = (float) ((double) a * (double) num2 + (double) b * (double) num4) * this.scaleX;
    rootBone.c = (float) ((double) c * (double) num1 + (double) d * (double) num3) * this.scaleY;
    rootBone.d = (float) ((double) c * (double) num2 + (double) d * (double) num4) * this.scaleY;
    ExposedList<IUpdatable> updateCache = this.updateCache;
    IUpdatable[] items2 = updateCache.Items;
    int index2 = 0;
    for (int count = updateCache.Count; index2 < count; ++index2)
    {
      IUpdatable updatable = items2[index2];
      if (updatable != rootBone)
        updatable.Update();
    }
  }

  public void SetToSetupPose()
  {
    this.SetBonesToSetupPose();
    this.SetSlotsToSetupPose();
  }

  public void SetBonesToSetupPose()
  {
    Bone[] items1 = this.bones.Items;
    int index1 = 0;
    for (int count = this.bones.Count; index1 < count; ++index1)
      items1[index1].SetToSetupPose();
    IkConstraint[] items2 = this.ikConstraints.Items;
    int index2 = 0;
    for (int count = this.ikConstraints.Count; index2 < count; ++index2)
    {
      IkConstraint ikConstraint = items2[index2];
      ikConstraint.mix = ikConstraint.data.mix;
      ikConstraint.bendDirection = ikConstraint.data.bendDirection;
      ikConstraint.compress = ikConstraint.data.compress;
      ikConstraint.stretch = ikConstraint.data.stretch;
    }
    TransformConstraint[] items3 = this.transformConstraints.Items;
    int index3 = 0;
    for (int count = this.transformConstraints.Count; index3 < count; ++index3)
    {
      TransformConstraint transformConstraint = items3[index3];
      TransformConstraintData data = transformConstraint.data;
      transformConstraint.rotateMix = data.rotateMix;
      transformConstraint.translateMix = data.translateMix;
      transformConstraint.scaleMix = data.scaleMix;
      transformConstraint.shearMix = data.shearMix;
    }
    PathConstraint[] items4 = this.pathConstraints.Items;
    int index4 = 0;
    for (int count = this.pathConstraints.Count; index4 < count; ++index4)
    {
      PathConstraint pathConstraint = items4[index4];
      PathConstraintData data = pathConstraint.data;
      pathConstraint.position = data.position;
      pathConstraint.spacing = data.spacing;
      pathConstraint.rotateMix = data.rotateMix;
      pathConstraint.translateMix = data.translateMix;
    }
  }

  public void SetSlotsToSetupPose()
  {
    ExposedList<Slot> slots = this.slots;
    Slot[] items = slots.Items;
    this.drawOrder.Clear();
    int index1 = 0;
    for (int count = slots.Count; index1 < count; ++index1)
      this.drawOrder.Add(items[index1]);
    int index2 = 0;
    for (int count = slots.Count; index2 < count; ++index2)
      items[index2].SetToSetupPose();
  }

  public Bone FindBone(string boneName)
  {
    if (boneName == null)
      throw new ArgumentNullException(nameof (boneName), "boneName cannot be null.");
    ExposedList<Bone> bones = this.bones;
    Bone[] items = bones.Items;
    int index = 0;
    for (int count = bones.Count; index < count; ++index)
    {
      Bone bone = items[index];
      if (bone.data.name == boneName)
        return bone;
    }
    return (Bone) null;
  }

  public int FindBoneIndex(string boneName)
  {
    if (boneName == null)
      throw new ArgumentNullException(nameof (boneName), "boneName cannot be null.");
    ExposedList<Bone> bones = this.bones;
    Bone[] items = bones.Items;
    int boneIndex = 0;
    for (int count = bones.Count; boneIndex < count; ++boneIndex)
    {
      if (items[boneIndex].data.name == boneName)
        return boneIndex;
    }
    return -1;
  }

  public Slot FindSlot(string slotName)
  {
    if (slotName == null)
      throw new ArgumentNullException(nameof (slotName), "slotName cannot be null.");
    ExposedList<Slot> slots = this.slots;
    Slot[] items = slots.Items;
    int index = 0;
    for (int count = slots.Count; index < count; ++index)
    {
      Slot slot = items[index];
      if (slot.data.name == slotName)
        return slot;
    }
    return (Slot) null;
  }

  public int FindSlotIndex(string slotName)
  {
    if (slotName == null)
      throw new ArgumentNullException(nameof (slotName), "slotName cannot be null.");
    ExposedList<Slot> slots = this.slots;
    Slot[] items = slots.Items;
    int slotIndex = 0;
    for (int count = slots.Count; slotIndex < count; ++slotIndex)
    {
      if (items[slotIndex].data.name.Equals(slotName))
        return slotIndex;
    }
    return -1;
  }

  public void SetSkin(string skinName)
  {
    this.SetSkin(this.data.FindSkin(skinName) ?? throw new ArgumentException("Skin not found: " + skinName, nameof (skinName)));
  }

  public void SetSkin(Skin newSkin)
  {
    if (newSkin != null)
    {
      if (this.skin != null)
      {
        newSkin.AttachAll(this, this.skin);
      }
      else
      {
        ExposedList<Slot> slots = this.slots;
        int slotIndex = 0;
        for (int count = slots.Count; slotIndex < count; ++slotIndex)
        {
          Slot slot = slots.Items[slotIndex];
          string attachmentName = slot.data.attachmentName;
          if (attachmentName != null)
          {
            Attachment attachment = newSkin.GetAttachment(slotIndex, attachmentName);
            if (attachment != null)
              slot.Attachment = attachment;
          }
        }
      }
    }
    this.skin = newSkin;
  }

  public Attachment GetAttachment(string slotName, string attachmentName)
  {
    return this.GetAttachment(this.data.FindSlotIndex(slotName), attachmentName);
  }

  public Attachment GetAttachment(int slotIndex, string attachmentName)
  {
    if (attachmentName == null)
      throw new ArgumentNullException(nameof (attachmentName), "attachmentName cannot be null.");
    if (this.skin != null)
    {
      Attachment attachment = this.skin.GetAttachment(slotIndex, attachmentName);
      if (attachment != null)
        return attachment;
    }
    return this.data.defaultSkin == null ? (Attachment) null : this.data.defaultSkin.GetAttachment(slotIndex, attachmentName);
  }

  public void SetAttachment(string slotName, string attachmentName)
  {
    if (slotName == null)
      throw new ArgumentNullException(nameof (slotName), "slotName cannot be null.");
    ExposedList<Slot> slots = this.slots;
    int slotIndex = 0;
    for (int count = slots.Count; slotIndex < count; ++slotIndex)
    {
      Slot slot = slots.Items[slotIndex];
      if (slot.data.name == slotName)
      {
        Attachment attachment = (Attachment) null;
        if (attachmentName != null)
        {
          attachment = this.GetAttachment(slotIndex, attachmentName);
          if (attachment == null)
            throw new Exception($"Attachment not found: {attachmentName}, for slot: {slotName}");
        }
        slot.Attachment = attachment;
        return;
      }
    }
    throw new Exception("Slot not found: " + slotName);
  }

  public IkConstraint FindIkConstraint(string constraintName)
  {
    if (constraintName == null)
      throw new ArgumentNullException(nameof (constraintName), "constraintName cannot be null.");
    ExposedList<IkConstraint> ikConstraints = this.ikConstraints;
    int index = 0;
    for (int count = ikConstraints.Count; index < count; ++index)
    {
      IkConstraint ikConstraint = ikConstraints.Items[index];
      if (ikConstraint.data.name == constraintName)
        return ikConstraint;
    }
    return (IkConstraint) null;
  }

  public TransformConstraint FindTransformConstraint(string constraintName)
  {
    if (constraintName == null)
      throw new ArgumentNullException(nameof (constraintName), "constraintName cannot be null.");
    ExposedList<TransformConstraint> transformConstraints = this.transformConstraints;
    int index = 0;
    for (int count = transformConstraints.Count; index < count; ++index)
    {
      TransformConstraint transformConstraint = transformConstraints.Items[index];
      if (transformConstraint.data.name == constraintName)
        return transformConstraint;
    }
    return (TransformConstraint) null;
  }

  public PathConstraint FindPathConstraint(string constraintName)
  {
    if (constraintName == null)
      throw new ArgumentNullException(nameof (constraintName), "constraintName cannot be null.");
    ExposedList<PathConstraint> pathConstraints = this.pathConstraints;
    int index = 0;
    for (int count = pathConstraints.Count; index < count; ++index)
    {
      PathConstraint pathConstraint = pathConstraints.Items[index];
      if (pathConstraint.data.name.Equals(constraintName))
        return pathConstraint;
    }
    return (PathConstraint) null;
  }

  public void Update(float delta) => this.time += delta;

  public void GetBounds(
    out float x,
    out float y,
    out float width,
    out float height,
    ref float[] vertexBuffer)
  {
    float[] worldVertices = vertexBuffer ?? new float[8];
    Slot[] items = this.drawOrder.Items;
    float val1_1 = (float) int.MaxValue;
    float val1_2 = (float) int.MaxValue;
    float val1_3 = (float) int.MinValue;
    float val1_4 = (float) int.MinValue;
    int index1 = 0;
    for (int count1 = this.drawOrder.Count; index1 < count1; ++index1)
    {
      Slot slot = items[index1];
      int count2 = 0;
      float[] numArray = (float[]) null;
      Attachment attachment = slot.attachment;
      if (attachment is RegionAttachment regionAttachment)
      {
        count2 = 8;
        numArray = worldVertices;
        if (numArray.Length < 8)
          numArray = worldVertices = new float[8];
        regionAttachment.ComputeWorldVertices(slot.bone, worldVertices, 0);
      }
      else if (attachment is MeshAttachment meshAttachment)
      {
        count2 = meshAttachment.WorldVerticesLength;
        numArray = worldVertices;
        if (numArray.Length < count2)
          numArray = worldVertices = new float[count2];
        meshAttachment.ComputeWorldVertices(slot, 0, count2, worldVertices, 0);
      }
      if (numArray != null)
      {
        for (int index2 = 0; index2 < count2; index2 += 2)
        {
          float val2_1 = numArray[index2];
          float val2_2 = numArray[index2 + 1];
          val1_1 = Math.Min(val1_1, val2_1);
          val1_2 = Math.Min(val1_2, val2_2);
          val1_3 = Math.Max(val1_3, val2_1);
          val1_4 = Math.Max(val1_4, val2_2);
        }
      }
    }
    x = val1_1;
    y = val1_2;
    width = val1_3 - val1_1;
    height = val1_4 - val1_2;
    vertexBuffer = worldVertices;
  }
}
