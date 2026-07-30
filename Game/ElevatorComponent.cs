// Decompiled with JetBrains decompiler
// Type: ElevatorComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class ElevatorComponent : InteractionComponentBase
{
  [SerializeField]
  private float speed = 1f;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null || (double) this.speed <= 0.0)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
  }

  public override void UnInit(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    GameEventManager.RemoveGameEvent<GameEventElevator>((BaseUnit) beUnit);
  }

  private void Wait(BeUnit beUnit)
  {
    GameEventManager.AddGameEvent<GameEventElevator>((BaseUnit) beUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) beUnit, "GameEventElevator", this.speed);
  }
}
