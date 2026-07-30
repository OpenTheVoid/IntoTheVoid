// Decompiled with JetBrains decompiler
// Type: MyInk.BubbleDialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.GameEvent;
using TPSData;



#nullable disable
namespace MyInk;

public class BubbleDialogue : BindUIDialogue
{
  private GameEventInteractBubble _Bubble;

  public override void EnterDialogue(
    FungusSht fungusSht,
    Action callback = null,
    params object[] userData)
  {
    this._Bubble = (GameEventInteractBubble) userData[0];
    base.EnterDialogue(fungusSht, callback, Array.Empty<object>());
    this.InternalEnterDialogue();
  }

  protected override void SetDialogueUI()
  {
    this.m_DialogueUI = (DialogueBaseUI) this._Bubble.BubbleUI.BubbleRoot.GetComponent<DialogueBubbleUI>();
    this.m_DialogueUI.gameObject.SetActive(false);
    this.m_DialogueUI.Init((Dialogue) this);
    this.m_DialogueUI.SetAnimator(this._Bubble.BubbleUI.Animator);
    base.SetDialogueUI();
  }

  protected override void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._Bubble, "ExitBubbleDialogue", new Action(this.OnCharacterEnterSmallTrigger));
    base.RegisterEvent();
  }

  protected override void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._Bubble, "ExitBubbleDialogue", new Action(this.OnCharacterEnterSmallTrigger));
    base.UnRegisterEvent();
  }

  private void OnCharacterEnterSmallTrigger() => this.Exit();
}
