// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NPCEventData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.Spawner;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class NPCEventData : INpcData
{
  private readonly string npcGroupAreaName = "NPCMove";
  private readonly Dictionary<int, NPCEventData.SingleCacheData> npcDict;
  private bool isInit;
  private bool roomIsActive;

  public SpawnerRootGroup npcRootGroup { get; private set; }

  public NPCEventData() => this.npcDict = new Dictionary<int, NPCEventData.SingleCacheData>();

  public void Init(AreaCtrl areaCtrl)
  {
    if (this.isInit)
    {
      LogManager.LogError("NpcEventData 重入");
    }
    else
    {
      this.isInit = true;
      this.roomIsActive = true;
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("NpcMove", (ReceiveNpcMoveEvent));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("NpcFollow", (ReceiveNpcFollowEvent));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("NpcStopFollow", (ReceiveStopNpcFollowEvent));
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("NpcTalk", new Action<int, int>(this.ReceiveNpcTalkEvent));
      if (!(bool) (UnityEngine.Object) areaCtrl)
        return;
      this.npcRootGroup = areaCtrl.GetSpawnerGroupByName(this.npcGroupAreaName) as SpawnerRootGroup;
      if (!(bool) (UnityEngine.Object) this.npcRootGroup)
        return;
      this.npcRootGroup.spawnSelectionMode = SpawnMode.AtIndex;
    }
  }

  public void CharacterBackOrExitRoom(bool isEnter) => this.roomIsActive = isEnter;

  private void ReceiveNpcMoveEvent(int val1, int val2, int val3, int val4, int val5)
  {
    if (!this.roomIsActive)
      return;
    if ((UnityEngine.Object) this.npcRootGroup == (UnityEngine.Object) null)
    {
      Debug.LogError((object) $"@正康 没有找到NPCMoveGroup level={Singleton<LevelManager>.instance.levelID}");
    }
    else
    {
      this.npcRootGroup.spawnSelectionIndex = val2 - 1;
      UltimateSpawner.Spawning.Spawner selectiveSpawner = this.npcRootGroup.FindNextSelectiveSpawner((SpawnableItemRef) null);
      if (!(bool) (UnityEngine.Object) selectiveSpawner)
      {
        Debug.LogError((object) $"@正康 NPCMove Dont Exit Index={val2} 的Spawner");
      }
      else
      {
        Vector3 targetPos = selectiveSpawner.GetLocation().SpawnPosition.AstarPosFixed(false);
        this.RegisterNpcMoveData(val1, targetPos);
        this.RmvNpcEvent(val1, NPCEventType.NpcFollow);
      }
    }
  }

  private void ReceiveNpcFollowEvent(int val1, int val2, int val3, int val4, int val5)
  {
    if (!this.roomIsActive)
      return;
    this.RegisterNpcFollowEvent(val1);
    this.RmvNpcEvent(val1, NPCEventType.NpcMove);
  }

  private void ReceiveStopNpcFollowEvent(int val1, int val2, int val3, int val4, int val5)
  {
    if (!this.roomIsActive)
      return;
    this.RegisterNpcStopFollowEvent(val1);
  }

  private void ReceiveNpcTalkEvent(int val1, int val2)
  {
    if (!this.roomIsActive)
      return;
    if (val2 == 0)
      this.RmvNpcEvent(val1, NPCEventType.NpcTalk);
    else
      this.GetCacheOrNewData(val1).AddNpcEvent(NPCEventType.NpcTalk);
  }

  public void RegisterNpcMoveData(int npcID, Vector3 targetPos)
  {
    NPCEventData.SingleCacheData cacheOrNewData = this.GetCacheOrNewData(npcID);
    cacheOrNewData.npcMoveTargetPos = targetPos;
    cacheOrNewData.AddNpcEvent(NPCEventType.NpcMove);
  }

  public void RegisterNpcFollowEvent(int npcID)
  {
    this.GetCacheOrNewData(npcID).AddNpcEvent(NPCEventType.NpcFollow);
  }

  public void RegisterNpcStopFollowEvent(int npcID)
  {
    this.GetCacheOrNewData(npcID).AddNpcEvent(NPCEventType.NpcStopFollow);
  }

  public bool HasNpcEvent(int npcID, NPCEventType eventType)
  {
    NPCEventData.SingleCacheData singleCacheData;
    return this.npcDict.TryGetValue(npcID, out singleCacheData) && singleCacheData.HasNpcEvent(eventType);
  }

  public void SetNpcState(int npcID, NPCStateType stateType)
  {
    NPCEventData.SingleCacheData singleCacheData;
    if (!this.npcDict.TryGetValue(npcID, out singleCacheData))
      return;
    singleCacheData.SetNpcStateType(stateType);
  }

  public bool HasNpcState(int npcID, NPCStateType stateType)
  {
    NPCEventData.SingleCacheData singleCacheData;
    return this.npcDict.TryGetValue(npcID, out singleCacheData) && singleCacheData.HasNpcState(stateType);
  }

  public void RmvNpcEvent(int npcID, NPCEventType eventType)
  {
    NPCEventData.SingleCacheData singleCacheData;
    if (!this.npcDict.TryGetValue(npcID, out singleCacheData))
      return;
    singleCacheData.RmvNpcEvent(eventType);
  }

  public bool GetNpcMoveTargetPos(int npcID, out Vector3 vec)
  {
    vec = Vector3.zero;
    NPCEventData.SingleCacheData singleCacheData;
    if (!this.npcDict.TryGetValue(npcID, out singleCacheData))
      return false;
    vec = singleCacheData.npcMoveTargetPos;
    return true;
  }

  private NPCEventData.SingleCacheData GetCacheOrNewData(int npcID)
  {
    NPCEventData.SingleCacheData cacheOrNewData1;
    if (this.npcDict.TryGetValue(npcID, out cacheOrNewData1))
      return cacheOrNewData1;
    NPCEventData.SingleCacheData cacheOrNewData2 = new NPCEventData.SingleCacheData();
    this.npcDict[npcID] = cacheOrNewData2;
    return cacheOrNewData2;
  }

  public void Dispose()
  {
    this.isInit = false;
    this.npcDict?.Clear();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("NpcTalk", new Action<int, int>(this.ReceiveNpcTalkEvent));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("NpcMove", (ReceiveNpcMoveEvent));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("NpcFollow", (ReceiveNpcFollowEvent));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("NpcStopFollow", (ReceiveStopNpcFollowEvent));
  }

  private class SingleCacheData
  {
    private NPCEventType npcEventType;
    private NPCStateType npcStateType;

    public Vector3 npcMoveTargetPos { get; set; }

    public void AddNpcEvent(NPCEventType eventType)
    {
      this.RmvNpcEvent(NPCEventType.FollowEven);
      this.npcEventType |= eventType;
    }

    public void RmvNpcEvent(NPCEventType eventType) => this.npcEventType &= ~eventType;

    public bool HasNpcEvent(NPCEventType eventType) => (this.npcEventType & eventType) != 0;

    public void SetNpcStateType(NPCStateType stateType) => this.npcStateType = stateType;

    public bool HasNpcState(NPCStateType stateType) => this.npcStateType == stateType;
  }
}
