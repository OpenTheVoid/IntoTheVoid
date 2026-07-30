// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.MecanimToAnimationHandleExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class MecanimToAnimationHandleExample : StateMachineBehaviour
{
  private SkeletonAnimationHandleExample animationHandle;
  private bool initialized;

  public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
  {
    if (!this.initialized)
    {
      this.animationHandle = animator.GetComponent<SkeletonAnimationHandleExample>();
      this.initialized = true;
    }
    this.animationHandle.PlayAnimationForState(stateInfo.shortNameHash, layerIndex);
  }
}
