// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpawnSkeletonGraphicExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpawnSkeletonGraphicExample : MonoBehaviour
{
  public SkeletonDataAsset skeletonDataAsset;
  [SpineAnimation("", "skeletonDataAsset", true, false)]
  public string startingAnimation;
  [SpineSkin("", "skeletonDataAsset", true, false, false)]
  public string startingSkin = "base";
  public Material skeletonGraphicMaterial;

  private IEnumerator Start()
  {
    SpawnSkeletonGraphicExample skeletonGraphicExample = this;
    if (!((Object) skeletonGraphicExample.skeletonDataAsset == (Object) null))
    {
      skeletonGraphicExample.skeletonDataAsset.GetSkeletonData(false);
      yield return (object) new WaitForSeconds(1f);
      SkeletonGraphic skeletonGraphic = SkeletonGraphic.NewSkeletonGraphicGameObject(skeletonGraphicExample.skeletonDataAsset, skeletonGraphicExample.transform, skeletonGraphicExample.skeletonGraphicMaterial);
      skeletonGraphic.gameObject.name = "SkeletonGraphic Instance";
      skeletonGraphic.Initialize(false);
      skeletonGraphic.Skeleton.SetSkin(skeletonGraphicExample.startingSkin);
      skeletonGraphic.Skeleton.SetSlotsToSetupPose();
      skeletonGraphic.AnimationState.SetAnimation(0, skeletonGraphicExample.startingAnimation, true);
    }
  }
}
