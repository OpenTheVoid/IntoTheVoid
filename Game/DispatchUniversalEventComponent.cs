// Decompiled with JetBrains decompiler
// Type: DispatchUniversalEventComponent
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
public class DispatchUniversalEventComponent : InteractionComponentBase
{
  [SerializeField]
  private DispatchUniversalEventComponent.SendData[] sendDatas;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null || LinqExtensions.IsNullOrEmpty<DispatchUniversalEventComponent.SendData>((IList<DispatchUniversalEventComponent.SendData>) this.sendDatas))
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
  }

  public override void UnInit(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    GameEventManager.RemoveGameEvent<GameEventDispatchUniversalEvent>((BaseUnit) beUnit);
  }

  private void Wait(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    GameEventManager.AddGameEvent<GameEventDispatchUniversalEvent>((BaseUnit) beUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DispatchUniversalEventComponent.SendData[]>((object) beUnit, "GameEventInteractionDispatchUniversalEvent", this.sendDatas);
  }

  [Serializable]
  public struct SendData
  {
    public int entityID;
    public int eventID;
  }
}
