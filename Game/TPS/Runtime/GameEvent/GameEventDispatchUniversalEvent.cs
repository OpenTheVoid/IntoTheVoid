// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventDispatchUniversalEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventDispatchUniversalEvent : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private EntityUnit _linkEntity;
  private DispatchUniversalEventComponent.SendData[] _sendDataArray;

  public override string GameEventTag => "GameEventInteractionDispatchUniversalEvent";

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return;
    this._linkEntity = this._interactiveUnit.beObject.GetLinkEntity();
    if (this._linkEntity == null)
    {
      LogManager.LogError(this._interactiveUnit.beObject.name + "没有关联实体");
    }
    else
    {
      Opsive.Shared.Events.EventHandler.RegisterEvent<DispatchUniversalEventComponent.SendData[]>((object) this._interactiveUnit, this.GameEventTag, new Action<DispatchUniversalEventComponent.SendData[]>(this.InitData));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int, int>((object) this._interactiveUnit, "BeUnitSendEntityUniversalEvent", new Opsive.Shared.Events.Action<int, int, int, int, int, int>(this.EventListenImplement));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int, int>((object) this._linkEntity, "SendEntityUniversalEvent", new Opsive.Shared.Events.Action<int, int, int, int, int, int>(this.EventListenImplement));
    }
  }

  public override void UnInit()
  {
    if (this._interactiveUnit != null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<DispatchUniversalEventComponent.SendData[]>((object) this._interactiveUnit, this.GameEventTag, new Action<DispatchUniversalEventComponent.SendData[]>(this.InitData));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>((object) this._interactiveUnit, "BeUnitSendEntityUniversalEvent", new Opsive.Shared.Events.Action<int, int, int, int, int, int>(this.EventListenImplement));
    }
    if (this._linkEntity != null)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>((object) this._linkEntity, "SendEntityUniversalEvent", new Opsive.Shared.Events.Action<int, int, int, int, int, int>(this.EventListenImplement));
    }
    this._sendDataArray = (DispatchUniversalEventComponent.SendData[]) null;
    this._interactiveUnit = (InteractiveUnit) null;
  }

  private void EventListenImplement(
    int eventID,
    int arg1,
    int arg2,
    int arg3,
    int arg4,
    int arg5)
  {
    if (eventID >= Utility.QuestEntityUniversalEventArray.Length || eventID <= 0)
    {
      LogManager.LogError($"未实现派发事件类型QuestEntityUniversalEvent{eventID}");
    }
    else
    {
      string entityUniversalEvent = Utility.QuestEntityUniversalEventArray[eventID];
      foreach (DispatchUniversalEventComponent.SendData sendData in this._sendDataArray)
      {
        if (sendData.eventID == eventID)
        {
          List<EntityUnit> unitListByExcelId = Singleton<EntityManager>.GetInstance().GetUnitListByExcelID(sendData.entityID);
          if (unitListByExcelId != null)
          {
            foreach (EntityUnit entityUnit in unitListByExcelId)
            {
              if (entityUnit != null)
                Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) entityUnit, entityUniversalEvent, arg1, arg2, arg3, arg4, arg5);
            }
          }
        }
      }
    }
  }

  private void InitData(
    DispatchUniversalEventComponent.SendData[] sendData)
  {
    this._sendDataArray = sendData;
  }
}
