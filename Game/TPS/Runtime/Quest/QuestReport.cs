// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestReport
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Opsive.Shared.Events;
using Protos;
using System;
using System.Collections.Generic;
using TPS.Net;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public static class QuestReport
{
  private static Protos.StepData protoStepData;
  private static readonly Dictionary<int, RewardStateType> allStepStateMap = new Dictionary<int, RewardStateType>();
  private static readonly StepPushRequest _StepPushRequest = new StepPushRequest();
  private static readonly Dictionary<int, Dictionary<int, RepeatedField<Protos.StepData>>> _QuestStepsMap = new Dictionary<int, Dictionary<int, RepeatedField<Protos.StepData>>>();

  public static void Update() => QuestReport.SendQuestStepsRequest();

  public static void InGameQuestStepReport(int stepID, QuestType type)
  {
    if (type != QuestType.InGame)
      return;
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    switch (levelSht.NodeType)
    {
      case TPSData.NodeType.Story:
      case TPSData.NodeType.OnlyStory:
      case TPSData.NodeType.OnlyQuest:
      case TPSData.NodeType.Junction:
      case TPSData.NodeType.SideStory:
      case TPSData.NodeType.SpecialSideStory:
        if (Singleton<ExcelDataLoader>.GetInstance().Get<StepSht>(stepID).Show != 1)
          break;
        QuestReport._StepPushRequest.LevelID = levelSht.ID;
        QuestReport._StepPushRequest.StepID = stepID;
        NetworkManager.SendProtoMessage((IMessage) QuestReport._StepPushRequest);
        break;
    }
  }

  public static void AddStepsRequestItem(
    int poolID,
    int questID,
    int StepID,
    RewardStateType type)
  {
    QuestReport.protoStepData = new Protos.StepData();
    QuestReport.protoStepData.State = type;
    QuestReport.protoStepData.StepID = StepID;
    if (!QuestReport._QuestStepsMap.ContainsKey(poolID))
      QuestReport._QuestStepsMap[poolID] = new Dictionary<int, RepeatedField<Protos.StepData>>();
    if (!QuestReport._QuestStepsMap[poolID].ContainsKey(questID))
      QuestReport._QuestStepsMap[poolID][questID] = new RepeatedField<Protos.StepData>();
    QuestReport._QuestStepsMap[poolID][questID].Add(QuestReport.protoStepData);
  }

  private static void SendQuestStepsRequest()
  {
    if (QuestReport._QuestStepsMap.Count <= 0)
      return;
    try
    {
      string str = "@任务系统, 发送Step同步请求,";
      SetQuestStepsRequest questStepsRequest = new SetQuestStepsRequest();
      foreach (KeyValuePair<int, Dictionary<int, RepeatedField<Protos.StepData>>> questSteps in QuestReport._QuestStepsMap)
      {
        QuestPoolWithSteps questPoolWithSteps = new QuestPoolWithSteps();
        questStepsRequest.QuestPoolStepData.Add(questPoolWithSteps);
        questPoolWithSteps.QuestPoolID = questSteps.Key;
        foreach (KeyValuePair<int, RepeatedField<Protos.StepData>> keyValuePair in questSteps.Value)
        {
          QuestWithSteps questWithSteps = new QuestWithSteps();
          questWithSteps.QuestID = keyValuePair.Key;
          questWithSteps.StepData.AddRange((IEnumerable<Protos.StepData>) keyValuePair.Value);
          QuestReport.AddStepState(keyValuePair.Value);
          str += $"QuestID:{keyValuePair.Key},StepID:{keyValuePair.Value};";
          questPoolWithSteps.QuestStepData.Add(questWithSteps);
        }
      }
      NetworkManager.SendProtoMessage((IMessage) questStepsRequest);
    }
    catch (Exception ex)
    {
      LogManager.LogError("@任务系统, 局外任务上报Step出Bug了,找lqh, 详情:" + ex.Message);
      throw;
    }
    finally
    {
      QuestReport._QuestStepsMap.Clear();
    }
  }

  public static void AddStepState(RepeatedField<Protos.StepData> stepDataList)
  {
    foreach (Protos.StepData stepData in stepDataList)
    {
      QuestReport.allStepStateMap[stepData.StepID] = stepData.State;
      Opsive.Shared.Events.EventHandler.ExecuteEvent("OnStepChange");
    }
  }

  public static RewardStateType GetStepState(int stepID)
  {
    RewardStateType rewardStateType;
    return QuestReport.allStepStateMap.TryGetValue(stepID, out rewardStateType) ? rewardStateType : RewardStateType.UnStart;
  }

  public static void SetQuestStepsResponse(Protos.SetQuestStepsResponse response)
  {
    if (response.InteractionState == null)
      return;
    foreach (InteractionState interactionState in response.InteractionState)
      Singleton<NPCStateDataService>.instance.InteractionStateChangeResponse(interactionState);
  }

  public static void Clear() => QuestReport.allStepStateMap.Clear();
}
