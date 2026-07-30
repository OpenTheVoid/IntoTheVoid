// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;



#nullable disable
namespace MyInk;

public abstract class DialogueUI : MonoBehaviour
{
  [Header("personalized")]
  [Tooltip("自动对话时间(一句话说完跳到下一句话的间隔时间")]
  public float autoContinueSpeed = 0.5f;
  [Tooltip("退出时间(最后一句话至退出对话的间隔时间")]
  public float autoExitSpeed = 3f;
  protected Dialogue _dialogueBase;

  public void Init(Dialogue dialogueBase)
  {
    this._dialogueBase = dialogueBase;
    this.RegisterEvent();
  }

  public virtual void Awake()
  {
  }

  public virtual void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._dialogueBase, "EnterDialogue", new Action(this.EnterDialogue));
    Opsive.Shared.Events.EventHandler.RegisterEvent<string, Action>((object) this._dialogueBase, "ContinueStory", new Action<string, Action>(this.ContinueStory));
    Opsive.Shared.Events.EventHandler.RegisterEvent<string>((object) this._dialogueBase, "MakeContinueStory", new Action<string>(this.MakeContinueStory));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._dialogueBase, "RestartDialogue", new Action(this.RestartDialogue));
    Opsive.Shared.Events.EventHandler.RegisterEvent("DialogueStopVoiceEvent", new Action(this.SetModelStopTalking));
  }

  public virtual void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._dialogueBase, "EnterDialogue", new Action(this.EnterDialogue));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string, Action>((object) this._dialogueBase, "ContinueStory", new Action<string, Action>(this.ContinueStory));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string>((object) this._dialogueBase, "MakeContinueStory", new Action<string>(this.MakeContinueStory));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._dialogueBase, "RestartDialogue", new Action(this.RestartDialogue));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("DialogueStopVoiceEvent", new Action(this.SetModelStopTalking));
  }

  public abstract void EnterDialogue();

  protected abstract void ContinueStory(string content, Action CallBack);

  protected abstract void MakeContinueStory(string content);

  protected abstract void RestartDialogue();

  public abstract void ExitDialogue();

  public abstract void SetCharacterIDTag(string[] splitTag);

  public abstract void SetModelStopTalking();

  public virtual void SetAnimator(Animator animator)
  {
  }
}
