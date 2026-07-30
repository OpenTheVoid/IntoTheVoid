// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Ink.Runtime;
using Opsive.Shared.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UniRx.Async;
using UnityEngine;



#nullable disable
namespace MyInk;

public abstract class DialogueBase : Dialogue
{
  private readonly DialogueTagHandle _TagHandle;
  protected readonly List<MyDialogueChoice> _DialogueChoices = new List<MyDialogueChoice>();
  private Coroutine _DelayContinueStoryCoroutine;
  private Coroutine _LoadFungusResCoroutine;
  private Action _EndCallBack;

  protected DialogueBase()
  {
    this.dialogueData = new DialogueData();
    this._TagHandle = new DialogueTagHandle(this);
  }

  public DialogueBaseUI m_DialogueUI { get; protected set; }

  public override void EnterDialogue(
    FungusSht fungusSht,
    Action callback = null,
    params object[] userData)
  {
    this.dialogueData.Init(fungusSht);
    this._EndCallBack = callback;
    this.OnEnterDialogueBefore();
  }

  protected virtual void OnEnterDialogueBefore()
  {
    this.RegisterEvent();
    this.ResetDialogueHistory();
  }

  protected virtual void RegisterEvent()
  {
  }

  protected virtual void UnRegisterEvent()
  {
  }

  protected virtual void SetDialogueUI()
  {
  }

  protected virtual void RecycleDialogueUI()
  {
    if (!(bool) (UnityEngine.Object) this.m_DialogueUI)
      return;
    this.m_DialogueUI.ExitDialogue();
  }

  protected void InternalEnterDialogue()
  {
    this.SetDialogueUI();
    this._LoadFungusResCoroutine = MonoSingleton<DialogueManager>.Instance.StartCoroutine(this.LoadFungusRes(new Action(this.OnLoadFungusResCallBack)));
  }

  protected virtual IEnumerator LoadFungusRes(Action OnLoadFungusResCallBack)
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DialogueBase dialogueBase = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      OnLoadFungusResCallBack();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) new WaitUntil(new Func<bool>(dialogueBase.\u003CLoadFungusRes\u003Eb__17_0));
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void OnLoadFungusResCallBack()
  {
    this.EnterDialogEvent();
    if (!this.dialogueData.isPlaying)
      this.Exit();
    else if (!this.dialogueData.CheckKnot())
    {
      LogManager.LogError($"@对话系统, 严重错误!, {this.dialogueData.Name}中不存在的节点{this.dialogueData.kNotName}");
      this.Exit();
    }
    else
    {
      this.m_DialogueUI.EnterDialogue();
      this.ChooseStoryPathString();
      this.OnLoadEvent();
      this.ContinueStory();
    }
  }

  private void ChooseStoryPathString()
  {
    this.dialogueData.currentStory.ChoosePathString(this.dialogueData.kNotName);
  }

  private bool StoryCanContinue() => this.dialogueData.currentStory.canContinue;

  private void EnterDialogEvent()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DialogueType>("EnterDialogue", this.dialogueData.currentFungusSht.DialogueType);
    GlobalEvent.DispatchEvent("EnterDialogue", (object) this.dialogueData.currentFungusSht.DialogueType);
  }

  protected virtual void ExitDialogEvent()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DialogueType>("ExitDialogue", this.dialogueData.currentFungusSht.DialogueType);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.dialogueData.currentFungusSht.DialogueType, "ExitDialogue");
    GlobalEvent.DispatchEvent("ExitDialogue", (object) this.dialogueData.currentFungusSht.DialogueType);
    if (this.dialogueData.forceExit)
      return;
    DialogueBaseHelper.DispatchEndEvent(this.dialogueData.currentFungusSht);
  }

  protected virtual void OnLoadEvent()
  {
  }

  public override void MakeChoice(int choiceIndex)
  {
    if (this.dialogueData.typing)
      return;
    this.dialogueData.currentStory.ChooseChoiceIndex(choiceIndex);
    this.ContinueStory();
  }

  public override void MakeContinueStory()
  {
    if (this.dialogueData.typing)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<string>((object) this, nameof (MakeContinueStory), this.dialogueData.currentStory.currentText);
      this.DisplayChoices(out this.dialogueData.currentChoicesCount);
      this.dialogueData.typing = false;
    }
    else
    {
      if (this.dialogueData.waitingForDelay)
      {
        this.dialogueData.waitingForDelay = false;
        MonoSingleton<DialogueManager>.Instance.StopCoroutine(this._DelayContinueStoryCoroutine);
      }
      if (this.dialogueData.currentChoicesCount > 0)
        return;
      if (this.dialogueData.isVoiceIng)
      {
        Singleton<AudioManager>.instance.StopCharacterFungusVoice(this.dialogueData.voiceID);
        this.dialogueData.isVoiceIng = false;
      }
      this.ContinueStory();
    }
  }

  protected virtual void ContinueStory()
  {
    if (this.StoryCanContinue())
    {
      string content = this.dialogueData.Continue();
      if (string.IsNullOrEmpty(content))
      {
        this.ContinueFinish();
      }
      else
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "ReadyContinueStory");
        this.HandleFlags((IEnumerable<string>) this.dialogueData.currentStory.currentTags);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<string, Action>((object) this, nameof (ContinueStory), content, new Action(this.TypingComplete));
        this.SetDialogueHistory(content, this.dialogueData.currentStory.currentTags);
      }
    }
    else
      this.ContinueFinish();
  }

  protected virtual void ContinueFinish() => this.Exit();

  private void TypingComplete()
  {
    this.DisplayChoices(out this.dialogueData.currentChoicesCount);
    this.dialogueData.TypingFinish();
    if (!this.dialogueData.CanAutoContinue())
      return;
    this._DelayContinueStoryCoroutine = MonoSingleton<DialogueManager>.Instance.StartCoroutine(this.DelayContinueStory());
  }

  private void SetDialogueHistory(string content, List<string> currentTags)
  {
    string ID = string.Empty;
    bool flag = true;
    foreach (string currentTag in currentTags)
    {
      string[] strArray = currentTag.Split(':', StringSplitOptions.None);
      if (strArray[0] == InkDefine.inkTagMap[InkDefine.InkTagType.ID])
      {
        ID = strArray[1];
        flag = false;
        break;
      }
    }
    if (flag)
      ID = "Aside";
    this.dialogueData.historyInfoMap.Add(new DialogueHistoryInfo(ID, content));
  }

  public override void SetAutoContinue(bool bAuto)
  {
    if (this.dialogueData.isAutoContinue == bAuto)
      return;
    this.dialogueData.isAutoContinue = bAuto;
    if (bAuto)
    {
      if (!this.dialogueData.CanAutoContinue() || this.dialogueData.currentChoicesCount > 0)
        return;
      this.ContinueStory();
    }
    else
    {
      if (this._DelayContinueStoryCoroutine == null)
        return;
      MonoSingleton<DialogueManager>.Instance.StopCoroutine(this._DelayContinueStoryCoroutine);
    }
  }

  private void ResetDialogueHistory() => this.dialogueData.historyInfoMap.Clear();

  public override void RestartDialogueMode()
  {
  }

  private void StopAllDialogueCoroutine()
  {
    if (this._DelayContinueStoryCoroutine != null)
      MonoSingleton<DialogueManager>.Instance.StopCoroutine(this._DelayContinueStoryCoroutine);
    if (this._LoadFungusResCoroutine == null)
      return;
    MonoSingleton<DialogueManager>.Instance.StopCoroutine(this._LoadFungusResCoroutine);
  }

  public override void Exit()
  {
    this.StopAllDialogueCoroutine();
    Singleton<AudioManager>.instance.StopCharacterFungusVoice(this.dialogueData.voiceID);
    this.UnRegisterEvent();
  }

  public override void ForceExit()
  {
    this.dialogueData.forceExit = true;
    this.Exit();
  }

  protected virtual void CompleteExit()
  {
    MonoSingleton<DialogueManager>.Instance.RemoveDialogue(this);
    this.ExitDialogEvent();
    Action endCallBack = this._EndCallBack;
    if (endCallBack != null)
      endCallBack();
    this.dialogueData.Exit();
  }

  public override void Clear()
  {
    this.m_DialogueUI = (DialogueBaseUI) null;
    this.dialogueData.Clear();
  }

  private void HandleFlags(IEnumerable<string> currentTags)
  {
    foreach (string currentTag in currentTags)
      this._TagHandle.ExecuteTagEvent(currentTag.Split(':', StringSplitOptions.None));
  }

  protected virtual void DisplayChoices(out int choicesCount)
  {
    this._DialogueChoices.Clear();
    this.GetChoice();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<List<MyDialogueChoice>>((object) this, "DisPlayChoice", this._DialogueChoices);
    choicesCount = this._DialogueChoices.Count;
  }

  protected virtual void GetChoice()
  {
    List<Choice> currentChoices = this.dialogueData.currentStory.currentChoices;
    for (int index = 0; index < currentChoices.Count; ++index)
      this._DialogueChoices.Add(new MyDialogueChoice(currentChoices[index]));
  }

  public async UniTaskVoid SetVoice(int index)
  {
    DialogueBase dialogueBase = this;
    // ISSUE: reference to a compiler-generated method
    uint num = await Singleton<AudioManager>.instance.PlayCharacterFungusVoice(61250239, dialogueBase.dialogueData.kNotName, dialogueBase.dialogueData.talkRoleName, index, cb: new AudioCtrl.EventCallback(dialogueBase.\u003CSetVoice\u003Eb__41_0), isState: dialogueBase.dialogueData.IsState);
    dialogueBase.dialogueData.isVoiceIng = num > 0U;
    dialogueBase.dialogueData.voiceID = num;
  }

  protected void SetCameraShowingMode(bool state)
  {
    if (state)
    {
      this.dialogueData.isCameraShowing = true;
    }
    else
    {
      this.dialogueData.CameraShowFinish();
      if (!this.dialogueData.CanAutoContinue())
        return;
      this._DelayContinueStoryCoroutine = MonoSingleton<DialogueManager>.Instance.StartCoroutine(this.DelayContinueStory(true));
    }
  }

  private IEnumerator DelayContinueStory(bool isVoiceEnter = false)
  {
    DialogueBase dialogueBase = this;
    dialogueBase.dialogueData.waitingForDelay = true;
    if (dialogueBase.dialogueData.currentStory.canContinue)
      yield return (object) new WaitForSeconds(isVoiceEnter ? 0.1f : dialogueBase.m_DialogueUI.autoContinueSpeed);
    else
      yield return (object) new WaitForSeconds(dialogueBase.m_DialogueUI.autoExitSpeed);
    dialogueBase.dialogueData.waitingForDelay = false;
    dialogueBase.ContinueStory();
  }

  private bool CheckVariableNum(string strNum, out int intVariable)
  {
    intVariable = 0;
    if (int.TryParse(strNum, out intVariable))
      return true;
    LogManager.LogError($"@ink文件配置错误, ID无法转换为数字:{this.dialogueData.Name}/{strNum}>>>>>>>>>>>>>>>>>>>>>>>>>>");
    return false;
  }
}
