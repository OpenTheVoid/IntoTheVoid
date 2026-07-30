// Decompiled with JetBrains decompiler
// Type: AnimatorEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class AnimatorEventBehaviour : PlayableBehaviour
{
  public Animator Animator;
  public AnimatorEventTrackType Type;
  public string ParamName;
  public int ParamIntValue;
  public bool ParamBoolValue;
  public float ParamFloatValue;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if ((UnityEngine.Object) this.Animator == (UnityEngine.Object) null)
      return;
    switch (this.Type)
    {
      case AnimatorEventTrackType.IntType:
        this.Animator.SetInteger(this.ParamName, this.ParamIntValue);
        break;
      case AnimatorEventTrackType.BoolType:
        this.Animator.SetBool(this.ParamName, this.ParamBoolValue);
        break;
      case AnimatorEventTrackType.FloatType:
        this.Animator.SetFloat(this.ParamName, this.ParamFloatValue);
        break;
      case AnimatorEventTrackType.TriggerType:
        this.Animator.SetTrigger(this.ParamName);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }
}
