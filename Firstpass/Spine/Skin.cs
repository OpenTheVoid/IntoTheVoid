// Decompiled with JetBrains decompiler
// Type: Spine.Skin
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Spine;

public class Skin
{
  internal string name;
  private Dictionary<Skin.AttachmentKeyTuple, Attachment> attachments = new Dictionary<Skin.AttachmentKeyTuple, Attachment>((IEqualityComparer<Skin.AttachmentKeyTuple>) Skin.AttachmentKeyTupleComparer.Instance);

  public string Name => this.name;

  public Dictionary<Skin.AttachmentKeyTuple, Attachment> Attachments => this.attachments;

  public Skin(string name)
  {
    this.name = name != null ? name : throw new ArgumentNullException(nameof (name), "name cannot be null.");
  }

  public void AddAttachment(int slotIndex, string name, Attachment attachment)
  {
    this.attachments[new Skin.AttachmentKeyTuple(slotIndex, name)] = attachment != null ? attachment : throw new ArgumentNullException(nameof (attachment), "attachment cannot be null.");
  }

  public Attachment GetAttachment(int slotIndex, string name)
  {
    Attachment attachment;
    this.attachments.TryGetValue(new Skin.AttachmentKeyTuple(slotIndex, name), out attachment);
    return attachment;
  }

  public void RemoveAttachment(int slotIndex, string name)
  {
    if (slotIndex < 0)
      throw new ArgumentOutOfRangeException(nameof (slotIndex), "slotIndex must be >= 0");
    this.attachments.Remove(new Skin.AttachmentKeyTuple(slotIndex, name));
  }

  public void FindNamesForSlot(int slotIndex, List<string> names)
  {
    if (names == null)
      throw new ArgumentNullException(nameof (names), "names cannot be null.");
    foreach (Skin.AttachmentKeyTuple key in this.attachments.Keys)
    {
      if (key.slotIndex == slotIndex)
        names.Add(key.name);
    }
  }

  public void FindAttachmentsForSlot(int slotIndex, List<Attachment> attachments)
  {
    if (attachments == null)
      throw new ArgumentNullException(nameof (attachments), "attachments cannot be null.");
    foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> attachment in this.attachments)
    {
      if (attachment.Key.slotIndex == slotIndex)
        attachments.Add(attachment.Value);
    }
  }

  public override string ToString() => this.name;

  internal void AttachAll(Skeleton skeleton, Skin oldSkin)
  {
    foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> attachment1 in oldSkin.attachments)
    {
      int slotIndex = attachment1.Key.slotIndex;
      Slot slot = skeleton.slots.Items[slotIndex];
      if (slot.Attachment == attachment1.Value)
      {
        Attachment attachment2 = this.GetAttachment(slotIndex, attachment1.Key.name);
        if (attachment2 != null)
          slot.Attachment = attachment2;
      }
    }
  }

  public struct AttachmentKeyTuple
  {
    public readonly int slotIndex;
    public readonly string name;
    internal readonly int nameHashCode;

    public AttachmentKeyTuple(int slotIndex, string name)
    {
      this.slotIndex = slotIndex;
      this.name = name;
      this.nameHashCode = this.name.GetHashCode();
    }
  }

  private class AttachmentKeyTupleComparer : IEqualityComparer<Skin.AttachmentKeyTuple>
  {
    internal static readonly Skin.AttachmentKeyTupleComparer Instance = new Skin.AttachmentKeyTupleComparer();

    bool IEqualityComparer<Skin.AttachmentKeyTuple>.Equals(
      Skin.AttachmentKeyTuple o1,
      Skin.AttachmentKeyTuple o2)
    {
      return o1.slotIndex == o2.slotIndex && o1.nameHashCode == o2.nameHashCode && string.Equals(o1.name, o2.name, StringComparison.Ordinal);
    }

    int IEqualityComparer<Skin.AttachmentKeyTuple>.GetHashCode(Skin.AttachmentKeyTuple o)
    {
      return o.slotIndex;
    }
  }
}
