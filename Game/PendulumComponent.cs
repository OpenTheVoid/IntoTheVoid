// Decompiled with JetBrains decompiler
// Type: PendulumComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class PendulumComponent : InteractionComponentBase
{
  public float rotationSpeed = 45f;
  public Vector3 rotationAxis = Vector3.up;
  public bool rotatingSelf;
  public string rotatingObjectName;
  public bool limitedRotation;
  public float minAngle;
  public float maxAngle = 90f;
  private GameEventPendulum _GameEventPendulum;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    this._GameEventPendulum = new GameEventPendulum();
    this._GameEventPendulum.InitData(new GameEventPendulum.PendulumData()
    {
      RotationSpeed = this.rotationSpeed,
      RotationAxis = this.rotationAxis,
      LimitedRotation = this.limitedRotation,
      MinAngle = this.minAngle,
      MaxAngle = this.maxAngle,
      RotatingSelf = this.rotatingSelf,
      RotatingObjectName = this.rotatingObjectName
    });
    GameEventManager.AddGameEvent((BaseUnit) beUnit, (IGameEvent) this._GameEventPendulum);
    this.StartPendulum(beUnit);
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) beUnit, "GameEventStartPendulum", new Action<BeUnit>(this.StartPendulum));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) beUnit, "GameEventStopPendulum", new Action<BeUnit>(this.StopPendulum));
  }

  public override void UnInit(BeUnit beUnit)
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) beUnit, "GameEventStartPendulum", new Action<BeUnit>(this.StartPendulum));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) beUnit, "GameEventStopPendulum", new Action<BeUnit>(this.StopPendulum));
    GameEventManager.RemoveGameEvent((BaseUnit) beUnit, (IGameEvent) this._GameEventPendulum);
  }

  private void StartPendulum(BeUnit beUnit)
  {
    this._GameEventPendulum.SetState(GameEventPendulum.State.Playing);
  }

  private void StopPendulum(BeUnit beUnit)
  {
    this._GameEventPendulum.SetState(GameEventPendulum.State.Stop);
  }
}
