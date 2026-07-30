// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.CombinedSkin
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Spine.Unity.Modules.AttachmentTools;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class CombinedSkin : MonoBehaviour
{
  [SpineSkin("", "", true, false, false)]
  public List<string> skinsToCombine;
  private Skin combinedSkin;

  private void Start()
  {
    ISkeletonComponent component = this.GetComponent<ISkeletonComponent>();
    if (component == null)
      return;
    Skeleton skeleton = component.Skeleton;
    if (skeleton == null)
      return;
    this.combinedSkin = this.combinedSkin ?? new Skin("combined");
    this.combinedSkin.Clear();
    foreach (string skinName in this.skinsToCombine)
    {
      Skin skin = skeleton.Data.FindSkin(skinName);
      if (skin != null)
        this.combinedSkin.AddAttachments(skin);
    }
    skeleton.SetSkin(this.combinedSkin);
    skeleton.SetToSetupPose();
    if (!(component is IAnimationStateComponent animationStateComponent))
      return;
    animationStateComponent.AnimationState.Apply(skeleton);
  }
}
