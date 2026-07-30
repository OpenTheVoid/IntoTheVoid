// Decompiled with JetBrains decompiler
// Type: CityInteractants.NPCStateDataService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants.Dialogue;
using GameFramework;
using Opsive.Shared.Events;
using Protos;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Quest;
using TPSData;

#nullable disable
namespace CityInteractants;

public class NPCStateDataService : Singleton<NPCStateDataService>
{
  public readonly Dictionary<int, NPCStateData> interactionAllMap = new Dictionary<int, NPCStateData>();
  public readonly Dictionary<int, NPCStateData> interactionFixMap = new Dictionary<int, NPCStateData>();
  public readonly Dictionary<int, NPCStateData> interactionRandomMap = new Dictionary<int, NPCStateData>();
  private Dictionary<int, List<int>> _systemBtnShtList;
  private bool _canUnlockSystemBtn;

  public void InteractionStateListResponse(Protos.InteractionStateListResponse resp)
  {
    for (int index = 0; index < resp.InteractionStateList.Count; ++index)
      this.WrapInteractionState(resp.InteractionStateList[index]);
    Opsive.Shared.Events.EventHandler.ExecuteEvent("RefreshAllInteraction");
  }

  public void InteractionStateChangeResponse(InteractionState interactionState)
  {
    this.InteractionStateChangeBefore(interactionState.InteractionID);
    QuestEvent.QuesInteractionStateDispatch(interactionState);
    this.WrapInteractionState(interactionState);
    this.InteractionStateChangeAfter(interactionState.InteractionID);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<InteractionState>("RefreshSingleInteraction", interactionState);
  }

  public void Clear()
  {
    this.interactionFixMap.Clear();
    this.interactionRandomMap.Clear();
    foreach (KeyValuePair<int, NPCStateData> interactionAll in this.interactionAllMap)
      ((IReference) interactionAll.Value).Release();
    this.interactionAllMap.Clear();
    NpcDialogueManager.Clear();
  }

  private void WrapInteractionState(InteractionState interactionState)
  {
    this.RemoveInteractionState(interactionState);
    if (interactionState.StateIDList.Count <= 0)
      return;
    NPCStateData npcStateData = ReferencePool.Acquire<NPCStateData>();
    bool flag1 = false;
    bool flag2 = false;
    for (int index = 0; index < interactionState.StateIDList.Count; ++index)
    {
      int stateId = interactionState.StateIDList[index];
      StateSht stateSht = Singleton<ExcelDataLoader>.GetInstance().Get<StateSht>(stateId);
      if (stateSht != null)
      {
        if (stateSht.AreaIndex >= 0)
        {
          npcStateData.AreaIndex = stateSht.AreaIndex;
          flag1 = true;
        }
        if (stateSht.PoolFlag == 1)
          flag2 = true;
        if (stateSht.Ink.Length != 0 && stateSht.Ink[0] != 0)
          npcStateData.ink.AddRange((IEnumerable<int>) stateSht.Ink);
        npcStateData.linkEntity = stateSht.LinkEntity;
        npcStateData.isActivated = stateSht.IsActivated;
        npcStateData.LinkResID = stateSht.LinkResID;
      }
    }
    npcStateData.StateIDList = interactionState.StateIDList;
    if (flag1)
      this.interactionFixMap[interactionState.InteractionID] = npcStateData;
    else if (flag2)
      this.interactionRandomMap[interactionState.InteractionID] = npcStateData;
    this.interactionAllMap[interactionState.InteractionID] = npcStateData;
    NpcDialogueManager.Refresh(interactionState.InteractionID, npcStateData.ink);
  }

  private void RemoveInteractionState(InteractionState interactionState)
  {
    this.interactionFixMap.Remove(interactionState.InteractionID);
    this.interactionRandomMap.Remove(interactionState.InteractionID);
    NPCStateData reference;
    if (this.interactionAllMap.TryGetValue(interactionState.InteractionID, out reference))
      ((IReference) reference).Release();
    this.interactionAllMap.Remove(interactionState.InteractionID);
    NpcDialogueManager.Clear(interactionState.InteractionID);
  }

  private void InitSystemLock()
  {
    if (this._systemBtnShtList != null)
      return;
    this._systemBtnShtList = new Dictionary<int, List<int>>();
    foreach (SystemBtnSht systemBtnSht in Singleton<ExcelDataLoader>.instance.GetList<SystemBtnSht>())
    {
      int systemUnitId = systemBtnSht.SystemUnitID;
      if (systemUnitId > 0)
      {
        List<int> intList;
        if (!this._systemBtnShtList.TryGetValue(systemUnitId, out intList))
        {
          intList = new List<int>();
          this._systemBtnShtList[systemUnitId] = intList;
        }
        intList.Add(systemBtnSht.ID);
      }
    }
  }

  private void InteractionStateChangeBefore(int levelID)
  {
    this.InitSystemLock();
    this._canUnlockSystemBtn = false;
    if (!this._systemBtnShtList.ContainsKey(levelID) || !LuaCSharpBridgeUtil.GetInteractionLockState(levelID))
      return;
    this._canUnlockSystemBtn = true;
  }

  private void InteractionStateChangeAfter(int levelID)
  {
    List<int> intList;
    if (!this._canUnlockSystemBtn || LuaCSharpBridgeUtil.GetInteractionLockState(levelID) || !this._systemBtnShtList.TryGetValue(levelID, out intList) || intList == null)
      return;
    foreach (int num in intList)
      GlobalEvent.DispatchEvent("SystemBtnUnlock", (object) num);
  }
}
