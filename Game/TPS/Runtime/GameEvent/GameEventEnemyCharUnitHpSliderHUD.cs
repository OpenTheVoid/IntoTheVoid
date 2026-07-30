// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventEnemyCharUnitHpSliderHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventEnemyCharUnitHpSliderHUD : GameEventSliderHUDBase
{
  private EnemyUnit _enemyUnit;
  private float _isFightEndTimer;
  private bool _isFightEnd;

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._enemyUnit = baseUnit as EnemyUnit;
    if (this._enemyUnit == null)
      return;
    this.RegisterEvent();
  }

  public override void UnInit()
  {
    base.UnInit();
    this._enemyUnit = (EnemyUnit) null;
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<RoomBase>("UIRoomStateEvent", new Action<RoomBase>(this.RoomStateChange));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RoomBase>("UIRoomStateEvent", new Action<RoomBase>(this.RoomStateChange));
  }

  protected override int GetResUI() => this._enemyUnit.EnemyLevelSht.HPUI;

  protected override float GetOriginalScale()
  {
    float hpUiLong = this._enemyUnit.EnemySht.HpUILong;
    return (double) hpUiLong != 0.0 ? hpUiLong : 1f;
  }

  protected override float GetBarHeight() => this._enemyUnit.EnemySht.HpUIHigh;

  protected override void OnUpdate(float deltaTime)
  {
    if ((UnityEngine.Object) this._hpBarUI?.BarObject == (UnityEngine.Object) null)
      return;
    if (this._isFightEnd)
    {
      this._isFightEndTimer += deltaTime;
      if ((double) this._isFightEndTimer > 5.0)
        this._enemyUnit.RemoveFlag(AIFlag.BeHit);
    }
    bool flag1 = false;
    bool flag2 = false;
    if (this._isBeHit)
    {
      this._isBeHit = false;
      this._enemyUnit.AddFlag(AIFlag.BeHit);
      DamageProcessInfo lastDamageInfo = this._enemyUnit.LastDamageInfo;
      if (lastDamageInfo != null)
      {
        if ((lastDamageInfo.lossType & LossType.LossTheHp) != LossType.Null)
          flag1 = true;
        if ((lastDamageInfo.lossType & LossType.LossTheShield) != LossType.Null)
          flag2 = true;
      }
    }
    bool isShow = this._enemyUnit.HasFlag(AIFlag.BeHit);
    if (isShow)
    {
      this._hpBarUI.UpdateScale();
      float attrValue1 = this._enemyUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false);
      float attrValue2 = this._enemyUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
      float percent1 = (double) attrValue2 == 0.0 ? 0.0f : attrValue1 / attrValue2;
      this._hpBarUI.SetMaxValue(attrValue2);
      this._hpBarUI.UpdateValue(percent1);
      float attrValue3 = this._enemyUnit.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false);
      float attrValue4 = this._enemyUnit.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false);
      float percent2 = (double) attrValue4 == 0.0 ? 0.0f : attrValue3 / attrValue4;
      this._hpBarUI.SetShieldMaxValue(attrValue4);
      this._hpBarUI.UpdateShieldValue(percent2);
      if (flag1)
        this._hpBarUI.SetHpShinePoint(percent1);
      if (flag2)
        this._hpBarUI.SetShieldShinePoint(percent2);
    }
    this.ShowHideHpBar(isShow);
  }

  protected override void BeHit(DamageProcessInfo damageProcessInfo)
  {
    base.BeHit(damageProcessInfo);
    this._isFightEnd = false;
    this.LoadBar();
  }

  private void RoomStateChange(RoomBase room)
  {
    if ((room.curRoomState & RoomState.Peace) == RoomState.Null)
      return;
    this._isFightEnd = true;
    this._isFightEndTimer = 0.0f;
  }
}
