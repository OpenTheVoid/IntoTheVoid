// Decompiled with JetBrains decompiler
// Type: DialogueStateContext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
public class DialogueStateContext : IShortcutContext
{
  private Func<bool> _getDialogueStateFunc;

  public int Priority { get; set; }

  public DialogueStateContext(Func<bool> getDialogueStateFunc, int priority = 0)
  {
    this._getDialogueStateFunc = getDialogueStateFunc;
    this.Priority = priority;
  }

  public bool IsContextActive()
  {
    Func<bool> dialogueStateFunc = this._getDialogueStateFunc;
    return dialogueStateFunc != null && dialogueStateFunc();
  }
}
