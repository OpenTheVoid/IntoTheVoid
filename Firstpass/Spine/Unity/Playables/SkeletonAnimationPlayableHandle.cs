// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Playables.SkeletonAnimationPlayableHandle
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Playables;

[AddComponentMenu("Spine/Playables/SkeletonAnimation Playable Handle (Playables)")]
public class SkeletonAnimationPlayableHandle : SpinePlayableHandleBase
{
  public SkeletonAnimation skeletonAnimation;

  public override Skeleton Skeleton => this.skeletonAnimation.Skeleton;

  public override SkeletonData SkeletonData => this.skeletonAnimation.Skeleton.data;
}
