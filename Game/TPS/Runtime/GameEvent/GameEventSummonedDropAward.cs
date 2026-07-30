// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventSummonedDropAward
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.Battle;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventSummonedDropAward : IGameEvent
{
  private SummonedUnit _summonedUnit;

  public override string GameEventTag => nameof (GameEventSummonedDropAward);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._summonedUnit = baseUnit as SummonedUnit;
    if (this._summonedUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._summonedUnit, "OnDeath", new Action(this.EventListenImplement));
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._summonedUnit, "OnDeath", new Action(this.EventListenImplement));
  }

  private void EventListenImplement() => this.CreateDrop();

  private void CreateDrop()
  {
    if (this._summonedUnit == null)
      return;
    if (this._summonedUnit.SummonedSht == null)
      LogManager.LogError($"SummonedSht == null id = {this._summonedUnit.UID}");
    else
      this.CommonDrop(this._summonedUnit.SummonedSht);
  }

  private void CommonDrop(SummonedSht summonedSht)
  {
    int summonedCommonDrop = summonedSht.GetSummonedCommonDrop();
    Vector3 pos = this._summonedUnit.beObject.GetPointPos(TPSData.PointType.chest).AstarPosFixed(this._summonedUnit.HasFlag(AIFlag.CanFly));
    for (int index = 0; index < summonedCommonDrop; ++index)
      Singleton<EntityManager>.GetInstance().CreateEntityAsync(22230206, pos, Quaternion.identity, (BeObject) this._summonedUnit.beObject);
  }
}
