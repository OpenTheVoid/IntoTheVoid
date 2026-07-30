// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventSummonedHpSliderHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventSummonedHpSliderHUD : GameEventSliderHUDBase
{
  private SummonedUnit _SummonedUnit;

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._SummonedUnit = baseUnit as SummonedUnit;
    if (this._SummonedUnit == null)
      return;
    this.RegisterEvent();
  }

  public override void UnInit()
  {
    base.UnInit();
    this._SummonedUnit = (SummonedUnit) null;
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._SummonedUnit, "BeUnitBeAim", new Action(this.BeAim));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    if (this._SummonedUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._SummonedUnit, "BeUnitBeAim", new Action(this.BeAim));
  }

  protected override int GetResUI()
  {
    return !this._SummonedUnit.SummonedSht.AttachType ? 61270052 : 61271316;
  }

  protected override float GetBarHeight() => this._SummonedUnit.SummonedSht.HpUIHigh;

  protected override void OnUpdate(float deltaTime)
  {
    if ((UnityEngine.Object) this._hpBarUI?.BarObject == (UnityEngine.Object) null)
      return;
    bool flag = false;
    if (this._isBeHit)
    {
      this._isBeHit = false;
      DamageProcessInfo lastDamageInfo = this._SummonedUnit.LastDamageInfo;
      if (lastDamageInfo != null && (lastDamageInfo.lossType & LossType.LossTheHp) != LossType.Null)
        flag = true;
    }
    bool isShow = Singleton<BarDataManager>.instance.IsBeAim((BeUnit) this._SummonedUnit) && !this._SummonedUnit.HasState(StateFlag.HideHpBar);
    if (isShow)
    {
      this._hpBarUI.UpdateScale();
      float attrValue1 = this._SummonedUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false);
      float attrValue2 = this._SummonedUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
      float percent = (double) attrValue2 == 0.0 ? 0.0f : attrValue1 / attrValue2;
      if (this._SummonedUnit.SummonedSht.AttachType)
        this._hpBarUI.SetHpText(Mathf.Floor(attrValue1).ToString() ?? "");
      else
        this._hpBarUI.SetHpText(Mathf.Floor(percent * 100f).ToString() + "%");
      this._hpBarUI.SetMaxValue(attrValue2);
      this._hpBarUI.UpdateValue(percent);
      if (flag)
        this._hpBarUI.SetHpShinePoint(percent);
    }
    this.ShowHideHpBar(isShow);
  }

  private void BeAim() => this.LoadBar();
}
