// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.AnimationWarping
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class AnimationWarping : OffsetModifier
{
  [Tooltip("Reference to the Animator component to use")]
  public Animator animator;
  [Tooltip("Using effector.positionOffset or effector.position with effector.positionWeight? The former will enable you to use effector.position for other things, the latter will weigh in the effectors, hence using Reach and Pull in the process.")]
  public AnimationWarping.EffectorMode effectorMode;
  [Space(10f)]
  [Tooltip("The array of warps, can have multiple simultaneous warps.")]
  public AnimationWarping.Warp[] warps;
  private AnimationWarping.EffectorMode lastMode;

  protected override void Start()
  {
    base.Start();
    this.lastMode = this.effectorMode;
  }

  public float GetWarpWeight(int warpIndex)
  {
    if (warpIndex < 0)
    {
      Debug.LogError((object) "Warp index out of range.");
      return 0.0f;
    }
    if (warpIndex >= this.warps.Length)
    {
      Debug.LogError((object) "Warp index out of range.");
      return 0.0f;
    }
    if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Animator unassigned in AnimationWarping");
      return 0.0f;
    }
    AnimatorStateInfo animatorStateInfo = this.animator.GetCurrentAnimatorStateInfo(this.warps[warpIndex].animationLayer);
    return !animatorStateInfo.IsName(this.warps[warpIndex].animationState) ? 0.0f : this.warps[warpIndex].weightCurve.Evaluate(animatorStateInfo.normalizedTime - (float) (int) animatorStateInfo.normalizedTime);
  }

  protected override void OnModifyOffset()
  {
    for (int warpIndex = 0; warpIndex < this.warps.Length; ++warpIndex)
    {
      float warpWeight = this.GetWarpWeight(warpIndex);
      Vector3 vector3 = this.warps[warpIndex].warpTo.position - this.warps[warpIndex].warpFrom.position;
      switch (this.effectorMode)
      {
        case AnimationWarping.EffectorMode.PositionOffset:
          this.ik.solver.GetEffector(this.warps[warpIndex].effector).positionOffset += vector3 * warpWeight * this.weight;
          break;
        case AnimationWarping.EffectorMode.Position:
          this.ik.solver.GetEffector(this.warps[warpIndex].effector).position = this.ik.solver.GetEffector(this.warps[warpIndex].effector).bone.position + vector3;
          this.ik.solver.GetEffector(this.warps[warpIndex].effector).positionWeight = this.weight * warpWeight;
          break;
      }
    }
    if (this.lastMode == AnimationWarping.EffectorMode.Position && this.effectorMode == AnimationWarping.EffectorMode.PositionOffset)
    {
      foreach (AnimationWarping.Warp warp in this.warps)
        this.ik.solver.GetEffector(warp.effector).positionWeight = 0.0f;
    }
    this.lastMode = this.effectorMode;
  }

  private void OnDisable()
  {
    if (this.effectorMode != AnimationWarping.EffectorMode.Position)
      return;
    foreach (AnimationWarping.Warp warp in this.warps)
      this.ik.solver.GetEffector(warp.effector).positionWeight = 0.0f;
  }

  [Serializable]
  public struct Warp
  {
    [Tooltip("Layer of the 'Animation State' in the Animator.")]
    public int animationLayer;
    [Tooltip("Name of the state in the Animator to warp.")]
    public string animationState;
    [Tooltip("Warping weight by normalized time of the animation state.")]
    public AnimationCurve weightCurve;
    [Tooltip("Animated point to warp from. This should be in character space so keep this Transform parented to the root of the character.")]
    public Transform warpFrom;
    [Tooltip("World space point to warp to.")]
    public Transform warpTo;
    [Tooltip("Which FBBIK effector to use?")]
    public FullBodyBipedEffector effector;
  }

  [Serializable]
  public enum EffectorMode
  {
    PositionOffset,
    Position,
  }
}
