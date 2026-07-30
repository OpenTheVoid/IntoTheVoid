// Decompiled with JetBrains decompiler
// Type: MoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class MoveComponent : InteractionComponentBase
{
  [SerializeField]
  private float speed = 1f;
  [SerializeField]
  private string startPath;
  [SerializeField]
  private string endPath;
  [SerializeField]
  private MoveComponent.MoveType moveType;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null || (double) this.speed <= 0.0)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
  }

  public override void UnInit(BeUnit beUnit)
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    GameEventManager.RemoveGameEvent<GameEventAutoMove>((BaseUnit) beUnit);
  }

  private void Wait(BeUnit beUnit)
  {
    MoveComponent.InteractionMove interactionMove = new MoveComponent.InteractionMove()
    {
      speed = this.speed,
      startPath = this.startPath,
      endPath = this.endPath,
      moveType = this.moveType
    };
    GameEventManager.AddGameEvent<GameEventAutoMove>((BaseUnit) beUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<MoveComponent.InteractionMove>((object) beUnit, "GameEventAutoMove", interactionMove);
  }

  [Serializable]
  public enum MoveType
  {
    Null,
    Restart,
    Yoyo,
    Incremental,
  }

  public struct InteractionMove
  {
    public float speed;
    public string startPath;
    public string endPath;
    public MoveComponent.MoveType moveType;
  }
}
