// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventEnemyUnitHpSliderHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventEnemyUnitHpSliderHUD : GameEventSliderHUDBase
{
  private EnemyUnit _enemyUnit;

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._enemyUnit = baseUnit as EnemyUnit;
    if ((UnityEngine.Object) this._enemyUnit?.beObject == (UnityEngine.Object) null)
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
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "BeUnitBeAim", new Action(this.BeAim));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>((object) this._enemyUnit, this.GameEventTag, new Action<BuffUnit>(this.UpdateBuffIcon));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this._enemyUnit, "OnChangeMaterialType", new Action<int>(this.OnChangeMaterialType));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    if (this._enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._enemyUnit, "BeUnitBeAim", new Action(this.BeAim));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>((object) this._enemyUnit, this.GameEventTag, new Action<BuffUnit>(this.UpdateBuffIcon));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this._enemyUnit, "OnChangeMaterialType", new Action<int>(this.OnChangeMaterialType));
  }

  protected override int GetResUI()
  {
    if (this._enemyUnit.HasTag(BuffTag.BehindTag))
      return 61270075;
    return !this._enemyUnit.HasFlag(AIFlag.Elite) ? 61270051 : 61270050;
  }

  protected override float GetOriginalScale()
  {
    float hpUiLong = this._enemyUnit.EnemySht.HpUILong;
    return (double) hpUiLong != 0.0 ? hpUiLong : 1f;
  }

  protected override float GetBarHeight() => this._enemyUnit.EnemySht.HpUIHigh;

  protected override void LoadBarFinished()
  {
    base.LoadBarFinished();
    if (this._hpBarUI == null || this._enemyUnit == null)
      return;
    this._hpBarUI.UpdateLevel(this._enemyUnit.EmyLv);
    this.UpdateHpMaterialType();
    this.UpdateShieldMaterialType();
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) this._enemyUnit);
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
    bool flag1 = false;
    bool flag2 = false;
    if (this._isBeHit)
    {
      this._isBeHit = false;
      DamageProcessInfo lastDamageInfo = this._enemyUnit.LastDamageInfo;
      if (lastDamageInfo != null)
      {
        if ((lastDamageInfo.lossType & LossType.LossTheHp) != LossType.Null)
          flag1 = true;
        if ((lastDamageInfo.lossType & LossType.LossTheShield) != LossType.Null)
          flag2 = true;
      }
    }
    bool isShow = Singleton<BarDataManager>.instance.IsBeAim((BeUnit) this._enemyUnit) && !this._enemyUnit.HasState(StateFlag.HideHpBar);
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

  private void BeAim() => this.LoadBar();

  private void UpdateBuffIcon(BuffUnit buffUnit)
  {
    if (this._hpBarUI == null || buffUnit == null || this.UpdateDot(buffUnit) || this.UpdateLeft(buffUnit))
      return;
    this.UpdateBuff(buffUnit);
    this.ChangeColor(buffUnit);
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

  private bool UpdateLeft(BuffUnit buffUnit)
  {
    if (!((IEnumerable<BuffTag>) buffUnit.BuffTag).Contains<BuffTag>(BuffTag.FrontTag))
      return false;
    this._hpBarUI.UpdateLeft(buffUnit);
    return true;
  }

  private void UpdateBuff(BuffUnit buffUnit)
  {
    if (!buffUnit.ShowBuffUI())
      return;
    this._hpBarUI.UpdateBuffIcon(buffUnit);
  }

  private void ChangeColor(BuffUnit buffUnit)
  {
    if (!this._enemyUnit.HasTag(BuffTag.BehindTag))
      return;
    this._hpBarUI.ChangeFrameColor(buffUnit);
  }

  private void OnChangeMaterialType(int index)
  {
    if (index == 1)
    {
      this.UpdateHpMaterialType();
    }
    else
    {
      if (index != 2)
        return;
      this.UpdateShieldMaterialType();
    }
  }

  private void UpdateHpMaterialType()
  {
    Color hpColor;
    if (this._hpBarUI == null || !GameConfigUtilities.EnemyHPUIColor.TryGetValue(this._enemyUnit.HpMaterial, out hpColor))
      return;
    this._hpBarUI.SetHpColor(hpColor);
  }

  private void UpdateShieldMaterialType()
  {
    Color color;
    if (this._hpBarUI == null || !GameConfigUtilities.EnemySHDUIColor.TryGetValue(this._enemyUnit.ShdMaterial, out color))
      return;
    this._hpBarUI.SetShieldColor(color);
  }
}
