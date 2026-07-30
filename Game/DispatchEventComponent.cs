// Decompiled with JetBrains decompiler
// Type: DispatchEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class DispatchEventComponent : InteractionComponentBase
{
  [SerializeField]
  private DispatchEventComponent.SendData[] sendDataList;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null || LinqExtensions.IsNullOrEmpty<DispatchEventComponent.SendData>((IList<DispatchEventComponent.SendData>) this.sendDataList))
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
  }

  public override void UnInit(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    GameEventManager.RemoveGameEvent<GameEventDispatchEvent>((BaseUnit) beUnit);
  }

  private void Wait(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    GameEventManager.AddGameEvent<GameEventDispatchEvent>((BaseUnit) beUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DispatchEventComponent.SendData[]>((object) beUnit, "GameEventInteractionDispatchEvent", this.sendDataList);
  }

  public enum GameObjectType
  {
    Find,
    ParentFind,
    ParentParentFind,
    ParentParentParentFind,
  }

  [Serializable]
  public struct SendData
  {
    public DispatchEventComponent.GameObjectType FindType;
    public string receiverObjName;
    public int[] eventID;
    public int condCount;
  }
}
