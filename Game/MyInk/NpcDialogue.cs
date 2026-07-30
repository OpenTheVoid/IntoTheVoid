// Decompiled with JetBrains decompiler
// Type: MyInk.NpcDialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using Opsive.Shared.Events;
using Protos;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.CameraModule;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace MyInk;

public class NpcDialogue : NormalDialogue
{
  private List<InteractionChoice> _interactionChoices;
  private InteractiveUnit _interactiveUnit;
  public int needMakeChoiceIndex;
  private bool _standForTimeline;
  private int _poolID;
  private StoryTimeline storyTimeline;
  private EffectData _effectData;
  private StateBase _lastMachineState;
  private bool isTurnToPlayer;

  public bool isRecursionEnter { get; private set; }

  public override void EnterDialogue(
    FungusSht fungusSht,
    Action callback = null,
    params object[] userData)
  {
    base.EnterDialogue(fungusSht, callback, Array.Empty<object>());
    for (int index = 0; index < userData.Length; ++index)
    {
      switch (index)
      {
        case 0:
          this._interactionChoices = (List<InteractionChoice>) userData[0];
          break;
        case 1:
          this.needMakeChoiceIndex = userData[1] == null ? 0 : (int) userData[1];
          break;
        case 2:
          this._interactiveUnit = (InteractiveUnit) userData[2];
          break;
        case 3:
          this.isTurnToPlayer = (bool) userData[3];
          break;
      }
    }
    if (this._interactiveUnit != null)
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._interactiveUnit, "OnDeath", new Action(((Dialogue) this).Exit));
    this.CameraPlay();
  }

  private void CameraPlay()
  {
    if (this._interactiveUnit != null && this._interactionChoices != null)
    {
      Singleton<UIGuidManager>.instance.SetActive(false);
      Singleton<CinemaPlayManager>.instance.Play(new CinemaPlayManager.PlayParameters(this._interactiveUnit, this.isTurnToPlayer, new Action(this.CameraFinishCallback)));
    }
    else
      NpcDialogue.PlayMaskFade(false, new Action(this.CameraFinishCallback));
  }

  private static void PlayMaskFade(bool isEnd, Action onOpenCb = null, Action onCloseCb = null)
  {
    GlobalEvent.DispatchEvent("OpenUIWithData", (object) LuaWindowConfig.TimelineMaskWindow, (object) isEnd, (object) onOpenCb, (object) onCloseCb);
  }

  private static void PlayMaskFadeOut() => GlobalEvent.DispatchEvent("PlayTimelineMaskFadeOut");

  private void CameraFinishCallback()
  {
    if (this.dialogueData.currentFungusSht.LinkTimeline != 0)
    {
      this._standForTimeline = true;
      this.storyTimeline = Singleton<CutSceneManager>.instance.NewEnterTimelineCutscene(this.dialogueData.currentFungusSht.LinkTimeline, new Action(NpcDialogue.PlayMaskFadeOut), new Action(this.EndTimelineAndContinue)) as StoryTimeline;
      Singleton<PlotManager>.instance.PlotResume();
      RenderMachineMgr.EnterState(RenderStateType.TimelineDialogue);
      this._lastMachineState = RenderMachineMgr.lastState;
      this.HandleNpcInteraction();
    }
    else
      NpcDialogue.PlayMaskFadeOut();
    this.InternalEnterDialogue();
  }

  protected override void OnEnterDialogueBefore()
  {
    if (GameEntry.Procedure.CurrentProcedure is ProcedureBattle)
    {
      DialogueBlockHandle.BlockCharacter();
      GameEntry.Lua.Get2DUICanvas().gameObject.UICustomActive(true);
      if (this.dialogueData.currentFungusSht.BGM[0] == 0)
        Singleton<AudioManager>.instance.PauseBGM();
    }
    this.Block();
    base.OnEnterDialogueBefore();
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("Dialogue_Tag_RequestOpenQuest", new Action<int>(this.RequestOpenQuestPool));
    GlobalEvent.AddEvent((Enum) NetRspType.AddQuestPoolResponse, new EventHandle(this.OpenQuestPool));
    Opsive.Shared.Events.EventHandler.RegisterEvent("ProcedureBattlePreLoad", new Action(((Dialogue) this).ForceExit));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("Dialogue_Tag_CameraShow", new Action<bool>((this).SetCameraShowingMode));
  }

  protected override void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("Dialogue_Tag_RequestOpenQuest", new Action<int>(this.RequestOpenQuestPool));
    GlobalEvent.RemoveEvent((Enum) NetRspType.AddQuestPoolResponse, new EventHandle(this.OpenQuestPool));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("ProcedureBattlePreLoad", new Action(((Dialogue) this).ForceExit));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("Dialogue_Tag_CameraShow", new Action<bool>((this).SetCameraShowingMode));
    base.UnRegisterEvent();
  }

  protected override void ContinueFinish()
  {
    if (this._interactionChoices == null || this._interactionChoices.Count == 0)
      base.ContinueFinish();
    else
      this.DisplayChoices();
  }

  protected void DisplayChoices() => this.DisplayChoices(out this.dialogueData.currentChoicesCount);

  protected override void GetChoice()
  {
    if (this._interactionChoices != null)
    {
      for (int index = 0; index < this._interactionChoices.Count; ++index)
        this._DialogueChoices.Add(new MyDialogueChoice(this._interactionChoices[index]));
    }
    base.GetChoice();
  }

  public override void MakeChoice(int choiceIndex)
  {
    List<InteractionChoice> interactionChoices = this._interactionChoices;
    // ISSUE: explicit non-virtual call
    int count = interactionChoices != null ? (interactionChoices.Count) : 0;
    if (this._interactionChoices != null && this._interactionChoices.Count > choiceIndex)
    {
      InteractionChoice interactionChoice = this._interactionChoices[choiceIndex];
      switch (interactionChoice.ChoiceType)
      {
        case InteractionChoiceType.Leave:
          base.ContinueFinish();
          break;
        case InteractionChoiceType.OpenWindow:
          base.ContinueFinish();
          int winID;
          if (!LuaWindowConfig.GetWindowIDByName(interactionChoice.WindowName, out winID))
            break;
          SharedPBool withData = interactionChoice.WithData;
          if (withData != null && withData.Value)
            GlobalEvent.DispatchEvent("OpenUIWithData", (object) winID, (object) interactionChoice.DataDictionary);
          GameEntry.Lua.OpenUIWindow(winID);
          break;
        default:
          this.isRecursionEnter = true;
          base.ContinueFinish();
          MonoSingleton<DialogueManager>.Instance.EnterDialogue(interactionChoice.LinkFungusID.Value, (Action) null, null, (object) this.needMakeChoiceIndex, (object) this._interactiveUnit);
          break;
      }
    }
    else
    {
      choiceIndex -= count;
      base.MakeChoice(choiceIndex);
    }
  }

  private void RequestOpenQuestPool(int obj) => this._poolID = obj;

  private void OpenQuestPool(object[] param)
  {
    foreach (ShowQuestData showQuestData in ((AddQuestPoolResponse) param[0]).QuestData)
    {
      if (showQuestData.QuestID == this._poolID)
      {
        this._poolID = -this._poolID;
        break;
      }
    }
  }

  protected override void ExitDialogEvent()
  {
    if (this.isRecursionEnter)
      return;
    if (this._interactiveUnit != null)
    {
      this.CleanUpNpcInteractionState();
      Singleton<CinemaPlayManager>.instance.Exit();
    }
    base.ExitDialogEvent();
  }

  private void HandleNpcInteraction()
  {
    if (this._interactiveUnit == null || this._interactiveUnit.InteractionSht.InteractorType != InteractorType.Npc)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("NpcTalk", this._interactiveUnit.LevelID, 1);
    SelfObject beObject = Singleton<CharacterManager>.GetInstance().Character.beObject;
    if (!((UnityEngine.Object) beObject != (UnityEngine.Object) null))
      return;
    this._interactiveUnit.beObject.AnimStateController.ForceSetIKAimTarget(beObject.GetPointGameObject(TPSData.PointType.head).transform);
    this._interactiveUnit.beObject.AnimStateController.overrideIKValue = 1f;
  }

  private void CleanUpNpcInteractionState()
  {
    InteractiveUnit interactiveUnit = this._interactiveUnit;
    if (interactiveUnit == null || interactiveUnit.isDestroyed || this._interactiveUnit.InteractionSht.InteractorType != InteractorType.Npc)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("NpcTalk", this._interactiveUnit.LevelID, 0);
    this._interactiveUnit.beObject.AnimStateController.ForceSetIKAimTarget((Transform) null);
    this._interactiveUnit.beObject.AnimStateController.overrideIKValue = 0.0f;
  }

  public void PlayTimeline(int timelineID)
  {
    if (timelineID <= 0)
      return;
    DialogueUI_NPC arg1 = this.m_DialogueUI as DialogueUI_NPC;
    if (arg1 == null)
      return;
    Singleton<TimelineManager>.GetInstance().EnterTimeline(timelineID, (Action) (() =>
    {
      this.dialogueData.isCameraShowing = true;
      arg1.SetTimelineMode(true);
    }), (Action) (() =>
    {
      arg1.SetTimelineMode(false);
      this.dialogueData.isCameraShowing = false;
      this.ContinueStory();
    }));
  }

  public void EnterCamShowMod()
  {
    DialogueUI_NPC dialogueUI = this.m_DialogueUI as DialogueUI_NPC;
    if (dialogueUI == null || this.storyTimeline == null)
      return;
    this.dialogueData.isCameraShowing = true;
    dialogueUI.SetTimelineMode(true);
    if (this.storyTimeline.IsPlaying && (bool) (UnityEngine.Object) this.storyTimeline.TimelineController)
      this.CamShowModeEvent(dialogueUI);
    else
      this.storyTimeline.RegisterPlayTimelineBeforeEvent((Action) (() => this.CamShowModeEvent(dialogueUI)));
  }

  private void CamShowModeEvent(DialogueUI_NPC dialogueUI)
  {
    if (this.storyTimeline == null || !(bool) (UnityEngine.Object) this.storyTimeline.TimelineController || !(bool) (UnityEngine.Object) dialogueUI)
      return;
    this.storyTimeline.TimelineController.RegisterSplitPauseCallback((Action) (() =>
    {
      this.storyTimeline.TimelineController.UnregisterSplitPauseCallback();
      dialogueUI.SetTimelineMode(false);
      if (this.dialogueData.isAutoContinue)
        return;
      this.ContinueStory();
    }));
  }

  public override void Exit()
  {
    base.Exit();
    this.RecycleDialogueUI();
    if (this._interactiveUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._interactiveUnit, "OnDeath", new Action(((Dialogue) this).Exit));
    if (this._standForTimeline)
      NpcDialogue.PlayMaskFade(true, new Action(this.ExitBlackEvent));
    else
      this.CompleteExit();
  }

  private void ExitBlackEvent()
  {
    NpcDialogue.PlayMaskFadeOut();
    Singleton<PlotManager>.instance.PlotBlock();
    TimelineManager.SetTeamVisible(true);
    if (Singleton<PlotManager>.instance.IsPlotMode)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<DialogueType>("CameraMoveEndEvent", this.dialogueData.currentFungusSht.DialogueType);
    else
      this.storyTimeline.ForceExitTimeline();
  }

  protected override void CompleteExit()
  {
    this.Resume();
    if (this._poolID > 0)
      LogManager.LogError($"@NPC对话, 对话已退出, 但tag请求的任务:{this._poolID}还未开启>>>>>>>>>>>");
    else if (this._poolID < 0)
      QuestEvent.FungusOpenQuestComplete(this.dialogueData.currentFungusSht.ID, Math.Abs(this._poolID));
    if (GameEntry.Procedure.CurrentProcedure is ProcedureBattle)
    {
      DialogueBlockHandle.ResumeCharacter();
      GameEntry.Lua.Get2DUICanvas().gameObject.UICustomActive(true);
    }
    if (!this.isRecursionEnter)
    {
      if (this.needMakeChoiceIndex > 0)
        QuestEvent.MakeChoice(this.needMakeChoiceIndex, this.dialogueData.currentFungusSht.ID);
      if (this._interactiveUnit != null)
        Singleton<UIGuidManager>.instance.SetActive(true);
    }
    if (this.storyTimeline != null && this._lastMachineState == RenderMachineMgr.lastState)
      RenderMachineMgr.EnterState(RenderMachineMgr.lastState);
    base.CompleteExit();
  }

  private void EndTimelineAndContinue() => this.CompleteExit();

  public override void Clear()
  {
    this._poolID = 0;
    this.isRecursionEnter = false;
    this._standForTimeline = false;
    this._interactionChoices = (List<InteractionChoice>) null;
    this.needMakeChoiceIndex = 0;
    base.Clear();
  }

  private void Block()
  {
    GameEntry.Lua.SetLayerParentActive(LayerType.Fixed, false);
    GameEntry.Lua.SetLayerParentActive(LayerType.Normal, false);
    GameEntry.Lua.SetLayerParentActive(LayerType.TopBar, false);
    SkillActiveFlagEx.AddFlag(SkillActiveFlag.Dialogue);
    DialogueBlockHandle.SetBlockState(true, this.dialogueData.currentFungusSht);
    CursorManager.SetCursor(true, CursorFlag.Dialogue);
    Singleton<AudioManager>.instance.PlayLPF();
  }

  private void Resume()
  {
    GameEntry.Lua.SetLayerParentActive(LayerType.Fixed, true);
    GameEntry.Lua.SetLayerParentActive(LayerType.Normal, true);
    GameEntry.Lua.SetLayerParentActive(LayerType.TopBar, true);
    SkillActiveFlagEx.RemoveFlag(SkillActiveFlag.Dialogue);
    DialogueBlockHandle.SetBlockState(false, this.dialogueData.currentFungusSht);
    CursorManager.SetCursor(false, CursorFlag.Dialogue);
    Singleton<AudioManager>.instance.StopLPF();
    Singleton<AudioManager>.instance.ResumeBGM();
    Singleton<AudioManager>.instance.StopInkBGM();
  }
}
