// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.AttachmentTools.SkinUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Spine.Unity.Modules.AttachmentTools;

public static class SkinUtilities
{
  public static Skin UnshareSkin(
    this Skeleton skeleton,
    bool includeDefaultSkin,
    bool unshareAttachments,
    AnimationState state = null)
  {
    Skin clonedSkin = skeleton.GetClonedSkin("cloned skin", includeDefaultSkin, unshareAttachments);
    skeleton.SetSkin(clonedSkin);
    if (state != null)
    {
      skeleton.SetToSetupPose();
      state.Apply(skeleton);
    }
    return clonedSkin;
  }

  public static Skin GetClonedSkin(
    this Skeleton skeleton,
    string newSkinName,
    bool includeDefaultSkin = false,
    bool cloneAttachments = false,
    bool cloneMeshesAsLinked = true)
  {
    Skin destination = new Skin(newSkinName);
    Skin defaultSkin = skeleton.data.DefaultSkin;
    Skin skin = skeleton.skin;
    if (includeDefaultSkin)
      defaultSkin.CopyTo(destination, true, cloneAttachments, cloneMeshesAsLinked);
    if (skin != null)
      skin.CopyTo(destination, true, cloneAttachments, cloneMeshesAsLinked);
    return destination;
  }

  public static Skin GetClone(this Skin original)
  {
    Skin clone = new Skin(original.name + " clone");
    Dictionary<Skin.AttachmentKeyTuple, Attachment> attachments = clone.Attachments;
    foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> attachment in original.Attachments)
      attachments[attachment.Key] = attachment.Value;
    return clone;
  }

  public static void SetAttachment(
    this Skin skin,
    string slotName,
    string keyName,
    Attachment attachment,
    Skeleton skeleton)
  {
    int slotIndex = skeleton.FindSlotIndex(slotName);
    if (skeleton == null)
      throw new ArgumentNullException(nameof (skeleton), "skeleton cannot be null.");
    if (slotIndex == -1)
      throw new ArgumentException($"Slot '{slotName}' does not exist in skeleton.", nameof (slotName));
    skin.AddAttachment(slotIndex, keyName, attachment);
  }

  public static void AddAttachments(this Skin skin, Skin otherSkin)
  {
    if (otherSkin == null)
      return;
    otherSkin.CopyTo(skin, true, false);
  }

  public static Attachment GetAttachment(
    this Skin skin,
    string slotName,
    string keyName,
    Skeleton skeleton)
  {
    int slotIndex = skeleton.FindSlotIndex(slotName);
    if (skeleton == null)
      throw new ArgumentNullException(nameof (skeleton), "skeleton cannot be null.");
    if (slotIndex == -1)
      throw new ArgumentException($"Slot '{slotName}' does not exist in skeleton.", nameof (slotName));
    return skin.GetAttachment(slotIndex, keyName);
  }

  public static void SetAttachment(
    this Skin skin,
    int slotIndex,
    string keyName,
    Attachment attachment)
  {
    skin.AddAttachment(slotIndex, keyName, attachment);
  }

  public static void RemoveAttachment(
    this Skin skin,
    string slotName,
    string keyName,
    SkeletonData skeletonData)
  {
    int slotIndex = skeletonData.FindSlotIndex(slotName);
    if (skeletonData == null)
      throw new ArgumentNullException(nameof (skeletonData), "skeletonData cannot be null.");
    if (slotIndex == -1)
      throw new ArgumentException($"Slot '{slotName}' does not exist in skeleton.", nameof (slotName));
    skin.RemoveAttachment(slotIndex, keyName);
  }

  public static void Clear(this Skin skin) => skin.Attachments.Clear();

  public static void Append(this Skin destination, Skin source)
  {
    source.CopyTo(destination, true, false);
  }

  public static void CopyTo(
    this Skin source,
    Skin destination,
    bool overwrite,
    bool cloneAttachments,
    bool cloneMeshesAsLinked = true)
  {
    Dictionary<Skin.AttachmentKeyTuple, Attachment> attachments1 = source.Attachments;
    Dictionary<Skin.AttachmentKeyTuple, Attachment> attachments2 = destination.Attachments;
    if (cloneAttachments)
    {
      if (overwrite)
      {
        foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> keyValuePair in attachments1)
          attachments2[keyValuePair.Key] = keyValuePair.Value.GetClone(cloneMeshesAsLinked);
      }
      else
      {
        foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> keyValuePair in attachments1)
        {
          if (!attachments2.ContainsKey(keyValuePair.Key))
            attachments2.Add(keyValuePair.Key, keyValuePair.Value.GetClone(cloneMeshesAsLinked));
        }
      }
    }
    else if (overwrite)
    {
      foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> keyValuePair in attachments1)
        attachments2[keyValuePair.Key] = keyValuePair.Value;
    }
    else
    {
      foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> keyValuePair in attachments1)
      {
        if (!attachments2.ContainsKey(keyValuePair.Key))
          attachments2.Add(keyValuePair.Key, keyValuePair.Value);
      }
    }
  }
}
