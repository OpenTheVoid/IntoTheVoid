// Decompiled with JetBrains decompiler
// Type: InteractiveManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class InteractiveManager : 
  BeUnitManager<InteractiveUnit, InteractiveManager>,
  IUnitEnterOrExitRoom
{
  private InteractiveUnit uniqueNpc;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker("InteractiveManagerLateUpdate");
  private ScriptableObjectGroup<int, InteractionAsset> _assetGroup = new ScriptableObjectGroup<int, InteractionAsset>();

  public override void OnEnter()
  {
    base.OnEnter();
    Opsive.Shared.Events.EventHandler.RegisterEvent<RoomBase, bool>("BackOrExitRoom", new Action<RoomBase, bool>(this.SetBeUnitRoomState));
  }

  protected override void OnExit()
  {
    this._assetGroup?.Unload();
    base.OnExit();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RoomBase, bool>("BackOrExitRoom", new Action<RoomBase, bool>(this.SetBeUnitRoomState));
  }

  public InteractiveUnit Create(
    int levelID,
    Vector3 bornPos,
    Quaternion rot,
    object userdata = null,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null,
    bool visible = true)
  {
    if (levelID == 0)
      return (InteractiveUnit) null;
    InteractionLevelSht interactionLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<InteractionLevelSht>(levelID);
    if (interactionLevelSht == null)
    {
      LogManager.LogError($"[InteractionLevelSht] 找不到id : [{levelID}]");
      return (InteractiveUnit) null;
    }
    int interactionId = interactionLevelSht.InteractionID;
    if (Singleton<ExcelDataLoader>.GetInstance().Get<InteractionSht>(interactionId) == null)
      return (InteractiveUnit) null;
    InteractiveUnit beUnit = this.Create<InteractiveUnit>(interactionId);
    beUnit.Userdata = userdata;
    beUnit.OriginalCreator = userdata is BeUnit beUnit1 ? beUnit1 : (BeUnit) null;
    beUnit.LevelID = levelID;
    beUnit.BornPos = bornPos;
    beUnit.BornQuaternion = rot;
    beUnit.RoomBase = Singleton<MapManager>.instance.activeRoom;
    beUnit.SuccessCallBack = (TPS.RunTime.CreateBeObjectSuccessCallback) (beObject =>
    {
      TPS.RunTime.CreateBeObjectSuccessCallback objectSuccessCallback = callBack;
      if (objectSuccessCallback != null)
        objectSuccessCallback(beObject);
      beUnit.SetBeUnitRoomState(Singleton<MapManager>.instance.activeRoom, visible);
    });
    EntityExtension.ShowInteractiveUnit(interactionId, beUnit);
    return beUnit;
  }

  public InteractiveUnit GetUnitByLevelID(int levelID, bool reverse = false)
  {
    return !reverse ? this.AllUnit.FirstOrDefault<InteractiveUnit>((Func<InteractiveUnit, bool>) (t => t.isReadyInit && !t.IsDead && t.LevelID == levelID)) : this.AllUnit.LastOrDefault<InteractiveUnit>((Func<InteractiveUnit, bool>) (t => t.isReadyInit && !t.IsDead && t.LevelID == levelID));
  }

  public InteractiveUnit GetUnitByLevelID(int levelID, BeUnitQueryFilter filter)
  {
    if (filter.Reverse)
    {
      for (int index = this.AllUnit.Count - 1; index >= 0; --index)
      {
        InteractiveUnit unit = this.AllUnit[index];
        if (unit.LevelID == levelID && filter.Matches((BeUnit) unit))
          return unit;
      }
    }
    else
    {
      foreach (InteractiveUnit unit in this.AllUnit)
      {
        if (unit.LevelID == levelID && filter.Matches((BeUnit) unit))
          return unit;
      }
    }
    return (InteractiveUnit) null;
  }

  public InteractiveUnit Register(
    int levelID,
    InteractiveObject beObject,
    object userdata = null,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null)
  {
    if (levelID == 0)
      return (InteractiveUnit) null;
    InteractionLevelSht interactionLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<InteractionLevelSht>(levelID);
    if (interactionLevelSht == null)
    {
      LogManager.LogError($"[InteractionLevelSht] 找不到id : [{levelID}]");
      return (InteractiveUnit) null;
    }
    if (Singleton<ExcelDataLoader>.GetInstance().Get<InteractionSht>(interactionLevelSht.InteractionID) == null)
      return (InteractiveUnit) null;
    InteractiveUnit userData = this.Create<InteractiveUnit>(interactionLevelSht.InteractionID);
    userData.Userdata = userdata;
    userData.SuccessCallBack = callBack;
    userData.LevelID = levelID;
    userData.BornPos = beObject.transform.position;
    userData.BornQuaternion = beObject.transform.rotation;
    beObject.Register((object) userData);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit>("RegisterUnitToHatredMgr", (BeUnit) userData);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<InteractiveObject>("RegisterInteractionObj", beObject);
    return userData;
  }

  protected override void LateUpdate(float timer)
  {
    using (InteractiveManager.s_PreparePerfMarker.Auto())
    {
      this.Clean<InteractiveUnit, InteractiveManager>();
      base.LateUpdate(timer);
      this._assetGroup?.Update();
    }
  }

  public void SetBeUnitRoomState(RoomBase room, bool visible)
  {
    if (room == null || this.AllUnit == null || LinqExtensions.IsNullOrEmpty<InteractiveUnit>((IList<InteractiveUnit>) this.AllUnit))
      return;
    foreach (InteractiveUnit interactiveUnit in this.AllUnit)
    {
      if (interactiveUnit != null && !interactiveUnit.Invalid())
        interactiveUnit.SetBeUnitRoomState(room, visible);
    }
  }

  public void PauseVoice()
  {
    foreach (InteractiveUnit interactiveUnit in this.AllUnit)
    {
      if ((bool) (UnityEngine.Object) interactiveUnit.beObject && (bool) (UnityEngine.Object) interactiveUnit.beObject.gameObject)
        Singleton<AudioManager>.instance.PlayVoice("Pause_interactable", interactiveUnit.beObject.gameObject);
    }
  }

  public void ResumeVoice()
  {
    foreach (InteractiveUnit interactiveUnit in this.AllUnit)
    {
      if ((bool) (UnityEngine.Object) interactiveUnit.beObject && (bool) (UnityEngine.Object) interactiveUnit.beObject.gameObject)
        Singleton<AudioManager>.instance.PlayVoice("Resume_interactable", interactiveUnit.beObject.gameObject);
    }
  }

  public void StopVoice()
  {
    foreach (InteractiveUnit interactiveUnit in this.AllUnit)
    {
      if ((bool) (UnityEngine.Object) interactiveUnit.beObject && (bool) (UnityEngine.Object) interactiveUnit.beObject.gameObject)
        Singleton<AudioManager>.instance.PlayVoice("Stop_interactable", interactiveUnit.beObject.gameObject, fromStop: true);
    }
  }

  public InteractiveUnit GetUniqueNpc()
  {
    if (this.uniqueNpc != null && (bool) (UnityEngine.Object) this.uniqueNpc.beObject)
      return this.uniqueNpc;
    foreach (InteractiveUnit interactiveUnit in this.AllUnit)
    {
      if (interactiveUnit != null)
      {
        InteractionSht interactionSht = interactiveUnit.InteractionSht;
        if (interactionSht != null && interactionSht.InteractorType == InteractorType.WangCai && (bool) (UnityEngine.Object) interactiveUnit.beObject)
        {
          this.uniqueNpc = interactiveUnit;
          break;
        }
      }
    }
    return this.uniqueNpc;
  }

  public bool GetBeUnitListByLevelID(List<BeUnit> list, int levelID, BeUnitQueryFilter filter)
  {
    bool unitListByLevelId = false;
    foreach (InteractiveUnit unit in this.AllUnit)
    {
      if (unit.LevelID == levelID && filter.Matches((BeUnit) unit))
      {
        list.Add((BeUnit) unit);
        unitListByLevelId = true;
      }
    }
    return unitListByLevelId;
  }

  public bool GetBeUnitListByLevelID(List<BeUnit> beUnits, int levelID, bool ignoreDead = true)
  {
    return this.GetBeUnitListByLevelID(beUnits, levelID, new BeUnitQueryFilter()
    {
      IgnoreDead = ignoreDead
    });
  }

  public InteractionAsset GetData(int id) => this._assetGroup?.GetData(id);

  public void AddData(int id, InteractionAsset data) => this._assetGroup?.AddData(id, data);
}
