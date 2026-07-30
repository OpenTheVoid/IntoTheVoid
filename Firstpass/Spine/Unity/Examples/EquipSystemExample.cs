// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.EquipSystemExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Spine.Unity.Modules.AttachmentTools;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class EquipSystemExample : MonoBehaviour, IHasSkeletonDataAsset
{
  public SkeletonDataAsset skeletonDataAsset;
  public Material sourceMaterial;
  public bool applyPMA = true;
  public List<EquipSystemExample.EquipHook> equippables = new List<EquipSystemExample.EquipHook>();
  public EquipsVisualsComponentExample target;
  public Dictionary<EquipAssetExample, Attachment> cachedAttachments = new Dictionary<EquipAssetExample, Attachment>();

  SkeletonDataAsset IHasSkeletonDataAsset.SkeletonDataAsset => this.skeletonDataAsset;

  public void Equip(EquipAssetExample asset)
  {
    EquipSystemExample.EquipType equipType = asset.equipType;
    EquipSystemExample.EquipHook equipHook = this.equippables.Find((Predicate<EquipSystemExample.EquipHook>) (x => x.type == equipType));
    int slotIndex = this.skeletonDataAsset.GetSkeletonData(true).FindSlotIndex(equipHook.slot);
    Attachment attachmentFromEquipAsset = this.GenerateAttachmentFromEquipAsset(asset, slotIndex, equipHook.templateSkin, equipHook.templateAttachment);
    this.target.Equip(slotIndex, equipHook.templateAttachment, attachmentFromEquipAsset);
  }

  private Attachment GenerateAttachmentFromEquipAsset(
    EquipAssetExample asset,
    int slotIndex,
    string templateSkinName,
    string templateAttachmentName)
  {
    Attachment remappedClone;
    this.cachedAttachments.TryGetValue(asset, out remappedClone);
    if (remappedClone == null)
    {
      remappedClone = this.skeletonDataAsset.GetSkeletonData(true).FindSkin(templateSkinName).GetAttachment(slotIndex, templateAttachmentName).GetRemappedClone(asset.sprite, this.sourceMaterial, this.applyPMA);
      this.cachedAttachments.Add(asset, remappedClone);
    }
    return remappedClone;
  }

  public void Done() => this.target.OptimizeSkin();

  [Serializable]
  public class EquipHook
  {
    public EquipSystemExample.EquipType type;
    [SpineSlot("", "", false, true, false)]
    public string slot;
    [SpineSkin("", "", true, false, false)]
    public string templateSkin;
    [SpineAttachment(true, false, false, "", "", "templateSkin", true, false)]
    public string templateAttachment;
  }

  public enum EquipType
  {
    Gun,
    Goggles,
  }
}
