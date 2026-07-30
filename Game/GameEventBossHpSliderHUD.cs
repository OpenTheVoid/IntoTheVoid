// Decompiled with JetBrains decompiler
// Type: GameEventBossHpSliderHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.GameEvent;

#nullable disable
public class GameEventBossHpSliderHUD : IGameEvent
{
  private EnemyUnit _enemyUnit;

  public override string GameEventTag => nameof (GameEventBossHpSliderHUD);

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._enemyUnit = baseUnit as EnemyUnit;
    if (this._enemyUnit == null)
      return;
    this._enemyUnit.DispatchInitialLuaEvent(LuaCSharpBridgeUtil.ResetBattleUtilData((BeUnit) this._enemyUnit));
    this.RegisterEvent();
  }

  public override void UnInit()
  {
    LuaCSharpBridgeUtil.RemoveUtil(LuaBattleTargetEnum.Boss, LuaCSharpBridgeUtil.ResetBattleUtilData((BeUnit) this._enemyUnit));
    this.UnregisterEvent();
    this._enemyUnit = (EnemyUnit) null;
  }

  private void RegisterEvent()
  {
    if (this._enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "BeUnitBeAim", new Action(this.OnBeUnitBeAim));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "OnFalterEnd", new Action(this.OnFalterEnd));
  }

  private void UnregisterEvent()
  {
    if (this._enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._enemyUnit, "BeUnitBeAim", new Action(this.OnBeUnitBeAim));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._enemyUnit, "OnFalterEnd", new Action(this.OnFalterEnd));
  }

  private void OnBeUnitBeAim()
  {
    if (this._enemyUnit.HasState(StateFlag.HideHpBar))
      return;
    GlobalEvent.DispatchEvent("BeUnitBeAim", (object) this._enemyUnit);
  }

  private void OnFalterEnd()
  {
    GlobalEvent.DispatchEvent(nameof (OnFalterEnd), (object) LuaCSharpBridgeUtil.ResetBattleUtilData((BeUnit) this._enemyUnit));
  }
}
