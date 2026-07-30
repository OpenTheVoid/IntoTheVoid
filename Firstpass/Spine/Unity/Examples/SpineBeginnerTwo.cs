// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineBeginnerTwo
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineBeginnerTwo : MonoBehaviour
{
  [SpineAnimation("", "", true, false)]
  public string runAnimationName;
  [SpineAnimation("", "", true, false)]
  public string idleAnimationName;
  [SpineAnimation("", "", true, false)]
  public string walkAnimationName;
  [SpineAnimation("", "", true, false)]
  public string shootAnimationName;
  [Header("Transitions")]
  [SpineAnimation("", "", true, false)]
  public string idleTurnAnimationName;
  [SpineAnimation("", "", true, false)]
  public string runToIdleAnimationName;
  public float runWalkDuration = 1.5f;
  private SkeletonAnimation skeletonAnimation;
  public Spine.AnimationState spineAnimationState;
  public Skeleton skeleton;

  private void Start()
  {
    this.skeletonAnimation = this.GetComponent<SkeletonAnimation>();
    this.spineAnimationState = this.skeletonAnimation.AnimationState;
    this.skeleton = this.skeletonAnimation.Skeleton;
    this.StartCoroutine(this.DoDemoRoutine());
  }

  private IEnumerator DoDemoRoutine()
  {
    while (true)
    {
      this.spineAnimationState.SetAnimation(0, this.walkAnimationName, true);
      yield return (object) new WaitForSeconds(this.runWalkDuration);
      this.spineAnimationState.SetAnimation(0, this.runAnimationName, true);
      yield return (object) new WaitForSeconds(this.runWalkDuration);
      this.spineAnimationState.SetAnimation(0, this.runToIdleAnimationName, false);
      this.spineAnimationState.AddAnimation(0, this.idleAnimationName, true, 0.0f);
      yield return (object) new WaitForSeconds(1f);
      this.skeleton.ScaleX = -1f;
      this.spineAnimationState.SetAnimation(0, this.idleTurnAnimationName, false);
      this.spineAnimationState.AddAnimation(0, this.idleAnimationName, true, 0.0f);
      yield return (object) new WaitForSeconds(0.5f);
      this.skeleton.ScaleX = 1f;
      this.spineAnimationState.SetAnimation(0, this.idleTurnAnimationName, false);
      this.spineAnimationState.AddAnimation(0, this.idleAnimationName, true, 0.0f);
      yield return (object) new WaitForSeconds(0.5f);
    }
  }
}
