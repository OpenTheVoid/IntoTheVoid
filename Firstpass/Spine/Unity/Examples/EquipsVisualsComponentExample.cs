// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.EquipsVisualsComponentExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Spine.Unity.Modules.AttachmentTools;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class EquipsVisualsComponentExample : MonoBehaviour
{
  public SkeletonAnimation skeletonAnimation;
  [SpineSkin("", "", true, false, false)]
  public string templateSkinName;
  private Skin equipsSkin;
  private Skin collectedSkin;
  public Material runtimeMaterial;
  public Texture2D runtimeAtlas;

  private void Start()
  {
    this.equipsSkin = new Skin("Equips");
    Skin skin = this.skeletonAnimation.Skeleton.Data.FindSkin(this.templateSkinName);
    if (skin != null)
      this.equipsSkin.AddAttachments(skin);
    this.skeletonAnimation.Skeleton.Skin = this.equipsSkin;
    this.RefreshSkeletonAttachments();
  }

  public void Equip(int slotIndex, string attachmentName, Attachment attachment)
  {
    this.equipsSkin.AddAttachment(slotIndex, attachmentName, attachment);
    this.skeletonAnimation.Skeleton.SetSkin(this.equipsSkin);
    this.RefreshSkeletonAttachments();
  }

  public void OptimizeSkin()
  {
    this.collectedSkin = this.collectedSkin ?? new Skin("Collected skin");
    this.collectedSkin.Clear();
    this.collectedSkin.AddAttachments(this.skeletonAnimation.Skeleton.Data.DefaultSkin);
    this.collectedSkin.AddAttachments(this.equipsSkin);
    Skin repackedSkin = this.collectedSkin.GetRepackedSkin("Repacked skin", this.skeletonAnimation.SkeletonDataAsset.atlasAssets[0].PrimaryMaterial, out this.runtimeMaterial, out this.runtimeAtlas);
    this.collectedSkin.Clear();
    this.skeletonAnimation.Skeleton.Skin = repackedSkin;
    this.RefreshSkeletonAttachments();
  }

  private void RefreshSkeletonAttachments()
  {
    this.skeletonAnimation.Skeleton.SetSlotsToSetupPose();
    this.skeletonAnimation.AnimationState.Apply(this.skeletonAnimation.Skeleton);
  }
}
