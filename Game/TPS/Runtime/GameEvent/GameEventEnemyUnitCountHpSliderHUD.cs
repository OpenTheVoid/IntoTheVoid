// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventEnemyUnitCountHpSliderHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventEnemyUnitCountHpSliderHUD : GameEventSliderHUDBase
{
  private EnemyUnit _enemyUnit;
  private float oldShield;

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
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "BeUnitBeAim", new Action(this.BeAim));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    if (this._enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._enemyUnit, "BeUnitBeAim", new Action(this.BeAim));
  }

  protected override int GetResUI() => 61271316;

  protected override float GetBarHeight() => this._enemyUnit.EnemySht.HpUIHigh;

  protected override void LoadBarFinished()
  {
    base.LoadBarFinished();
    this._hpBarUI?.UpdateLevel(this._enemyUnit.EmyLv);
  }

  protected override void OnUpdate(float deltaTime)
  {
    if ((UnityEngine.Object) this._hpBarUI?.BarObject == (UnityEngine.Object) null)
      return;
    bool isShow = Singleton<BarDataManager>.instance.IsBeAim((BeUnit) this._enemyUnit) && !this._enemyUnit.HasState(StateFlag.HideHpBar);
    if (isShow)
    {
      this._hpBarUI.UpdateScale();
      float attrValue1 = this._enemyUnit.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false);
      float attrValue2 = this._enemyUnit.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false);
      float percent = (double) attrValue2 == 0.0 ? 0.0f : attrValue1 / attrValue2;
      this._hpBarUI.SetMaxValue(attrValue2);
      this._hpBarUI.UpdateValue(percent);
      if ((double) this.oldShield != (double) attrValue1)
      {
        this.oldShield = percent;
        this._hpBarUI.SetHpText(Mathf.Floor(attrValue1).ToString() ?? "");
      }
    }
    this.ShowHideHpBar(isShow);
  }

  private void BeAim() => this.LoadBar();
}
