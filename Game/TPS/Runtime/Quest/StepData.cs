// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.StepData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using Protos;
using System;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class StepData : IStepInfo, IReference
{
  private StepSht _shtData;
  private QuestCondition _startCondition;
  private QuestUpdateEvent _stepEndEvent;
  private bool _isOnlySetTag;
  private bool _isOnlyExecuteTag;
  private bool _isFinishAllGoto;
  private bool _isStepFinished;
  private TagInterface _questTag;
  private CoroutineHandle _timer;
  private CoroutineHandle _endStepTimer;
  private readonly StepActions _stepActions = new StepActions();
  private static readonly TPSData.QuestType[] s_ExcludedQuestTypes = new TPSData.QuestType[6]
  {
    TPSData.QuestType.BPNormal,
    TPSData.QuestType.BPWeekly,
    TPSData.QuestType.BPChallenge,
    TPSData.QuestType.BountyWeekly,
    TPSData.QuestType.BountyDaily,
    TPSData.QuestType.BountyRepeatable
  };
  private static readonly HashSet<TPSData.QuestType> s_ReputationQuestTypes = new HashSet<TPSData.QuestType>();

  public int ExcelID { get; private set; }

  public IQuestInfo QuestInfo { get; private set; }

  public BattleQuestStepData StateData { get; private set; }

  public StepSht shtData => this._shtData;

  private QuestCondition _finishCondition { get; set; }

  public void Init(
    StepSht sht,
    QuestUpdateEvent endEvent,
    IQuestInfo questInfo,
    TagInterface questTag = null)
  {
    this._shtData = sht;
    this.ExcelID = sht.ID;
    this._stepEndEvent = endEvent;
    this._questTag = questTag;
    this.QuestInfo = questInfo;
    if (this._shtData != null && this._shtData.StartCondition != 0)
    {
      this._startCondition = ReferencePool.Acquire<QuestCondition>();
      this._startCondition.Init(this._shtData.StartCondition, this._questTag);
    }
    if (this.StateData == null)
      this.StateData = new BattleQuestStepData();
    this.StateData.StepID = this.ExcelID;
    this.StateData.State = RewardStateType.UnStart;
  }

  public void Dispose()
  {
    if (this._isStepFinished)
      this.EndStep();
    this._stepActions?.EndStep();
    Timing.KillCoroutines(this._timer);
    Timing.KillCoroutines(this._endStepTimer);
    Timing.CallDelayed(0.2f, new Action((this).Release));
  }

  public void Clear()
  {
    this.ExcelID = 0;
    this._shtData = (StepSht) null;
    this._stepEndEvent = (QuestUpdateEvent) null;
    this._questTag = (TagInterface) null;
    this.QuestInfo = (IQuestInfo) null;
    this.StateData = (BattleQuestStepData) null;
    this._isOnlySetTag = false;
    this._isStepFinished = false;
    QuestCondition startCondition = this._startCondition;
    if (startCondition != null)
      ((IReference) startCondition).Release();
    this._startCondition = (QuestCondition) null;
    QuestCondition finishCondition = this._finishCondition;
    if (finishCondition != null)
      ((IReference) finishCondition).Release();
    this._finishCondition = (QuestCondition) null;
    this._stepActions?.Clear();
    Timing.KillCoroutines(this._timer);
    Timing.KillCoroutines(this._endStepTimer);
  }

  public bool CheckStartCondition()
  {
    if (this._startCondition != null && !this._startCondition.CheckCondition())
      return false;
    this.StateData.State = RewardStateType.Unfinished;
    return true;
  }

  public bool CommandFinish()
  {
    if (this.StateData.State == RewardStateType.Finished)
      return false;
    this._stepActions.InvokeStepAction();
    this.EndStep();
    return true;
  }

  public void ForceFinishStep()
  {
    this._isOnlySetTag = true;
    this.CommandFinish();
  }

  public void CommandTagCondition()
  {
    this._finishCondition?.SetFinishCondition();
    this.CommandFinish();
  }

  public void OpenStep(bool onlyExecuteTag = false, bool finishAllGoto = false)
  {
    if (this._shtData == null)
      return;
    if (!onlyExecuteTag)
      this.QuestInfo.SendSetQuestStepsRequest(this.ExcelID, RewardStateType.Unfinished);
    this._isOnlyExecuteTag = onlyExecuteTag;
    this._isFinishAllGoto = finishAllGoto;
    if (this._shtData.FinishCondition != 0)
    {
      this._finishCondition = ReferencePool.Acquire<QuestCondition>();
      this._finishCondition.Init(this._shtData.FinishCondition, this._questTag);
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("OnStepOpen", this._shtData.ID, this.QuestInfo.ExcelID);
    this._stepActions.Init(this._shtData, (IStepInfo) this, new TPS.RunTime.Quest.InvokeAction(this.InvokeAction), new Func<bool>(this.CheckCondition), new Action(this.UpdateStep), onlyExecuteTag);
  }

  private void InvokeAction(InvokeActionParams param)
  {
    if (param.tag == ActionTag.LimitKillTime)
    {
      this.LimitKillTime(param.valuePars.val1, param.valuePars.val2, param.valuePars.val3, param.valuePars.val4);
    }
    else
    {
      ActionConfig actionConfig;
      if (QuestEventTool.ACITIONMAPPING.TryGetValue(param.tag, out actionConfig) && !this._isOnlyExecuteTag && !this._isOnlySetTag)
      {
        param.questID = this.QuestInfo.ExcelID;
        param.stepID = this.ExcelID;
        param.actionConfig = actionConfig;
        this.QuestInfo.questActionHandle.Invoke(param);
      }
    }
    if (param.questTagID == 0)
      return;
    QuestTagSht questSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(param.questTagID);
    if (questSht == null)
      return;
    switch (param.tag)
    {
      case ActionTag.Add:
      case ActionTag.AddScore:
        this.AddTag(questSht, param.valuePars.val1);
        break;
      case ActionTag.Update:
      case ActionTag.TagValueSet:
        this.SetTag(questSht, param.valuePars.val1);
        break;
      case ActionTag.AddSynchronizeTag:
        TagHandle.ChangeTag(questSht.QuestTag, param.valuePars.val1, ActionTag.AddSynchronizeTag);
        break;
      case ActionTag.ClearTag:
        TagHandle.ChangeTag(questSht.QuestTag, 0, ActionTag.UpdateSynchronizeTag);
        break;
      case ActionTag.UpdateSynchronizeTag:
        TagHandle.ChangeTag(questSht.QuestTag, param.valuePars.val1, ActionTag.UpdateSynchronizeTag);
        break;
      case ActionTag.SetDamageStatisticsTag:
      case ActionTag.SetPickupDropTag:
      case ActionTag.SetGoldTag:
        this.SetSpecialTag(param.tag, questSht, param.valuePars);
        break;
    }
  }

  public void LimitKillTime(int tagID, int limitTime, int val3, int val4)
  {
    this._timer = Timing.CallPeriodically((float) int.MaxValue, (float) limitTime, (Action) (() =>
    {
      QuestTagSht questSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(tagID);
      if (questSht == null)
        return;
      this.SetTag(questSht, 0);
    }));
  }

  private void AddTag(QuestTagSht questSht, int tagValue)
  {
    string questTag = questSht.QuestTag;
    this._questTag.AddTag(questTag, tagValue);
    if (questSht.InnerFlag != 1)
      GameTagManager.QuestAddTagValue(questTag, tagValue);
    TagHandle.ChangeTag(questSht.QuestTag, tagValue, ActionTag.Add);
  }

  private void SetSpecialTag(ActionTag actionTag, QuestTagSht questSht, ValuePars paramValuePars)
  {
    string questTag = questSht.QuestTag;
    int specificTag = QuestEventTool.GetSpecificTag(actionTag, paramValuePars);
    this._questTag.AddTag(questTag, specificTag);
    if (questSht.InnerFlag != 1)
      GameTagManager.QuestAddTagValue(questTag, specificTag);
    TagHandle.ChangeTag(questSht.QuestTag, specificTag, ActionTag.Update);
  }

  private void SetTag(QuestTagSht questSht, int tagValue)
  {
    string questTag = questSht.QuestTag;
    this._questTag.SetTag(questTag, tagValue);
    if ((questSht != null ? (questSht.InnerFlag != 1 ? 1 : 0) : 1) != 0)
      GameTagManager.QuestSetTag(questTag, tagValue);
    TagHandle.ChangeTag(questSht.QuestTag, tagValue, ActionTag.Update);
  }

  public int GetCurrentTag()
  {
    return this._finishCondition == null ? 0 : this._finishCondition.GetCurrentTag();
  }

  public bool CheckCondition()
  {
    return this._finishCondition == null || this._finishCondition.CheckCondition() && this.CheckQuestCanFinish();
  }

  public void UpdateStep()
  {
    this._isStepFinished = true;
    this._stepActions.InvokeEndStepAction();
    Timing.KillCoroutines(this._endStepTimer);
    this.EndStep();
  }

  private void EndStep()
  {
    if (this.StateData == null)
      return;
    switch (this.StateData.State)
    {
      case RewardStateType.QuestStateInvalid:
        break;
      case RewardStateType.Finished:
        break;
      default:
        this.StateData.State = RewardStateType.Finished;
        this._finishCondition?.EndStep();
        this._stepActions.InvokeEndStepAction();
        this._stepActions?.EndStep();
        this.QuestInfo.SetStepFinish(this);
        GlobalEvent.DispatchEvent("OnStepFinish", (object) this.ExcelID, (object) this.QuestInfo.ExcelID);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("OnStepFinish", this.ExcelID, this.QuestInfo.ExcelID);
        QuestReport.InGameQuestStepReport(this.ExcelID, this.QuestInfo.GetQuestType());
        this.QuestInfo.SendSetQuestStepsRequest(this.ExcelID, RewardStateType.Finished);
        QuestUpdateEvent stepEndEvent = this._stepEndEvent;
        if (stepEndEvent != null)
          stepEndEvent(this._shtData.Goto, this._isOnlyExecuteTag, this._isFinishAllGoto);
        Timing.KillCoroutines(this._timer);
        break;
    }
  }

  public void CancelStep()
  {
    if (this.StateData == null || this.StateData.State == RewardStateType.Finished)
      return;
    this._finishCondition?.EndStep();
    this._stepActions?.EndStep();
    Timing.KillCoroutines(this._timer);
    this.StateData.State = RewardStateType.QuestStateInvalid;
    this.QuestInfo.SendSetQuestStepsRequest(this.ExcelID, RewardStateType.QuestStateInvalid);
    GlobalEvent.DispatchEvent("OnStepCancel", (object) this.ExcelID, (object) this.QuestInfo.ExcelID);
  }

  public BattleQuestStepData GetStepData() => this.StateData;

  public RewardStateType GetState()
  {
    return this.StateData == null ? RewardStateType.QuestStateInvalid : this.StateData.State;
  }

  public bool GetShow() => this._shtData != null && this._shtData.Show == 1;

  static StepData()
  {
    foreach (TPSData.QuestType questType in Enum.GetValues(typeof (TPSData.QuestType)))
    {
      if (questType.ToString().EndsWith("Reputation"))
        StepData.s_ReputationQuestTypes.Add(questType);
    }
  }

  private bool CheckQuestCanFinish()
  {
    QuestSht questSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestSht>(this.QuestInfo.ExcelID);
    return questSht != null && Array.IndexOf<TPSData.QuestType>(StepData.s_ExcludedQuestTypes, questSht.QuestType) < 0 && !StepData.s_ReputationQuestTypes.Contains(questSht.QuestType);
  }

  public QuestCondition.ConditionInfo GetFinishConditionInfo()
  {
    return this._finishCondition?.GetConditionInfo();
  }
}
