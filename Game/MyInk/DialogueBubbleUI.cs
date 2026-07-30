// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueBubbleUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace MyInk;

public class DialogueBubbleUI : DialogueCommonUI
{
  private static readonly int Next = Animator.StringToHash(nameof (Next));
  private static readonly int End = Animator.StringToHash(nameof (End));
  private Animator _animator;

  protected override void FindComponent()
  {
  }

  protected override void SetDialogueTyperText(string content, Action CallBack)
  {
    if ((bool) (UnityEngine.Object) this._animator)
      this._animator.SetBool(DialogueBubbleUI.Next, true);
    base.SetDialogueTyperText(content, CallBack);
  }

  public override void ExitDialogue()
  {
    if ((bool) (UnityEngine.Object) this._animator)
      this._animator.SetBool(DialogueBubbleUI.End, true);
    base.ExitDialogue();
  }

  public override void SetAnimator(Animator animator) => this._animator = animator;
}
