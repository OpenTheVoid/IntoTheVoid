// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrackData_Quest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Quest;
using TPSData;
using UnityEngine.Pool;
using XLua;

#nullable disable
namespace TPS.RunTime;

public class TrackData_Quest
{
  public readonly Dictionary<int, List<int>> trackDataList = new Dictionary<int, List<int>>();
  private LuaTable _trackQuestList;

  public void Init()
  {
    GlobalEvent.AddEvent("TrackingQuestChangeEvent", new EventHandle(this.OnTrackingQuestChanged));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("OnStepOpen", new Action<int, int>(this.OnStepOpen));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("OnStepFinish", new Action<int, int>(this.OnStepFinish));
    Opsive.Shared.Events.EventHandler.RegisterEvent<InteractiveUnit>("OnCreateMainInteractive", new Action<InteractiveUnit>(this.OnInteractiveCreated));
  }

  public void UnInit()
  {
    GlobalEvent.RemoveEvent("TrackingQuestChangeEvent", new EventHandle(this.OnTrackingQuestChanged));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("OnStepOpen", new Action<int, int>(this.OnStepOpen));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("OnStepFinish", new Action<int, int>(this.OnStepFinish));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<InteractiveUnit>("OnCreateMainInteractive", new Action<InteractiveUnit>(this.OnInteractiveCreated));
  }

  public void Clear()
  {
    foreach (KeyValuePair<int, List<int>> trackData in this.trackDataList)
      CollectionPool<List<int>, int>.Release(trackData.Value);
    this.trackDataList.Clear();
    this._trackQuestList = (LuaTable) null;
    Singleton<TrackSystem>.instance.StopTracking(TrackType.Quest);
  }

  private void OnTrackingQuestChanged(object[] args)
  {
    this._trackQuestList = args[0] as LuaTable;
    this.RefreshTrackData();
  }

  private void OnStepOpen(int stepID, int questID)
  {
    if (this._trackQuestList == null || Singleton<ExcelDataLoader>.instance.Get<StepSht>(stepID).LinkUnitID <= 0)
      return;
    this.RefreshTrackData();
  }

  private void OnStepFinish(int stepID, int questID)
  {
    if (Singleton<ExcelDataLoader>.instance.Get<StepSht>(stepID).LinkUnitID <= 0)
      return;
    this.RefreshTrackData();
  }

  private void OnInteractiveCreated(InteractiveUnit unit)
  {
    List<int> intList;
    if (Singleton<TrackSystem>.instance.HasActiveTracking(TrackType.Quest) || !this.trackDataList.TryGetValue(unit.LevelID, out intList) || intList == null || intList.Count <= 0)
      return;
    int questID = intList[0];
    Singleton<TrackSystem>.instance.StartTracking(this.CreateTrackInfo(unit, questID));
  }

  private void RefreshTrackData()
  {
    foreach (KeyValuePair<int, List<int>> trackData in this.trackDataList)
      CollectionPool<List<int>, int>.Release(trackData.Value);
    this.trackDataList.Clear();
    this._trackQuestList?.ForEach<int, int>((Action<int, int>) ((index, questID) =>
    {
      List<StepData> stepList;
      if (!Singleton<QuestManager>.instance.GetOngoingStep(questID, out stepList))
        return;
      for (int index1 = 0; index1 < stepList.Count; ++index1)
      {
        int excelId = stepList[index1].ExcelID;
        if (excelId > 0)
        {
          int linkUnitId = Singleton<ExcelDataLoader>.instance.Get<StepSht>(excelId).LinkUnitID;
          if (linkUnitId > 0)
          {
            List<int> intList;
            if (!this.trackDataList.TryGetValue(linkUnitId, out intList))
            {
              intList = CollectionPool<List<int>, int>.Get();
              this.trackDataList.Add(linkUnitId, intList);
            }
            intList.Add(questID);
          }
        }
      }
    }));
    this.PushToTrackSystem();
  }

  private void PushToTrackSystem()
  {
    Singleton<TrackSystem>.instance.StopTracking(TrackType.Quest);
    foreach (KeyValuePair<int, List<int>> trackData in this.trackDataList)
    {
      List<int> intList = trackData.Value;
      if (intList != null && intList.Count > 0)
      {
        InteractiveUnit unitByLevelId = Singleton<InteractiveManager>.instance.GetUnitByLevelID(trackData.Key);
        if (unitByLevelId != null && (bool) (UnityEngine.Object) unitByLevelId.beObject && (bool) (UnityEngine.Object) unitByLevelId.beObject.transform)
        {
          int questID = trackData.Value[0];
          Singleton<TrackSystem>.instance.StartTracking(this.CreateTrackInfo(unitByLevelId, questID));
          break;
        }
      }
    }
  }

  private TrackTargetInfo CreateTrackInfo(InteractiveUnit unit, int questID)
  {
    int num;
    switch (Singleton<ExcelDataLoader>.instance.Get<QuestSht>(questID).QuestType)
    {
      case TPSData.QuestType.Main:
        num = 61288983;
        break;
      case TPSData.QuestType.SpecialSide:
        num = 61289009;
        break;
      default:
        num = 61288998;
        break;
    }
    int arrowResID = num;
    InteractionSht interactionSht = unit.InteractionSht;
    float arrowOffset = interactionSht != null ? interactionSht.TrackUIOffset : 0.0f;
    return TrackTargetInfo.CreateQuestTrack(unit, arrowResID, arrowOffset);
  }

  public bool GetIsTracking(int levelID) => this.trackDataList.ContainsKey(levelID);

  public TPSData.QuestType GetTrackQuestType(List<int> questList)
  {
    return questList != null && questList.Count > 0 ? Singleton<ExcelDataLoader>.instance.Get<QuestSht>(questList[0]).QuestType : TPSData.QuestType.Null;
  }

  public bool GetTrackQuestType(int levelID, out TPSData.QuestType questType)
  {
    questType = TPSData.QuestType.Null;
    List<int> questList;
    if (!this.trackDataList.TryGetValue(levelID, out questList))
      return false;
    questType = this.GetTrackQuestType(questList);
    return true;
  }
}
