// Decompiled with JetBrains decompiler
// Type: MyInk.Dialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;

#nullable disable
namespace MyInk;

public abstract class Dialogue : IDialogue, IReference
{
  public DialogueData dialogueData { get; protected set; }

  public abstract void EnterDialogue(
    FungusSht fungusSht,
    Action callback = null,
    params object[] userData);

  public abstract void RestartDialogueMode();

  public abstract void SetAutoContinue(bool bAuto);

  public abstract void MakeChoice(int choiceIndex);

  public abstract void MakeContinueStory();

  public abstract void Exit();

  public abstract void ForceExit();

  public abstract void Clear();
}
