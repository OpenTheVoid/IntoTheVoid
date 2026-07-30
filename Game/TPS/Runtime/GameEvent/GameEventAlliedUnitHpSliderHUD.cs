// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventAlliedUnitHpSliderHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Map;
using TPSData;



#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventAlliedUnitHpSliderHUD : GameEventSliderHUDBase
{
  private AlliedUnit _alliedUnit;
  private float _isFightEndTimer;
  private float oldShieldPer = -1f;
  private float oldHpPer = -1f;
  private bool _isFightEnd;

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._alliedUnit = baseUnit as AlliedUnit;
    if (this._alliedUnit == null)
      return;
    this.RegisterEvent();
  }

  public override void UnInit()
  {
    base.UnInit();
    this._alliedUnit = (AlliedUnit) null;
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<RoomBase>("UIRoomStateEvent", new Action<RoomBase>(this.RoomStateChange));
    if (this._alliedUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>((object) this._alliedUnit, this.GameEventTag, new Action<BuffUnit>(this.UpdateBuffIcon));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RoomBase>("UIRoomStateEvent", new Action<RoomBase>(this.RoomStateChange));
    if (this._alliedUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>((object) this._alliedUnit, this.GameEventTag, new Action<BuffUnit>(this.UpdateBuffIcon));
  }

  protected override int GetResUI() => this._alliedUnit.AlliedLevelSht.HpUIPrefab;

  protected override float GetOriginalScale()
  {
    float hpUiLong = this._alliedUnit.AlliedSht.HpUILong;
    return (double) hpUiLong != 0.0 ? hpUiLong : 1f;
  }

  protected override float GetBarHeight() => this._alliedUnit.AlliedSht.HpUIHigh;

  protected override void LoadBarFinished()
  {
    base.LoadBarFinished();
    if (this._hpBarUI == null || this._alliedUnit == null)
      return;
    this._hpBarUI.UpdateLevel(this._alliedUnit.AlliedLevel);
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) this._alliedUnit);
    if (buffs == null)
      return;
    foreach (KeyValuePair<int, BuffUnit> keyValuePair in buffs)
    {
      if (keyValuePair.Value != null)
        this.UpdateBuffIcon(keyValuePair.Value);
    }
  }

  protected override void OnUpdate(float deltaTime)
  {
    if ((UnityEngine.Object) this._hpBarUI?.BarObject == (UnityEngine.Object) null)
      return;
    if (this._isFightEnd)
    {
      this._isFightEndTimer += deltaTime;
      if ((double) this._isFightEndTimer > 5.0)
        this._alliedUnit.RemoveFlag(AIFlag.BeHit);
    }
    bool flag1 = false;
    bool flag2 = false;
    if (this._isBeHit)
    {
      this._isBeHit = false;
      this._alliedUnit.AddFlag(AIFlag.BeHit);
      DamageProcessInfo lastDamageInfo = this._alliedUnit.LastDamageInfo;
      if (lastDamageInfo != null)
      {
        if ((lastDamageInfo.lossType & LossType.LossTheHp) != LossType.Null)
          flag1 = true;
        if ((lastDamageInfo.lossType & LossType.LossTheShield) != LossType.Null)
          flag2 = true;
      }
    }
    bool isShow = this._alliedUnit.HasFlag(AIFlag.BeHit);
    if (isShow)
    {
      this._hpBarUI.UpdateScale();
      float attrValue1 = this._alliedUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false);
      float attrValue2 = this._alliedUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
      float percent1 = (double) attrValue2 == 0.0 ? 0.0f : attrValue1 / attrValue2;
      this._hpBarUI.SetMaxValue(attrValue2);
      this._hpBarUI.UpdateValue(percent1);
      float attrValue3 = this._alliedUnit.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false);
      float attrValue4 = this._alliedUnit.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false);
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

  private void UpdateBuffIcon(BuffUnit buffUnit)
  {
    if (this._hpBarUI == null || buffUnit == null || this.UpdateDot(buffUnit))
      return;
    this.UpdateBuff(buffUnit);
  }

  private bool UpdateDot(BuffUnit buffUnit)
  {
    for (int index = 0; index < GameConfigUtilities.ELMTBUFF.Length; ++index)
    {
      if (GameConfigUtilities.ELMTBUFF[index] == buffUnit.ExcelID)
      {
        this._hpBarUI.UpdateDotIcon(DamageCalculator.GetElementFlagByIndex(index), buffUnit.buffLayer);
        return true;
      }
    }
    for (int index = 0; index < GameConfigUtilities.AfkTowerELMTBUFF.Length; ++index)
    {
      if (GameConfigUtilities.AfkTowerELMTBUFF[index] == buffUnit.ExcelID)
      {
        this._hpBarUI.UpdateDotIcon(DamageCalculator.GetElementFlagByIndex(index), buffUnit.buffLayer);
        return true;
      }
    }
    return false;
  }

  private void UpdateBuff(BuffUnit buffUnit)
  {
    if (!buffUnit.ShowBuffUI())
      return;
    this._hpBarUI.UpdateBuffIcon(buffUnit);
  }
}
