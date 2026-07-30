// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventInteractionUnitCountHpSliderHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventInteractionUnitCountHpSliderHUD : GameEventSliderHUDBase
{
  private InteractiveUnit _interactiveUnit;
  private float oldShield;

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if (this._interactiveUnit == null)
      return;
    this.RegisterEvent();
  }

  public override void UnInit()
  {
    base.UnInit();
    this._interactiveUnit = (InteractiveUnit) null;
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._interactiveUnit, "BeUnitBeAim", new Action(this.BeAim));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    if (this._interactiveUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._interactiveUnit, "BeUnitBeAim", new Action(this.BeAim));
  }

  protected override int GetResUI() => 61271316;

  protected override float GetBarHeight() => this._interactiveUnit.InteractionSht.HpUIHigh;

  protected override void OnUpdate(float deltaTime)
  {
    if ((UnityEngine.Object) this._hpBarUI?.BarObject == (UnityEngine.Object) null)
      return;
    bool isShow = Singleton<BarDataManager>.instance.IsBeAim((BeUnit) this._interactiveUnit) && !this._interactiveUnit.HasState(StateFlag.HideHpBar);
    if (isShow)
    {
      this._hpBarUI.UpdateScale();
      float attrValue1 = this._interactiveUnit.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false);
      float attrValue2 = this._interactiveUnit.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false);
      float percent = (double) attrValue2 == 0.0 ? 0.0f : attrValue1 / attrValue2;
      this._hpBarUI.SetMaxValue(attrValue2);
      this._hpBarUI.UpdateValue(percent);
      if ((double) this.oldShield != (double) attrValue1)
      {
        this.oldShield = attrValue1;
        this._hpBarUI.SetHpText(Mathf.Floor(attrValue1).ToString() ?? "");
      }
    }
    this.ShowHideHpBar(isShow);
  }

  private void BeAim() => this.LoadBar();
}
