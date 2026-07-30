// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SpineAttachment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine.Unity;

public class SpineAttachment : SpineAttributeBase
{
  public bool returnAttachmentPath;
  public bool currentSkinOnly;
  public bool placeholdersOnly;
  public string skinField = "";
  public string slotField = "";

  public SpineAttachment(
    bool currentSkinOnly = true,
    bool returnAttachmentPath = false,
    bool placeholdersOnly = false,
    string slotField = "",
    string dataField = "",
    string skinField = "",
    bool includeNone = true,
    bool fallbackToTextField = false)
  {
    this.currentSkinOnly = currentSkinOnly;
    this.returnAttachmentPath = returnAttachmentPath;
    this.placeholdersOnly = placeholdersOnly;
    this.slotField = slotField;
    this.dataField = dataField;
    this.skinField = skinField;
    this.includeNone = includeNone;
    this.fallbackToTextField = fallbackToTextField;
  }

  public static SpineAttachment.Hierarchy GetHierarchy(string fullPath)
  {
    return new SpineAttachment.Hierarchy(fullPath);
  }

  public static Attachment GetAttachment(string attachmentPath, SkeletonData skeletonData)
  {
    SpineAttachment.Hierarchy hierarchy = SpineAttachment.GetHierarchy(attachmentPath);
    return !string.IsNullOrEmpty(hierarchy.name) ? skeletonData.FindSkin(hierarchy.skin).GetAttachment(skeletonData.FindSlotIndex(hierarchy.slot), hierarchy.name) : (Attachment) null;
  }

  public static Attachment GetAttachment(string attachmentPath, SkeletonDataAsset skeletonDataAsset)
  {
    return SpineAttachment.GetAttachment(attachmentPath, skeletonDataAsset.GetSkeletonData(true));
  }

  public struct Hierarchy
  {
    public string skin;
    public string slot;
    public string name;

    public Hierarchy(string fullPath)
    {
      string[] strArray = fullPath.Split(new char[1]{ '/' }, StringSplitOptions.RemoveEmptyEntries);
      if (strArray.Length == 0)
      {
        this.skin = "";
        this.slot = "";
        this.name = "";
      }
      else
      {
        this.skin = strArray.Length >= 2 ? strArray[0] : throw new Exception($"Cannot generate Attachment Hierarchy from string! Not enough components! [{fullPath}]");
        this.slot = strArray[1];
        this.name = "";
        for (int index = 2; index < strArray.Length; ++index)
          this.name += strArray[index];
      }
    }
  }
}
