// Decompiled with JetBrains decompiler
// Type: AnimatorExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public static class AnimatorExtension
{
  public static void SetParameter(
    this Animator animator,
    int id,
    AnimatorControllerParameterType pType,
    float nParam = 1f,
    bool bParam = true)
  {
    switch (pType)
    {
      case AnimatorControllerParameterType.Float:
        animator.SetFloat(id, nParam);
        break;
      case AnimatorControllerParameterType.Int:
        animator.SetInteger(id, (int) nParam);
        break;
      case AnimatorControllerParameterType.Bool:
        animator.SetBool(id, bParam);
        break;
      case AnimatorControllerParameterType.Trigger:
        animator.SetTrigger(id);
        break;
    }
  }
}
