// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventInteractionHpSliderHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventInteractionHpSliderHUD : GameEventSliderHUDBase
{
  private InteractiveUnit _InteractiveUnit;

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._InteractiveUnit = baseUnit as InteractiveUnit;
    if (this._InteractiveUnit == null)
      return;
    this.RegisterEvent();
  }

  public override void UnInit()
  {
    base.UnInit();
    this._InteractiveUnit = (InteractiveUnit) null;
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._InteractiveUnit, "BeUnitBeAim", new Action(this.BeAim));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    if (this._InteractiveUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._InteractiveUnit, "BeUnitBeAim", new Action(this.BeAim));
  }

  protected override int GetResUI() => this._InteractiveUnit.InteractionSht.HpUIPrefab;

  protected override float GetOriginalScale()
  {
    float hpUiLong = this._InteractiveUnit.InteractionSht.HpUILong;
    return (double) hpUiLong != 0.0 ? hpUiLong : 1f;
  }

  protected override float GetBarHeight() => this._InteractiveUnit.InteractionSht.HpUIHigh;

  protected override void LoadBarFinished()
  {
    base.LoadBarFinished();
    this.UpdateHpMaterialType();
  }

  protected override void OnUpdate(float deltaTime)
  {
    if ((UnityEngine.Object) this._hpBarUI?.BarObject == (UnityEngine.Object) null)
      return;
    bool flag = false;
    if (this._isBeHit)
    {
      this._isBeHit = false;
      DamageProcessInfo lastDamageInfo = this._InteractiveUnit.LastDamageInfo;
      if (lastDamageInfo != null && (lastDamageInfo.lossType & LossType.LossTheHp) != LossType.Null)
        flag = true;
    }
    bool isShow = Singleton<BarDataManager>.instance.IsBeAim((BeUnit) this._InteractiveUnit) && !this._InteractiveUnit.HasState(StateFlag.HideHpBar);
    if (isShow)
    {
      this._hpBarUI.UpdateScale();
      float attrValue1 = this._InteractiveUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false);
      float attrValue2 = this._InteractiveUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
      float percent = (double) attrValue2 == 0.0 ? 0.0f : attrValue1 / attrValue2;
      this._hpBarUI.SetMaxValue(attrValue2);
      this._hpBarUI.UpdateValue(percent);
      if (flag)
        this._hpBarUI.SetHpShinePoint(percent);
    }
    this.ShowHideHpBar(isShow);
  }

  private void BeAim() => this.LoadBar();

  private void UpdateHpMaterialType()
  {
    Color hpColor;
    if (this._hpBarUI == null || !GameConfigUtilities.EnemyHPUIColor.TryGetValue(this._InteractiveUnit.InteractionLevelSht.EnmMaterial, out hpColor))
      return;
    this._hpBarUI.SetHpColor(hpColor);
  }
}
