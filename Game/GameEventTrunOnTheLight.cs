// Decompiled with JetBrains decompiler
// Type: GameEventTrunOnTheLight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.GameEvent;

#nullable disable
public class GameEventTrunOnTheLight : IGameEvent
{
  public override string GameEventTag => "GameEventTurnOnTheLight";

  public override bool AllowMultiple => false;

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("EnterRoom", new Action<int>(this.EventListenImplement));
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("EnterRoom", new Action<int>(this.EventListenImplement));
  }

  private void EventListenImplement(int uid)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("UIRoomTurnOffTheLights", uid);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("UIRoomTurnOnTheLight", uid);
  }
}
