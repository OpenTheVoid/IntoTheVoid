// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueUI_Inside
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace MyInk;

public class DialogueUI_Inside : DialogueChoiceUI
{
  protected override void CheckShortcuts()
  {
    base.CheckShortcuts();
    if (!Input.GetKeyDown(KeyCode.Escape) || this._dialogueBase.dialogueData.currentFungusSht.SkipBlock != 0)
      return;
    this.ClickSkipListener();
  }
}
