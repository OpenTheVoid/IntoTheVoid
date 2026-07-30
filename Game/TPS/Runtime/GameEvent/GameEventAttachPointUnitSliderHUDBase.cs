// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventAttachPointUnitSliderHUDBase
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

public abstract class GameEventAttachPointUnitSliderHUDBase : IGameEvent
{
  protected Transform _parent;
  protected BeAttachPointUnit m_BeAttachPointUnit;
  private BeUnit _beUnit;
  protected HpBarData _hpBarUI;
  protected bool _isBeHit;

  public override bool AllowMultiple => false;

  public override string GameEventTag => "GameEventAttachPointUnitHpSliderHUD";

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this.m_BeAttachPointUnit = baseUnit as BeAttachPointUnit;
    if (this.m_BeAttachPointUnit == null)
      return;
    this._beUnit = this.m_BeAttachPointUnit._beUnit;
  }

  public override void UnInit()
  {
    this.UnRegisterEvent();
    if (this._hpBarUI != null && this._beUnit != null)
    {
      Singleton<BarDataManager>.instance.Remove(this._beUnit, (BarEntityData) this._hpBarUI, true);
      this._hpBarUI = (HpBarData) null;
    }
    this.m_BeAttachPointUnit = (BeAttachPointUnit) null;
    this._isBeHit = false;
    this._beUnit = (BeUnit) null;
  }

  protected void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("OnCanvasRootRecycle", new Action(((IGameEvent) this).UnInit));
    if (this.m_BeAttachPointUnit != null)
      Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) this.m_BeAttachPointUnit, "OnHitAfter", new Action<DamageProcessInfo>(this.BeHit));
    if (this._beUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeAttachPointUnit, bool>((object) this._beUnit, "OnShowOrHideAttachPoint", new Action<BeAttachPointUnit, bool>(this.OnShowOrHideAttachPoint));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._beUnit, "OnBeUnitChangeScale", new Action(this.OnBeUnitChangeScale));
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this._beUnit, "UpdateBar", new Action<float>(this.OnUpdate));
  }

  protected void UnRegisterEvent()
  {
    try
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent("OnCanvasRootRecycle", new Action(((IGameEvent) this).UnInit));
      if (this.m_BeAttachPointUnit != null)
        Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) this.m_BeAttachPointUnit, "OnHitAfter", new Action<DamageProcessInfo>(this.BeHit));
      if (this._beUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAttachPointUnit, bool>((object) this._beUnit, "OnShowOrHideAttachPoint", new Action<BeAttachPointUnit, bool>(this.OnShowOrHideAttachPoint));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._beUnit, "OnBeUnitChangeScale", new Action(this.OnBeUnitChangeScale));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this._beUnit, "UpdateBar", new Action<float>(this.OnUpdate));
    }
    catch (Exception ex)
    {
      LogManager.LogError($"事件注销异常: {ex.Message}\n{ex.StackTrace}");
    }
  }

  protected abstract void OnUpdate(float deltaTime);

  protected abstract int GetResUI();

  protected virtual void LoadBarFinished()
  {
    Color hpColor;
    if (this._hpBarUI == null || this.m_BeAttachPointUnit == null || this.m_BeAttachPointUnit.attachPointSht == null || (UnityEngine.Object) this.m_BeAttachPointUnit.BeHitBox == (UnityEngine.Object) null || !GameConfigUtilities.EnemyHPUIColor.TryGetValue(this.m_BeAttachPointUnit.attachPointSht.MaterialType, out hpColor))
      return;
    this._hpBarUI.SetHpColor(hpColor);
  }

  protected virtual float GetBarHeight() => 0.0f;

  protected virtual void BeHit(DamageProcessInfo damageInfo) => this._isBeHit = true;

  protected void LoadBar()
  {
    if (this._hpBarUI != null)
      return;
    HurtBox beHitBox = this.m_BeAttachPointUnit.BeHitBox;
    BeObject beObject = this._beUnit.beObject;
    if ((UnityEngine.Object) beHitBox == (UnityEngine.Object) null || (UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    int resUi = this.GetResUI();
    if (resUi == 0)
    {
      LogManager.LogError($"@策划 单位{this._beUnit.ExcelID}的血条资源ID为0");
    }
    else
    {
      GameObject gameObject = beHitBox.gameObject;
      float[] barDistanceZoom2D = GameConfigUtilities.HpBarDistanceZoom2D;
      Vector3 offset = new Vector3(0.0f, this.GetBarHeight() * beObject.transform.lossyScale.y, 0.0f);
      this._hpBarUI = ReferencePool.Acquire<HpBarData>();
      this._hpBarUI.Init(resUi, gameObject, 1f, offset, barDistanceZoom2D, this._parent, new CallBack(this.LoadBarFinished));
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

  private void OnShowOrHideAttachPoint(BeAttachPointUnit attachPointUnit, bool show)
  {
    if (this.m_BeAttachPointUnit == null || this._hpBarUI == null || show)
      return;
    this._hpBarUI.SetVisible(false);
  }
}
