// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using Protos;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Net;
using TPS.RunTime.Battle;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class QuestManager : Singleton<QuestManager>
{
  private List<QuestData> LevelQuest;
  private List<QuestData> ExtraQuest;
  private List<int> FinishQuest;
  private readonly HashSet<int> tasks = new HashSet<int>();
  private readonly HashSet<int> extraTasks = new HashSet<int>();
  private List<QuestData> mInGameLockQuest;
  private bool _dirty;

  public List<QuestData> AllQuest { get; private set; }

  public Dictionary<int, QuestData> GlobalQuest { get; private set; }

  public override void Init()
  {
    base.Init();
    this.AllQuest = new List<QuestData>();
    this.LevelQuest = new List<QuestData>();
    this.ExtraQuest = new List<QuestData>();
    this.GlobalQuest = new Dictionary<int, QuestData>();
    this.mInGameLockQuest = new List<QuestData>();
    this.FinishQuest = new List<int>();
    this.AddListener();
  }

  public override void UnInit()
  {
    this.GlobalQuest.Clear();
    this.RemoveListener();
    this.mInGameLockQuest.Clear();
    base.UnInit();
  }

  public void Update(float elapseSeconds, float realElapseSeconds)
  {
    QuestReport.Update();
    if (!this._dirty)
      return;
    this._dirty = false;
    foreach (QuestData questData in this.AllQuest)
      questData.Update();
    foreach (KeyValuePair<int, QuestData> keyValuePair in this.GlobalQuest)
      keyValuePair.Value.Update();
    for (int index = 0; index < this.mInGameLockQuest.Count; ++index)
    {
      if (this.mInGameLockQuest[index].CheckStartCondition())
        this.mInGameLockQuest[index].OpenQuest();
    }
    GlobalEvent.DispatchEvent("CheckCondition");
  }

  public void LateUpdate() => TagHandle.LateUpdate();

  public void SetDirty() => this._dirty = true;

  public void OpenAllQuest()
  {
    this.InitLevelStageQuest();
    this.OpenLevelQuest();
    this.OpenExtraQuest();
  }

  private void OpenLevelQuest()
  {
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    if (levelSht == null)
      return;
    int task = levelSht.Task;
    if (task == 0)
      return;
    QuestData questData = ReferencePool.Acquire<QuestData>();
    questData.Init(task, QuestType.InGame);
    if (questData.CheckStartCondition())
      questData.OpenQuest();
    else
      this.mInGameLockQuest.Add(questData);
    this.LevelQuest.Add(questData);
    this.AllQuest.Add(questData);
  }

  private void OpenExtraQuest()
  {
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    if (levelSht == null)
      return;
    foreach (int num in levelSht.ExtraTask)
    {
      if (num != 0)
      {
        QuestSht questSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestSht>(num);
        if (questSht != null && questSht.StartCondition > 0)
        {
          QuestConditionSht questConditionSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestConditionSht>(questSht.StartCondition);
          if (questConditionSht != null && questConditionSht.ConditionTag == ConditionTag.Probability && questConditionSht.Val1 < UnityEngine.Random.Range(0, 101))
            continue;
        }
        QuestData questData = ReferencePool.Acquire<QuestData>();
        questData.Init(num, QuestType.InGame);
        if (questData.CheckStartCondition())
          questData.OpenQuest();
        else
          this.mInGameLockQuest.Add(questData);
        this.ExtraQuest.Add(questData);
        this.AllQuest.Add(questData);
      }
    }
  }

  public void OpenGlobalQuest(int questID, int poolID, Dictionary<int, Protos.StepData> reconnectSteps)
  {
    if (this.GlobalQuest.ContainsKey(questID))
      return;
    QuestData questData = ReferencePool.Acquire<QuestData>();
    questData.Init(questID, QuestType.OutGame, poolID, reconnectSteps);
    if (!questData.CheckStartCondition())
      LogManager.LogError($"@任务系统, 开启了开始条件未达成的任务: {questID} >>>>>>>>>>>");
    questData.OpenQuest();
    this.GlobalQuest.Add(questID, questData);
  }

  public void FinishGlobalQuest(int questID)
  {
    this.FinishQuest.Add(questID);
    QuestEvent.SpecificQuestFinish(questID);
    this.RemoveGlobalQuest(questID);
  }

  public void RemoveGlobalQuest(int questID)
  {
    if (this.GlobalQuest.ContainsKey(questID))
    {
      QuestData questData = this.GlobalQuest[questID];
      this.GlobalQuest.Remove(questID);
      questData.Dispose();
    }
    this.mInGameLockQuest.RemoveAll((Predicate<QuestData>) (data => data.ExcelID == questID));
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("ReleaseMission", questID);
  }

  public void CommandFinishQuest()
  {
    foreach (QuestData questData in this.AllQuest)
      questData.ForceFinishQuest();
  }

  public void CommandFinishStep()
  {
    foreach (QuestData questData in this.AllQuest)
      questData?.CommandFinishStep();
  }

  public void ClearAllQuest()
  {
    foreach (QuestData questData in this.AllQuest)
    {
      GlobalEvent.DispatchEvent("OnQuestRelease", (object) questData.ExcelID);
      this.FinishQuest.Add(questData.ExcelID);
      questData.Dispose();
    }
    this.AllQuest.Clear();
    this.LevelQuest.Clear();
    this.ExtraQuest.Clear();
    this.mInGameLockQuest.Clear();
    this.tasks.Clear();
    this.extraTasks.Clear();
  }

  public void ClearAllFinishQuest()
  {
    List<QuestData> list = this.AllQuest.Where<QuestData>((Func<QuestData, bool>) (quest =>
    {
      BattleQuestRewardData questReward = quest.GetQuestReward();
      return questReward != null && questReward.State == RewardStateType.Finished;
    })).ToList<QuestData>();
    for (int index = list.Count - 1; index >= 0; --index)
    {
      QuestData questData = list[index];
      GlobalEvent.DispatchEvent("ClearInGameQuest", (object) questData);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("ClearInGameQuest", questData.ExcelID);
      this.LevelQuest.Remove(questData);
      this.ExtraQuest.Remove(questData);
      this.AllQuest.Remove(questData);
      this.FinishQuest.Add(questData.ExcelID);
      questData.Dispose();
    }
  }

  public void CancelStep(int stepID)
  {
    foreach (QuestData questData in this.AllQuest)
      questData.CancelStep(stepID);
    foreach (KeyValuePair<int, QuestData> keyValuePair in this.GlobalQuest)
      keyValuePair.Value.CancelStep(stepID);
  }

  public List<QuestData> GetFinishQuest()
  {
    return this.AllQuest.Select(quest => new
    {
      quest = quest,
      questReward = quest.GetQuestReward()
    }).Where(_param1 => _param1.questReward != null && _param1.questReward.State == RewardStateType.Finished).Select(_param1 => _param1.quest).ToList<QuestData>();
  }

  public List<StepData> GetStep()
  {
    List<StepData> step = new List<StepData>();
    foreach (QuestData questData in this.AllQuest)
    {
      BattleQuestRewardData questReward = questData.GetQuestReward();
      if ((questReward != null ? (questReward.State != RewardStateType.Finished ? 1 : 0) : 1) != 0)
        step.AddRange((IEnumerable<StepData>) questData.GetAllStep());
    }
    return step;
  }

  public List<StepData> GetLevelStep()
  {
    List<StepData> levelStep = new List<StepData>();
    foreach (QuestData questData in this.LevelQuest)
      levelStep.AddRange((IEnumerable<StepData>) questData.GetAllStep());
    return levelStep;
  }

  public List<StepData> GetExtraStep()
  {
    List<StepData> extraStep = new List<StepData>();
    foreach (QuestData questData in this.ExtraQuest)
      extraStep.AddRange((IEnumerable<StepData>) questData.GetAllStep());
    return extraStep;
  }

  public List<StepData> GetFinishStep()
  {
    List<StepData> finishStep = new List<StepData>();
    foreach (QuestData questData in this.AllQuest)
      finishStep.AddRange((IEnumerable<StepData>) questData.GetStepByState(RewardStateType.Finished));
    return finishStep;
  }

  public bool GetOngoingStep(int questID, out List<StepData> stepList)
  {
    stepList = (List<StepData>) null;
    QuestData questData;
    if (!this.GlobalQuest.TryGetValue(questID, out questData))
      return false;
    stepList = questData.OngoingStepArray;
    return true;
  }

  public bool GetOpenedStep(int questID, out List<StepData> stepList)
  {
    stepList = (List<StepData>) null;
    QuestData questData;
    if (!this.GlobalQuest.TryGetValue(questID, out questData))
      return false;
    stepList = questData.OpenStepArray;
    return true;
  }

  public static void QuestSpawnerClear()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("SpawnerClear", 0, 0, 0, 0, 0);
  }

  private void AddListener()
  {
    GlobalEvent.AddEvent((Enum) NetRspType.BattleQuestRewardResponse, new EventHandle(this.BattleQuestRewardResponseCB));
  }

  private void RemoveListener()
  {
    GlobalEvent.RemoveEvent((Enum) NetRspType.BattleQuestRewardResponse, new EventHandle(this.BattleQuestRewardResponseCB));
  }

  private void BattleQuestRewardResponseCB(object[] data)
  {
    if (!(data[0] is BattleQuestRewardResponse questRewardResponse))
      return;
    FightDataManager.ClearAsynchronousStageInfo();
    this.ClearAllFinishQuest();
    if (questRewardResponse.QuestData.Count <= 0)
      return;
    for (int index = 0; index < questRewardResponse.QuestData.Count; ++index)
    {
      QuestData questData = ReferencePool.Acquire<QuestData>();
      questData.Init(questRewardResponse.QuestData[index].QuestID, QuestType.InGame);
      if (questData.CheckStartCondition())
        questData.OpenQuest();
      else
        this.mInGameLockQuest.Add(questData);
      if (this.AllQuest == null)
        this.AllQuest = new List<QuestData>();
      this.AllQuest.Add(questData);
    }
  }

  public void MultiplayerEndlessNextTurnQuest(int questId)
  {
    FightDataManager.ClearAsynchronousStageInfo();
    this.ClearAllFinishQuest();
    QuestData questData = ReferencePool.Acquire<QuestData>();
    questData.Init(questId, QuestType.InGame);
    questData.OpenQuest();
    if (this.AllQuest == null)
      this.AllQuest = new List<QuestData>();
    this.AllQuest.Add(questData);
  }

  public void MultiplayerOpenQuestByServer(int questId)
  {
    FightDataManager.ClearAsynchronousStageInfo();
    this.ClearAllFinishQuest();
    QuestData questData = ReferencePool.Acquire<QuestData>();
    questData.Init(questId, QuestType.InGame);
    questData.OpenQuest();
    if (this.AllQuest == null)
      this.AllQuest = new List<QuestData>();
    this.AllQuest.Add(questData);
  }

  public List<QuestData> GetProgressQuestList()
  {
    List<QuestData> progressQuestList = new List<QuestData>();
    foreach (KeyValuePair<int, QuestData> keyValuePair in this.GlobalQuest)
      progressQuestList.Add(keyValuePair.Value);
    return progressQuestList;
  }

  public List<int> GetDoneQuestList() => this.FinishQuest;

  public Dictionary<string, int> GetAllTags() => GameEntry.Lua.GetTagData();

  public StageType GetInGameQuestStageType(int questID)
  {
    if (this.tasks.Contains(questID))
      return StageType.Task;
    return this.extraTasks.Contains(questID) ? StageType.Extra : StageType.Exception;
  }

  private void InitLevelStageQuest()
  {
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    this.tasks.Clear();
    this.OnInitLevelStageQuest(levelSht.Task, this.tasks);
    this.extraTasks.Clear();
    foreach (int questID in levelSht.ExtraTask)
      this.OnInitLevelStageQuest(questID, this.extraTasks);
  }

  private void OnInitLevelStageQuest(int questID, HashSet<int> list)
  {
    if (questID == 0 || list.Contains(questID))
      return;
    list.Add(questID);
    QuestSht questSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestSht>(questID);
    if (questSht == null)
      return;
    foreach (int questID1 in questSht.Goto)
      this.OnInitLevelStageQuest(questID1, list);
  }
}
