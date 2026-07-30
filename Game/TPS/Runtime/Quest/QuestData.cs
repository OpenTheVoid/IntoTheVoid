// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using MEC;
using Opsive.Shared.Events;
using Protos;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class QuestData : TagInterface, IReference, IQuestInfo
{
  private bool isDispose;
  private QuestType _questType;
  private StepAction[] QuestAction;
  private QuestCondition _startCondition;
  private QuestSht _shtData;
  private BattleQuestRewardData questReward;
  private List<StepData> mrLockStep;
  private List<StepData> mrExtraLockStep;
  private Dictionary<int, Protos.StepData> _reconnectStep;
  private bool isAllFinish;
  private bool isRestart;
  private int questConditionIndex;

  public int ExcelID { get; set; }

  public int PoolID { get; private set; }

  public List<StepData> StepArray { get; private set; }

  public List<StepData> ExtraStepArray { get; private set; }

  public List<StepData> OpenStepArray { get; private set; }

  public List<StepData> OngoingStepArray { get; private set; }

  public List<StepData> InitStepArray { get; private set; }

  public List<QuestCondition> _finishConditions { get; private set; }

  public Dictionary<string, int> stepTag { get; set; }

  public InvokeActionHandle questActionHandle { get; set; }

  public QuestSht ShtData => this._shtData;

  public void Update()
  {
    for (int index = this.mrLockStep.Count - 1; index >= 0; --index)
    {
      if (this.mrLockStep[index].CheckStartCondition())
      {
        this.TryOpenStep(this.mrLockStep[index]);
        this.mrLockStep.RemoveAt(index);
      }
    }
    for (int index = 0; index < this.mrExtraLockStep.Count; ++index)
    {
      if (this.mrExtraLockStep[index].CheckStartCondition())
      {
        this.TryOpenStep(this.mrExtraLockStep[index]);
        this.mrExtraLockStep.RemoveAt(index);
      }
    }
  }

  public void Init(
    int excelID,
    QuestType questType,
    int poolID = 0,
    Dictionary<int, Protos.StepData> reconnectStep = null)
  {
    this.isDispose = false;
    this.ExcelID = excelID;
    this.PoolID = poolID;
    this._questType = questType;
    this._reconnectStep = reconnectStep;
    this.InitConnectData();
    this._shtData = Singleton<ExcelDataLoader>.GetInstance().Get<QuestSht>(excelID);
    if (this._shtData == null)
      LogManager.LogError($"QuestSht没有找到ID:{excelID}");
    this.mrLockStep = new List<StepData>();
    this.mrExtraLockStep = new List<StepData>();
    this.OpenStepArray = new List<StepData>();
    this.OngoingStepArray = new List<StepData>();
    this._finishConditions = new List<QuestCondition>();
    if (this.questActionHandle == null)
    {
      InvokeActionHandle invokeActionHandle;
      this.questActionHandle = invokeActionHandle = new InvokeActionHandle();
    }
    if (this._shtData != null)
    {
      switch (this._shtData.QuestType)
      {
        case TPSData.QuestType.Level:
        case TPSData.QuestType.OnlineLevel:
          if (this._shtData.LevelFinishCondition.Length != 0 && this._shtData.LevelFinishCondition[0] != 0)
          {
            foreach (int excelID1 in this._shtData.LevelFinishCondition)
            {
              QuestCondition questCondition = ReferencePool.Acquire<QuestCondition>();
              this._finishConditions.Add(questCondition);
              questCondition.Init(excelID1, (TagInterface) this);
            }
            break;
          }
          break;
        default:
          QuestCondition questCondition1 = ReferencePool.Acquire<QuestCondition>();
          this._finishConditions.Add(questCondition1);
          questCondition1.Init(this._shtData.FinishCondition, (TagInterface) this);
          break;
      }
    }
    if (this.questReward == null)
      this.questReward = new BattleQuestRewardData();
    this.questReward.State = RewardStateType.UnStart;
    if (this._shtData != null && this._shtData.StartCondition != 0)
    {
      this._startCondition = ReferencePool.Acquire<QuestCondition>();
      this._startCondition.Init(this._shtData.StartCondition, (TagInterface) this);
    }
    if (this._shtData != null && this._shtData.QuestAction != null && this._shtData.QuestAction.Length != 0)
    {
      this.QuestAction = new StepAction[this._shtData.QuestAction.Length];
      for (int index = 0; index < this._shtData.QuestAction.Length; ++index)
      {
        if (this._shtData.QuestAction[index] != 0)
        {
          this.QuestAction[index] = ReferencePool.Acquire<StepAction>();
          this.QuestAction[index].Init(this._shtData.QuestAction[index], new TPS.RunTime.Quest.InvokeAction(this.InvokeAction));
        }
      }
    }
    if (this.stepTag == null)
      this.stepTag = new Dictionary<string, int>();
    this.stepTag.Clear();
    if (this.InitStepArray == null)
      this.InitStepArray = new List<StepData>();
    if (this.ExtraStepArray != null)
      return;
    this.ExtraStepArray = new List<StepData>();
  }

  private void InitConnectData()
  {
    if (this._reconnectStep == null)
      return;
    foreach (KeyValuePair<int, Protos.StepData> keyValuePair in this._reconnectStep)
    {
      if (keyValuePair.Value.State != RewardStateType.QuestStateInvalid)
      {
        StepSht stepSht = Singleton<ExcelDataLoader>.GetInstance().Get<StepSht>(keyValuePair.Key);
        if (stepSht.TutorialCondition == "Restart")
        {
          this.isRestart = true;
          break;
        }
        if (stepSht.TutorialCondition == "AllFinish")
        {
          this.isAllFinish = true;
          break;
        }
      }
    }
  }

  public void CommandFinishQuest()
  {
    if (this.StepArray != null)
    {
      foreach (StepData step in this.StepArray)
        step?.CommandFinish();
    }
    if (this.ExtraStepArray == null)
      return;
    foreach (StepData extraStep in this.ExtraStepArray)
      extraStep?.CommandFinish();
  }

  public void CommandFinishStep()
  {
    if (this.ExtraStepArray != null)
    {
      foreach (StepData extraStep in this.ExtraStepArray)
        extraStep?.CommandFinish();
    }
    if (this.StepArray == null)
      return;
    foreach (StepData step in this.StepArray)
      step?.CommandFinish();
  }

  public void ForceFinishQuest()
  {
    if (this._finishConditions.Count <= 0)
      return;
    this._finishConditions[0].SetFinishCondition();
  }

  public void CommandTagCondition()
  {
    if (this._finishConditions.Count > 0)
      this._finishConditions[0].SetFinishCondition();
    this.ForceFinishQuest();
  }

  public void Dispose()
  {
    this.isDispose = true;
    this.mrLockStep.Clear();
    this.mrExtraLockStep.Clear();
    if (this.InitStepArray != null)
    {
      foreach (StepData initStep in this.InitStepArray)
        initStep?.Dispose();
      this.InitStepArray = (List<StepData>) null;
    }
    Timing.CallDelayed(0.2f, new Action((this).Release));
  }

  public void Clear()
  {
    this.ExcelID = 0;
    this.stepTag.Clear();
    this.StepArray = (List<StepData>) null;
    this.ExtraStepArray.Clear();
    this.OpenStepArray.Clear();
    this.OngoingStepArray.Clear();
    this.questActionHandle.Clear();
    this.questReward = (BattleQuestRewardData) null;
    this._reconnectStep = (Dictionary<int, Protos.StepData>) null;
    this.isAllFinish = false;
    this.isRestart = false;
    if (this.QuestAction != null)
    {
      foreach (StepAction reference in this.QuestAction)
      {
        if (reference != null)
          ((IReference) reference).Release();
      }
      this.QuestAction = (StepAction[]) null;
    }
    QuestCondition startCondition = this._startCondition;
    if (startCondition != null)
      ((IReference) startCondition).Release();
    this._startCondition = (QuestCondition) null;
    foreach (QuestCondition finishCondition in this._finishConditions)
    {
      if (finishCondition != null)
        ((IReference) finishCondition).Release();
    }
    this._finishConditions.Clear();
  }

  public bool CheckStartCondition()
  {
    return this._startCondition == null || this._startCondition.CheckCondition();
  }

  public bool CheckFinishCondition()
  {
    if (this._finishConditions == null)
      return true;
    for (int index = 0; index < this._finishConditions.Count; ++index)
    {
      if (this._finishConditions[index].CheckCondition())
      {
        this.questConditionIndex = index;
        return true;
      }
    }
    return false;
  }

  public void OpenQuest()
  {
    if (this._shtData == null)
      return;
    GlobalEvent.DispatchEvent(nameof (OpenQuest), (object) this.ExcelID);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, QuestType>(nameof (OpenQuest), this.ExcelID, this._questType);
    int length = this._shtData.StepLines.Length;
    this.StepArray = new List<StepData>();
    this.questReward.QuestID = this.ExcelID;
    this.questReward.State = RewardStateType.Unfinished;
    for (int index = 0; index < length; ++index)
    {
      int stepLine = this._shtData.StepLines[index];
      if (stepLine == 0)
      {
        LogManager.LogError($"@任务系统, Quest:{this.ExcelID}, StepLines为0, 请检查任务配置");
      }
      else
      {
        StepData stepData;
        if (!this.TryCreateStepData(stepLine, out stepData))
        {
          this.StepArray.Add(stepData);
          if (this.CheckSkipStep(stepData.ExcelID))
          {
            if (this.TryOpenStep(stepData, true, this.isAllFinish))
              stepData.CommandFinish();
          }
          else if (stepData.CheckStartCondition())
          {
            this.TryOpenStep(stepData);
          }
          else
          {
            this.mrLockStep.Add(stepData);
            this.SendSetQuestStepsRequest(stepData.ExcelID, RewardStateType.UnStart);
          }
        }
      }
    }
    foreach (StepData step in this.StepArray)
      this.questReward.StepData.Add(step.GetStepData());
  }

  private bool CheckSkipStep(int stepID)
  {
    Protos.StepData stepData;
    return this._reconnectStep != null && !this.isRestart && (this.isAllFinish || this._reconnectStep.TryGetValue(stepID, out stepData) && stepData.State == RewardStateType.Finished);
  }

  public void SendSetQuestStepsRequest(int StepID, RewardStateType type)
  {
    Protos.StepData stepData;
    if (this._questType == QuestType.InGame || this._reconnectStep != null && this._reconnectStep.TryGetValue(StepID, out stepData) && stepData.State == type)
      return;
    QuestReport.AddStepsRequestItem(this.PoolID, this._shtData.ID, StepID, type);
  }

  public void EndQuest()
  {
    if (this.questReward.State == RewardStateType.Finished)
      return;
    QuestEvent.FinishQuest();
    if (this.QuestAction != null)
    {
      foreach (StepAction stepAction in this.QuestAction)
        stepAction?.Invoke();
    }
    this.GotoNextQuest();
  }

  private void GotoNextQuest()
  {
    this.questReward.State = RewardStateType.Finished;
    if (this._questType != QuestType.InGame)
      return;
    BattleQuestRewardRequest rewardRequest = new BattleQuestRewardRequest();
    this.questReward.RewardIndex = this.questConditionIndex;
    rewardRequest.QuestData.Add(this.questReward);
    foreach (KeyValuePair<string, int> keyValuePair in this.stepTag)
    {
      StatActionData statActionData = new StatActionData()
      {
        StatType = keyValuePair.Key,
        Value = keyValuePair.Value,
        ActionType = StatActionType.ActionTypeNormal
      };
      rewardRequest.StatData.Add(statActionData);
    }
    int num = 0;
    if (Singleton<MapManager>.instance.activeRoom is EndlessRoom activeRoom)
      num = activeRoom.GetCurrentWave();
    rewardRequest.Round = num;
    FightDataManager.SendBattleQuestRewardReq(rewardRequest, true);
  }

  public void SetStepFinish(StepData stepData)
  {
    if (!this.OngoingStepArray.Contains(stepData))
      return;
    this.OngoingStepArray.Remove(stepData);
  }

  private void GotoNextStep(int[] stepIDArray, bool _OnlyExecuteTag, bool _FinishAllGoto)
  {
    if (this.isDispose)
      return;
    if (this.CheckFinishCondition())
    {
      this.EndQuest();
      if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
        return;
      Singleton<QuestManager>.instance.ClearAllFinishQuest();
    }
    else
    {
      if (stepIDArray.Length == 0 || stepIDArray.Length == 1 && stepIDArray[0] == 0)
        return;
      for (int index = 0; index < stepIDArray.Length && !this.isDispose && this.questReward.State != RewardStateType.Finished; ++index)
      {
        int stepId = stepIDArray[index];
        StepData stepData;
        if (stepId != 0 && !this.TryCreateStepData(stepId, out stepData))
        {
          if (_FinishAllGoto)
          {
            if (this.CanOpenStep(stepData))
            {
              this.ExtraStepArray.Add(stepData);
              this.OpenStep(stepData, true, true);
              stepData.CommandFinish();
            }
          }
          else if (_OnlyExecuteTag)
          {
            if (this.CheckSkipStep(stepId))
            {
              if (this.CanOpenStep(stepData))
              {
                this.ExtraStepArray.Add(stepData);
                this.OpenStep(stepData, true, this.isAllFinish);
                stepData.CommandFinish();
              }
            }
            else
              this.OpenNextStep(stepData);
          }
          else
            this.OpenNextStep(stepData);
        }
      }
    }
  }

  private void OpenNextStep(StepData stepData)
  {
    if (stepData.CheckStartCondition())
    {
      if (!this.CanOpenStep(stepData))
        return;
      this.ExtraStepArray.Add(stepData);
      this.questReward.StepData.Add(stepData.GetStepData());
      this.OpenStep(stepData);
    }
    else
    {
      this.mrExtraLockStep.Add(stepData);
      this.SendSetQuestStepsRequest(stepData.ExcelID, RewardStateType.UnStart);
    }
  }

  private bool TryCreateStepData(int stepID, out StepData stepData)
  {
    stepData = (StepData) null;
    StepSht sht = Singleton<ExcelDataLoader>.GetInstance().Get<StepSht>(stepID);
    Protos.StepData stepData1;
    if (sht == null || this._reconnectStep != null && this._reconnectStep.TryGetValue(stepID, out stepData1) && stepData1.State == RewardStateType.QuestStateInvalid)
      return true;
    stepData = ReferencePool.Acquire<StepData>();
    stepData.Init(sht, new QuestUpdateEvent(this.GotoNextStep), (IQuestInfo) this, (TagInterface) this);
    this.InitStepArray.Add(stepData);
    return false;
  }

  private bool TryOpenStep(StepData stepData, bool onlyExecuteTag = false, bool finishAllGoto = false)
  {
    if (stepData.shtData == null || stepData.shtData.TriggerOnce == 1 && this.OpenStepArray.Any<StepData>((Func<StepData, bool>) (step => step.ExcelID == stepData.ExcelID)))
      return false;
    this.OpenStepArray.Add(stepData);
    this.OngoingStepArray.Add(stepData);
    GlobalEvent.DispatchEvent("OnStepOpen", (object) this.ExcelID, (object) stepData.ExcelID);
    GlobalEvent.DispatchEvent("OnNextStepOpen", (object) this, (object) stepData);
    stepData.OpenStep(onlyExecuteTag, finishAllGoto);
    return true;
  }

  private bool CanOpenStep(StepData stepData)
  {
    StepSht stepSht = Singleton<ExcelDataLoader>.GetInstance().Get<StepSht>(stepData.ExcelID);
    return stepSht != null && (stepSht.TriggerOnce != 1 || !this.OpenStepArray.Any<StepData>((Func<StepData, bool>) (step => step.ExcelID == stepData.ExcelID)));
  }

  private void OpenStep(StepData stepData, bool onlyExecuteTag = false, bool finishAllGoto = false)
  {
    this.OpenStepArray.Add(stepData);
    this.OngoingStepArray.Add(stepData);
    GlobalEvent.DispatchEvent("OnStepOpen", (object) this.ExcelID, (object) stepData.ExcelID);
    GlobalEvent.DispatchEvent("OnNextStepOpen", (object) this, (object) stepData);
    stepData.OpenStep(onlyExecuteTag, finishAllGoto);
  }

  public void CancelStep(int stepID)
  {
    BattleQuestRewardData questReward = this.questReward;
    if (questReward == null || questReward.State != RewardStateType.Unfinished)
      return;
    foreach (StepData step in this.StepArray)
    {
      if (step.ExcelID == stepID)
        step.CancelStep();
    }
    foreach (StepData extraStep in this.ExtraStepArray)
    {
      if (extraStep.ExcelID == stepID)
        extraStep.CancelStep();
    }
    this.mrLockStep.RemoveAll((Predicate<StepData>) (step => step.ExcelID == stepID));
    this.mrExtraLockStep.RemoveAll((Predicate<StepData>) (step => step.ExcelID == stepID));
  }

  public BattleQuestRewardData GetQuestReward() => this.questReward;

  public List<StepData> GetAllStep()
  {
    List<StepData> allStep = new List<StepData>();
    if (this.StepArray == null)
      return allStep;
    allStep.AddRange((IEnumerable<StepData>) this.StepArray);
    if (this.ExtraStepArray != null)
      allStep.AddRange((IEnumerable<StepData>) this.ExtraStepArray);
    return allStep;
  }

  public List<StepData> GetStepByState(RewardStateType state)
  {
    List<StepData> list = this.StepArray.Where<StepData>((Func<StepData, bool>) (stepData => stepData != null && stepData.GetStepData().State == state)).ToList<StepData>();
    if (this.ExtraStepArray != null)
      list.AddRange(this.ExtraStepArray.Where<StepData>((Func<StepData, bool>) (stepData => stepData.GetStepData().State == state)));
    return list;
  }

  private void InvokeAction(InvokeActionParams param)
  {
    if (param.tag == ActionTag.LimitKillTime)
      LogManager.LogError("暂未实现！！");
    ActionConfig actionConfig;
    if (QuestEventTool.ACITIONMAPPING.TryGetValue(param.tag, out actionConfig))
    {
      param.questID = this.ExcelID;
      param.actionConfig = actionConfig;
      this.questActionHandle.Invoke(param);
    }
    else if (param.questTagID != 0)
    {
      QuestTagSht questSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(param.questTagID);
      if (questSht != null)
      {
        switch (param.tag)
        {
          case ActionTag.Add:
            this.AddTag(questSht.QuestTag, param.valuePars.val1);
            break;
          case ActionTag.Update:
            this.SetTag(questSht.QuestTag, param.valuePars.val1);
            break;
          case ActionTag.ClearTag:
            TagHandle.ChangeTag(questSht.QuestTag, 0, ActionTag.UpdateSynchronizeTag);
            break;
          case ActionTag.ClearAndReset:
            this.ClearAndReset(questSht, param.valuePars.val1);
            break;
        }
      }
    }
    Singleton<QuestManager>.GetInstance().SetDirty();
  }

  public bool CheckTagValue(GameTagManager.TagCheck cond, string questTag, string result)
  {
    int num = int.Parse(result);
    int tag = this.GetTag(questTag);
    switch (cond)
    {
      case GameTagManager.TagCheck.Equal:
        return tag == num;
      case GameTagManager.TagCheck.NotEqual:
        return tag != num;
      case GameTagManager.TagCheck.Greater:
        return tag > num;
      case GameTagManager.TagCheck.NotLess:
        return tag >= num;
      case GameTagManager.TagCheck.Less:
        return tag < num;
      case GameTagManager.TagCheck.NotGreater:
        return tag <= num;
      case GameTagManager.TagCheck.Probability:
        return int.Parse(questTag) >= num;
      default:
        LogManager.LogError($"未实现类型: {cond}");
        return false;
    }
  }

  public int GetTag(string questTag)
  {
    return CollectionExtensions.GetValueOrDefault<string, int>((IReadOnlyDictionary<string, int>) this.stepTag, questTag, 0);
  }

  public void SetTag(string questTag, int tagValue) => this.stepTag[questTag] = tagValue;

  public void AddTag(string questTag, int tagValue)
  {
    if (this.stepTag.TryAdd(questTag, tagValue))
      return;
    this.stepTag[questTag] = this.stepTag[questTag] + tagValue;
  }

  private void ClearAndReset(QuestTagSht questSht, int questID)
  {
    LuaCSharpBridgeUtil.ClearAndReset(questSht.QuestTag, questID);
  }

  public QuestType GetQuestType() => this._questType;

  public RewardStateType GetState()
  {
    return this.questReward == null ? RewardStateType.QuestStateInvalid : this.questReward.State;
  }

  public List<QuestCondition.ConditionInfo> GetFinishConditionInfos()
  {
    List<QuestCondition.ConditionInfo> finishConditionInfos = new List<QuestCondition.ConditionInfo>();
    if (this._finishConditions == null || this._finishConditions.Count == 0)
      return finishConditionInfos;
    if (this._finishConditions.Count == 1)
    {
      QuestCondition.ConditionInfo conditionInfo = this._finishConditions[0].GetConditionInfo();
      finishConditionInfos.Add(conditionInfo);
    }
    else
    {
      foreach (QuestCondition finishCondition in this._finishConditions)
      {
        QuestCondition.ConditionInfo conditionInfo = finishCondition.GetConditionInfo();
        finishConditionInfos.Add(conditionInfo);
      }
    }
    return finishConditionInfos;
  }
}
