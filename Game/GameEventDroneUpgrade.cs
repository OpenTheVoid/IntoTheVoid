// Decompiled with JetBrains decompiler
// Type: GameEventDroneUpgrade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
public class GameEventDroneUpgrade : IGameEvent
{
  private AlliedUnit _allied;
  private int _exp;
  private int _level;
  private RoomBase _curRoomBase;

  public override bool AllowMultiple => false;

  public override string GameEventTag => nameof (GameEventDroneUpgrade);

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._allied = baseUnit as AlliedUnit;
    this._exp = 0;
    this._level = 0;
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>(nameof (GameEventDroneUpgrade), new Action<int>(this.DroneUpgrade));
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>(nameof (GameEventDroneUpgrade), new Action<int>(this.DroneUpgrade));
  }

  private void DroneUpgrade(int exp)
  {
    this._exp += exp;
    while (this._level < this.GetMaxLevel() && this._exp >= this.GetExpLimit())
    {
      this._exp -= this.GetExpLimit();
      ++this._level;
      this.Upgrade();
    }
    int level = this._level;
    this.GetMaxLevel();
  }

  private int GetExpLimit() => GameConfigUtilities.DroneCardLevel[this._level];

  private int GetMaxLevel() => GameConfigUtilities.DroneCardLevel.Length;

  private void Upgrade() => GlobalEvent.DispatchEvent("DroneGetCardEvent", (object) 1);
}
