// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.MixAndMatch
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Spine.Unity.Modules.AttachmentTools;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class MixAndMatch : MonoBehaviour
{
  [SpineSkin("", "", true, false, false)]
  public string templateAttachmentsSkin = "base";
  public Material sourceMaterial;
  [Header("Visor")]
  public Sprite visorSprite;
  [SpineSlot("", "", false, true, false)]
  public string visorSlot;
  [SpineAttachment(true, false, false, "visorSlot", "", "baseSkinName", true, false)]
  public string visorKey = "goggles";
  [Header("Gun")]
  public Sprite gunSprite;
  [SpineSlot("", "", false, true, false)]
  public string gunSlot;
  [SpineAttachment(true, false, false, "gunSlot", "", "baseSkinName", true, false)]
  public string gunKey = "gun";
  [Header("Runtime Repack")]
  public bool repack = true;
  public BoundingBoxFollower bbFollower;
  [Header("Do not assign")]
  public Texture2D runtimeAtlas;
  public Material runtimeMaterial;
  private Skin customSkin;

  private void OnValidate()
  {
    if (!((Object) this.sourceMaterial == (Object) null))
      return;
    SkeletonAnimation component = this.GetComponent<SkeletonAnimation>();
    if (!((Object) component != (Object) null))
      return;
    this.sourceMaterial = component.SkeletonDataAsset.atlasAssets[0].PrimaryMaterial;
  }

  private IEnumerator Start()
  {
    yield return (object) new WaitForSeconds(1f);
    this.Apply();
  }

  private void Apply()
  {
    SkeletonAnimation component = this.GetComponent<SkeletonAnimation>();
    Skeleton skeleton = component.Skeleton;
    this.customSkin = this.customSkin ?? new Skin("custom skin");
    Skin skin1 = skeleton.Data.FindSkin(this.templateAttachmentsSkin);
    int slotIndex1 = skeleton.FindSlotIndex(this.visorSlot);
    Attachment remappedClone1 = skin1.GetAttachment(slotIndex1, this.visorKey).GetRemappedClone(this.visorSprite, this.sourceMaterial);
    this.customSkin.SetAttachment(slotIndex1, this.visorKey, remappedClone1);
    int slotIndex2 = skeleton.FindSlotIndex(this.gunSlot);
    Attachment remappedClone2 = skin1.GetAttachment(slotIndex2, this.gunKey).GetRemappedClone(this.gunSprite, this.sourceMaterial);
    if (remappedClone2 != null)
      this.customSkin.SetAttachment(slotIndex2, this.gunKey, remappedClone2);
    if (this.repack)
    {
      Skin skin2 = new Skin("repacked skin");
      skin2.AddAttachments(skeleton.Data.DefaultSkin);
      skin2.AddAttachments(this.customSkin);
      Skin repackedSkin = skin2.GetRepackedSkin("repacked skin", this.sourceMaterial, out this.runtimeMaterial, out this.runtimeAtlas);
      skeleton.SetSkin(repackedSkin);
      if ((Object) this.bbFollower != (Object) null)
        this.bbFollower.Initialize(true);
    }
    else
      skeleton.SetSkin(this.customSkin);
    skeleton.SetSlotsToSetupPose();
    component.Update(0.0f);
    Resources.UnloadUnusedAssets();
  }
}
