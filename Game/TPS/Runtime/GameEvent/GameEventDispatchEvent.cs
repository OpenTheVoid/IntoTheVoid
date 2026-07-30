// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventDispatchEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventDispatchEvent : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private EntityUnit _linkEntity;
  private DispatchEventComponent.SendData[] _sendDataArray;
  private List<EntityUnit> linkEntityUnits;
  private int[] condCount;

  public override string GameEventTag => "GameEventInteractionDispatchEvent";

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
      this.linkEntityUnits = IPool<EntityUnit>.Get();
      Opsive.Shared.Events.EventHandler.RegisterEvent<DispatchEventComponent.SendData[]>((object) this._interactiveUnit, this.GameEventTag, new Action<DispatchEventComponent.SendData[]>(this.InitData));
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
      Opsive.Shared.Events.EventHandler.UnregisterEvent<DispatchEventComponent.SendData[]>((object) this._interactiveUnit, this.GameEventTag, new Action<DispatchEventComponent.SendData[]>(this.InitData));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>((object) this._interactiveUnit, "BeUnitSendEntityUniversalEvent", new Opsive.Shared.Events.Action<int, int, int, int, int, int>(this.EventListenImplement));
    }
    if (this._linkEntity != null)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>((object) this._linkEntity, "SendEntityUniversalEvent", new Opsive.Shared.Events.Action<int, int, int, int, int, int>(this.EventListenImplement));
    }
    IPool<EntityUnit>.Release(this.linkEntityUnits);
    this._sendDataArray = (DispatchEventComponent.SendData[]) null;
    this._interactiveUnit = (InteractiveUnit) null;
    this.condCount = (int[]) null;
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
      LogManager.LogError($"未实现事件 QuestEntityUniversalEvent{eventID}");
    }
    else
    {
      string entityUniversalEvent = Utility.QuestEntityUniversalEventArray[eventID];
      for (int index = 0; index < this._sendDataArray.Length; ++index)
      {
        EntityUnit linkEntityUnit = this.linkEntityUnits[index];
        if (linkEntityUnit != null)
        {
          foreach (int num in this._sendDataArray[index].eventID)
          {
            if (num == eventID)
            {
              ++this.condCount[index];
              if (this.condCount[index] >= this._sendDataArray[index].condCount)
                Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) linkEntityUnit, entityUniversalEvent, arg1, arg2, arg3, arg4, arg5);
            }
          }
        }
      }
    }
  }

  private void InitData(DispatchEventComponent.SendData[] sendDataArray)
  {
    this._sendDataArray = sendDataArray;
    this.condCount = new int[sendDataArray.Length];
    foreach (DispatchEventComponent.SendData sendData in sendDataArray)
      this.linkEntityUnits.Add(this.GetEntityUnit(sendData));
  }

  private EntityUnit GetEntityUnit(DispatchEventComponent.SendData data)
  {
    string receiverObjName = data.receiverObjName;
    Transform transform1;
    switch (data.FindType)
    {
      case DispatchEventComponent.GameObjectType.Find:
        transform1 = ((BeUnit) this.target).beObject.transform.Find(receiverObjName);
        break;
      case DispatchEventComponent.GameObjectType.ParentFind:
        transform1 = ((BeUnit) this.target).beObject.transform.parent.Find(receiverObjName);
        break;
      case DispatchEventComponent.GameObjectType.ParentParentFind:
        transform1 = ((BeUnit) this.target).beObject.transform.parent.parent.Find(receiverObjName);
        break;
      case DispatchEventComponent.GameObjectType.ParentParentParentFind:
        transform1 = ((BeUnit) this.target).beObject.transform.parent.parent.parent.Find(receiverObjName);
        break;
      default:
        transform1 = (Transform) null;
        break;
    }
    Transform transform2 = transform1;
    if ((UnityEngine.Object) transform2 == (UnityEngine.Object) null)
      return (EntityUnit) null;
    InteractiveObject component = transform2.GetComponent<InteractiveObject>();
    return (UnityEngine.Object) component == (UnityEngine.Object) null ? (EntityUnit) null : component.GetLinkEntity();
  }
}
