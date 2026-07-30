// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ReachInternalTools
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

public class ReachInternalTools : MonoBehaviour
{
  public static float GetAnimatorClipLength(Animator _animator, string _clipName)
  {
    float animatorClipLength = -1f;
    RuntimeAnimatorController animatorController = _animator.runtimeAnimatorController;
    for (int index = 0; index < animatorController.animationClips.Length; ++index)
    {
      if (animatorController.animationClips[index].name == _clipName)
      {
        animatorClipLength = animatorController.animationClips[index].length;
        break;
      }
    }
    return animatorClipLength;
  }
}
