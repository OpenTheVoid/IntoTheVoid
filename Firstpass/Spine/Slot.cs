// Decompiled with JetBrains decompiler
// Type: Spine.Slot
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class Slot
{
  internal SlotData data;
  internal Bone bone;
  internal float r;
  internal float g;
  internal float b;
  internal float a;
  internal float r2;
  internal float g2;
  internal float b2;
  internal bool hasSecondColor;
  internal Attachment attachment;
  internal float attachmentTime;
  internal ExposedList<float> attachmentVertices = new ExposedList<float>();

  public Slot(SlotData data, Bone bone)
  {
    if (data == null)
      throw new ArgumentNullException(nameof (data), "data cannot be null.");
    if (bone == null)
      throw new ArgumentNullException(nameof (bone), "bone cannot be null.");
    this.data = data;
    this.bone = bone;
    if (data.hasSecondColor)
      this.r2 = this.g2 = this.b2 = 0.0f;
    this.SetToSetupPose();
  }

  public Slot(Slot slot, Bone bone)
  {
    if (slot == null)
      throw new ArgumentNullException(nameof (slot), "slot cannot be null.");
    if (bone == null)
      throw new ArgumentNullException(nameof (bone), "bone cannot be null.");
    this.data = slot.data;
    this.bone = bone;
    this.r = slot.r;
    this.g = slot.g;
    this.b = slot.b;
    this.a = slot.a;
    if (slot.hasSecondColor)
    {
      this.r2 = slot.r2;
      this.g2 = slot.g2;
      this.b2 = slot.b2;
    }
    else
      this.r2 = this.g2 = this.b2 = 0.0f;
    this.hasSecondColor = slot.hasSecondColor;
    this.attachment = slot.attachment;
    this.attachmentTime = slot.attachmentTime;
  }

  public SlotData Data => this.data;

  public Bone Bone => this.bone;

  public Skeleton Skeleton => this.bone.skeleton;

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

  public float R2
  {
    get => this.r2;
    set => this.r2 = value;
  }

  public float G2
  {
    get => this.g2;
    set => this.g2 = value;
  }

  public float B2
  {
    get => this.b2;
    set => this.b2 = value;
  }

  public bool HasSecondColor
  {
    get => this.data.hasSecondColor;
    set => this.data.hasSecondColor = value;
  }

  public Attachment Attachment
  {
    get => this.attachment;
    set
    {
      if (this.attachment == value)
        return;
      this.attachment = value;
      this.attachmentTime = this.bone.skeleton.time;
      this.attachmentVertices.Clear(false);
    }
  }

  public float AttachmentTime
  {
    get => this.bone.skeleton.time - this.attachmentTime;
    set => this.attachmentTime = this.bone.skeleton.time - value;
  }

  public ExposedList<float> AttachmentVertices
  {
    get => this.attachmentVertices;
    set
    {
      this.attachmentVertices = this.attachmentVertices != null ? value : throw new ArgumentNullException("attachmentVertices", "attachmentVertices cannot be null.");
    }
  }

  public void SetToSetupPose()
  {
    this.r = this.data.r;
    this.g = this.data.g;
    this.b = this.data.b;
    this.a = this.data.a;
    if (this.HasSecondColor)
    {
      this.r2 = this.data.r2;
      this.g2 = this.data.g2;
      this.b2 = this.data.b2;
    }
    if (this.data.attachmentName == null)
    {
      this.Attachment = (Attachment) null;
    }
    else
    {
      this.attachment = (Attachment) null;
      this.Attachment = this.bone.skeleton.GetAttachment(this.data.index, this.data.attachmentName);
    }
  }

  public override string ToString() => this.data.name;
}
