// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.FightCalculateService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyInk;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Quest;
using TPSData;



#nullable disable
namespace TPS.RunTime.Battle;

public class FightCalculateService : Singleton<FightCalculateService>
{
  private static readonly Dictionary<string, IFightCalculate> CalDict = new Dictionary<string, IFightCalculate>()
  {
    {
      "MemoryEnter",
      (IFightCalculate) new MemoryFightCalculate()
    },
    {
      "TrainingEnter",
      (IFightCalculate) new TrainingFightCalculate()
    },
    {
      "PracticeEnter",
      (IFightCalculate) new PracticeFightCalculate()
    },
    {
      "NormalEnter",
      (IFightCalculate) new NormalFightCalculate()
    },
    {
      "ExamEnter",
      (IFightCalculate) new ExamFightCalculate()
    }
  };
  private static readonly IFightCalculate EndlessWaveContinueCal = (IFightCalculate) new EndlessWaveContinueCalculate();

  private event CalculateDelegateEvent CalculateWinEndEvent;

  private event CalculateDelegateEvent CutsceneBeforeCalculateWindowEvent;

  private event CalculateOperateDelegateEvent OperateChangedEvent;

  private event CalculateDelegateEvent DialogueEndEvent;

  private event CalculateDelegateEvent PDAToLevelEvent;

  private event CalculateDelegateEvent NetConnectedEvent;

  private event CalculateOperateDelegateEvent OperateEvent;

  public override void Init()
  {
    base.Init();
    Opsive.Shared.Events.EventHandler.RegisterEvent("CalculateWinShowEnd", new Action(this.ReceiveCalculateEndEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent("CalculateDialogueEnd", new Action(this.ReceiveDialogueEndEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent("CalculatePDAToLevelEvent", new Action(this.ReceivePDAToLevelEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CalculateOperateType>("ChangeCalculateOperateEvent", new Action<CalculateOperateType>(this.ReceiveOperateChangedEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CalculateOperateType>("CalculateOperateEvent", new Action<CalculateOperateType>(this.ReceiveOperateEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent("ExamCutsceneEnd", new Action(this.ReceiveCutsceneBeforeCalculateWindowEvent));
  }

  public override void UnInit()
  {
    base.UnInit();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("CalculateWinShowEnd", new Action(this.ReceiveCalculateEndEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("CalculateDialogueEnd", new Action(this.ReceiveDialogueEndEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("CalculatePDAToLevelEvent", new Action(this.ReceivePDAToLevelEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CalculateOperateType>("ChangeCalculateOperateEvent", new Action<CalculateOperateType>(this.ReceiveOperateChangedEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CalculateOperateType>("CalculateOperateEvent", new Action<CalculateOperateType>(this.ReceiveOperateEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("ExamCutsceneEnd", new Action(this.ReceiveCutsceneBeforeCalculateWindowEvent));
    this.CalculateWinEndEvent = (CalculateDelegateEvent) null;
    this.OperateChangedEvent = (CalculateOperateDelegateEvent) null;
    this.DialogueEndEvent = (CalculateDelegateEvent) null;
    this.PDAToLevelEvent = (CalculateDelegateEvent) null;
    this.NetConnectedEvent = (CalculateDelegateEvent) null;
    this.OperateEvent = (CalculateOperateDelegateEvent) null;
    this.CutsceneBeforeCalculateWindowEvent = (CalculateDelegateEvent) null;
  }

  public void StartCalculate(string enterPort)
  {
    if (FightDataManager.GameState == GameState.EndlessWaveContinue)
    {
      FightCalculateService.EndlessWaveContinueCal.EnterStage();
    }
    else
    {
      IFightCalculate fightCalculate;
      if (!FightCalculateService.CalDict.TryGetValue(enterPort, out fightCalculate))
      {
        LogManager.LogError("Dont Find IFightCalculate enterPort=" + enterPort);
        fightCalculate = FightCalculateService.CalDict["NormalEnter"];
      }
      Singleton<QuestManager>.instance.ClearAllQuest();
      fightCalculate.EnterStage();
    }
  }

  public void ExitEndlessStage() => FightCalculateService.EndlessWaveContinueCal?.ExitStage();

  private void ReceiveCalculateEndEvent()
  {
    FightDataManager.ClearStoryBreakCacheData();
    CalculateDelegateEvent calculateWinEndEvent = this.CalculateWinEndEvent;
    if (calculateWinEndEvent == null)
      return;
    calculateWinEndEvent();
  }

  private void ReceiveCutsceneBeforeCalculateWindowEvent()
  {
    CalculateDelegateEvent calculateWindowEvent = this.CutsceneBeforeCalculateWindowEvent;
    if (calculateWindowEvent == null)
      return;
    calculateWindowEvent();
  }

  private void ReceiveDialogueEndEvent()
  {
    CalculateDelegateEvent dialogueEndEvent = this.DialogueEndEvent;
    if (dialogueEndEvent == null)
      return;
    dialogueEndEvent();
  }

  private void ReceivePDAToLevelEvent()
  {
    CalculateDelegateEvent pdaToLevelEvent = this.PDAToLevelEvent;
    if (pdaToLevelEvent == null)
      return;
    pdaToLevelEvent();
  }

  private void ReceiveOperateChangedEvent(CalculateOperateType operateType)
  {
    CalculateOperateDelegateEvent operateChangedEvent = this.OperateChangedEvent;
    if (operateChangedEvent == null)
      return;
    operateChangedEvent(operateType);
  }

  private void ReceiveOperateEvent(CalculateOperateType operateType)
  {
    CalculateOperateDelegateEvent operateEvent = this.OperateEvent;
    if (operateEvent == null)
      return;
    operateEvent(operateType);
  }

  public void RegisterCalculateWinEndFun(CalculateDelegateEvent act)
  {
    this.CalculateWinEndEvent += act;
  }

  public void RegisterCutsceneBeforeCalculateWindowEvent(CalculateDelegateEvent act)
  {
    this.CutsceneBeforeCalculateWindowEvent += act;
  }

  public void RegisterDialogueEndFun(CalculateDelegateEvent dct) => this.DialogueEndEvent += dct;

  public void RegisterPDAToLevelFun(CalculateDelegateEvent dct) => this.PDAToLevelEvent += dct;

  public void RegisterOperateChangedEventFun(CalculateOperateDelegateEvent dct)
  {
    this.OperateChangedEvent += dct;
  }

  public void RegisterNetEvent(CalculateDelegateEvent dct)
  {
    CalculateDelegateEvent netConnectedEvent = this.NetConnectedEvent;
    if ((netConnectedEvent != null ? (((IEnumerable<Delegate>) netConnectedEvent.GetInvocationList()).Contains<Delegate>((Delegate) dct) ? 1 : 0) : 0) != 0)
      return;
    this.NetConnectedEvent += dct;
  }

  public void RmvNetEvent(CalculateDelegateEvent dct)
  {
    CalculateDelegateEvent netConnectedEvent = this.NetConnectedEvent;
    if ((netConnectedEvent != null ? (((IEnumerable<Delegate>) netConnectedEvent.GetInvocationList()).Contains<Delegate>((Delegate) dct) ? 1 : 0) : 0) == 0)
      return;
    this.NetConnectedEvent -= dct;
  }

  public void RegisterOperateDeleteEvent(CalculateOperateDelegateEvent dct)
  {
    CalculateOperateDelegateEvent operateEvent = this.OperateEvent;
    if ((operateEvent != null ? (((IEnumerable<Delegate>) operateEvent.GetInvocationList()).Contains<Delegate>((Delegate) dct) ? 1 : 0) : 0) != 0)
      return;
    this.OperateEvent += dct;
  }

  public void RmvOperateDeleteEvent(CalculateOperateDelegateEvent dct)
  {
    CalculateOperateDelegateEvent operateEvent = this.OperateEvent;
    if ((operateEvent != null ? (((IEnumerable<Delegate>) operateEvent.GetInvocationList()).Contains<Delegate>((Delegate) dct) ? 1 : 0) : 0) == 0)
      return;
    this.OperateEvent -= dct;
  }

  public void CheckAndReconnectNet()
  {
    FightDataManager.SetGameState(GameState.GameNetReconnect);
    Singleton<LevelManager>.instance.OpenNetReconnect(LevelNetCtrlType.CalculateModule, new CallBack<bool>(this.ReconnectFun));
  }

  public void CloseNetReconnectCheck()
  {
    Singleton<LevelManager>.instance.CloseNetReconnect(LevelNetCtrlType.CalculateModule, new CallBack<bool>(this.ReconnectFun));
  }

  private void ReconnectFun(bool connectSuccess)
  {
    if (!connectSuccess)
    {
      Singleton<LevelManager>.instance.CloseNetReconnect(LevelNetCtrlType.CalculateModule, new CallBack<bool>(this.ReconnectFun));
    }
    else
    {
      if ((FightDataManager.GameState & GameState.GameNetReconnect) == GameState.Null)
        return;
      CalculateDelegateEvent netConnectedEvent = this.NetConnectedEvent;
      if (netConnectedEvent == null)
        return;
      netConnectedEvent();
    }
  }

  public void ClearBattleDataAndBackHome()
  {
    FightDataManager.ClearBattleData((Action) (() =>
    {
      MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.InsideBattle);
      MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.Inside);
      LuaCSharpBridgeUtil.ExitFightToMain();
    }));
  }
}
