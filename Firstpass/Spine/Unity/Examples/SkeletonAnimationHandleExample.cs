// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SkeletonAnimationHandleExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SkeletonAnimationHandleExample : MonoBehaviour
{
  public SkeletonAnimation skeletonAnimation;
  public List<SkeletonAnimationHandleExample.StateNameToAnimationReference> statesAndAnimations = new List<SkeletonAnimationHandleExample.StateNameToAnimationReference>();
  public List<SkeletonAnimationHandleExample.AnimationTransition> transitions = new List<SkeletonAnimationHandleExample.AnimationTransition>();

  public Spine.Animation TargetAnimation { get; private set; }

  private void Awake()
  {
    foreach (SkeletonAnimationHandleExample.StateNameToAnimationReference statesAndAnimation in this.statesAndAnimations)
      statesAndAnimation.animation.Initialize();
    foreach (SkeletonAnimationHandleExample.AnimationTransition transition in this.transitions)
    {
      transition.from.Initialize();
      transition.to.Initialize();
      transition.transition.Initialize();
    }
  }

  public void SetFlip(float horizontal)
  {
    if ((double) horizontal == 0.0)
      return;
    this.skeletonAnimation.Skeleton.ScaleX = (double) horizontal > 0.0 ? 1f : -1f;
  }

  public void PlayAnimationForState(string stateShortName, int layerIndex)
  {
    this.PlayAnimationForState(this.StringToHash(stateShortName), layerIndex);
  }

  public void PlayAnimationForState(int shortNameHash, int layerIndex)
  {
    Spine.Animation animationForState = this.GetAnimationForState(shortNameHash);
    if (animationForState == null)
      return;
    this.PlayNewAnimation(animationForState, layerIndex);
  }

  public Spine.Animation GetAnimationForState(string stateShortName)
  {
    return this.GetAnimationForState(this.StringToHash(stateShortName));
  }

  public Spine.Animation GetAnimationForState(int shortNameHash)
  {
    SkeletonAnimationHandleExample.StateNameToAnimationReference animationReference = this.statesAndAnimations.Find((Predicate<SkeletonAnimationHandleExample.StateNameToAnimationReference>) (entry => this.StringToHash(entry.stateName) == shortNameHash));
    return (Spine.Animation) (animationReference == null ? (AnimationReferenceAsset) null : animationReference.animation);
  }

  public void PlayNewAnimation(Spine.Animation target, int layerIndex)
  {
    Spine.Animation animation = (Spine.Animation) null;
    Spine.Animation currentAnimation = this.GetCurrentAnimation(layerIndex);
    if (currentAnimation != null)
      animation = this.TryGetTransition(currentAnimation, target);
    if (animation != null)
    {
      this.skeletonAnimation.AnimationState.SetAnimation(layerIndex, animation, false);
      this.skeletonAnimation.AnimationState.AddAnimation(layerIndex, target, true, 0.0f);
    }
    else
      this.skeletonAnimation.AnimationState.SetAnimation(layerIndex, target, true);
    this.TargetAnimation = target;
  }

  public void PlayOneShot(Spine.Animation oneShot, int layerIndex)
  {
    Spine.AnimationState animationState = this.skeletonAnimation.AnimationState;
    animationState.SetAnimation(0, oneShot, false);
    Spine.Animation transition = this.TryGetTransition(oneShot, this.TargetAnimation);
    if (transition != null)
      animationState.AddAnimation(0, transition, false, 0.0f);
    animationState.AddAnimation(0, this.TargetAnimation, true, 0.0f);
  }

  private Spine.Animation TryGetTransition(Spine.Animation from, Spine.Animation to)
  {
    foreach (SkeletonAnimationHandleExample.AnimationTransition transition in this.transitions)
    {
      if (transition.from.Animation == from && transition.to.Animation == to)
        return transition.transition.Animation;
    }
    return (Spine.Animation) null;
  }

  private Spine.Animation GetCurrentAnimation(int layerIndex)
  {
    return this.skeletonAnimation.AnimationState.GetCurrent(layerIndex)?.Animation;
  }

  private int StringToHash(string s) => Animator.StringToHash(s);

  [Serializable]
  public class StateNameToAnimationReference
  {
    public string stateName;
    public AnimationReferenceAsset animation;
  }

  [Serializable]
  public class AnimationTransition
  {
    public AnimationReferenceAsset from;
    public AnimationReferenceAsset to;
    public AnimationReferenceAsset transition;
  }
}
