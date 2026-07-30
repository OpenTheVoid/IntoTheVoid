// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventSliderHUDBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public abstract class GameEventSliderHUDBase : IGameEvent
{
  private BeUnit _beUnit;
  protected HpBarData _hpBarUI;
  protected bool _isBeHit;

  public override bool AllowMultiple => false;

  public override string GameEventTag => "GameEventHpSliderHUD";

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._beUnit = baseUnit as BeUnit;
  }

  public override void UnInit()
  {
    this.UnRegisterEvent();
    if (this._beUnit != null)
    {
      Singleton<BarDataManager>.instance.Remove(this._beUnit, (BarEntityData) this._hpBarUI);
      this._beUnit = (BeUnit) null;
      this._hpBarUI = (HpBarData) null;
    }
    this._isBeHit = false;
  }

  protected virtual void RegisterEvent()
  {
    if (this._beUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) this._beUnit, "OnHitAfter", new Action<DamageProcessInfo>(this.BeHit));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._beUnit, "OnBeUnitChangeScale", new Action(this.OnBeUnitChangeScale));
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this._beUnit, "UpdateBar", new Action<float>(this.OnUpdate));
  }

  protected virtual void UnRegisterEvent()
  {
    if (this._beUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) this._beUnit, "OnHitAfter", new Action<DamageProcessInfo>(this.BeHit));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._beUnit, "OnBeUnitChangeScale", new Action(this.OnBeUnitChangeScale));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this._beUnit, "UpdateBar", new Action<float>(this.OnUpdate));
  }

  protected abstract void OnUpdate(float deltaTime);

  protected abstract int GetResUI();

  protected virtual float GetOriginalScale() => 1f;

  protected virtual void LoadBarFinished()
  {
    if (this._hpBarUI == null)
      return;
    this._hpBarUI.SetMaxValue(this._beUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false));
    this._hpBarUI.SetShieldMaxValue(this._beUnit.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false));
  }

  protected virtual float GetBarHeight() => 2.5f;

  protected virtual void BeHit(DamageProcessInfo damageProcessInfo) => this._isBeHit = true;

  protected void LoadBar()
  {
    if (this._hpBarUI != null)
      return;
    BeObject beObject = this._beUnit.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    int resUi = this.GetResUI();
    if (resUi == 0)
    {
      LogManager.LogError($"@策划 单位{this._beUnit.ExcelID}的血条资源ID为0");
    }
    else
    {
      GameObject pointGameObject = beObject.GetPointGameObject(TPSData.PointType.chest);
      float[] barDistanceZoom3D = GameConfigUtilities.HpBarDistanceZoom3D;
      float originalScale = this.GetOriginalScale();
      Vector3 offset = new Vector3(0.0f, this.GetBarHeight() * this._beUnit.beObject.transform.lossyScale.y, 0.0f);
      this._hpBarUI = ReferencePool.Acquire<HpBarData>();
      this._hpBarUI.Init(resUi, pointGameObject, originalScale, offset, barDistanceZoom3D, (Transform) null, new CallBack(this.LoadBarFinished));
      Singleton<BarDataManager>.instance.Add(this._beUnit, (BarEntityData) this._hpBarUI);
    }
  }

  protected void ShowHideHpBar(bool isShow)
  {
    this._hpBarUI?.SetVisible(isShow && Singleton<BarDataManager>.instance.isShowHp);
  }

  private void OnBeUnitChangeScale()
  {
    if (this._hpBarUI == null)
      return;
    float y = this._beUnit.beObject.transform.lossyScale.y;
    this._hpBarUI.SetOffset(new Vector3(0.0f, this.GetBarHeight() * y, 0.0f));
  }
}
