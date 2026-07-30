// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventEnemyUnitFalterSliderHUD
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

public class GameEventEnemyUnitFalterSliderHUD : IGameEvent
{
  private EnemyUnit _enemyUnit;
  private FalterBarData _falterBarUI;

  public override bool AllowMultiple => false;

  public override string GameEventTag => nameof (GameEventEnemyUnitFalterSliderHUD);

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._enemyUnit = baseUnit as EnemyUnit;
    if (this._enemyUnit == null || (UnityEngine.Object) this._enemyUnit?.beObject == (UnityEngine.Object) null)
      return;
    this.RegisterEvent();
  }

  public override void UnInit()
  {
    this.UnRegisterEvent();
    if (this._enemyUnit == null)
      return;
    Singleton<BarDataManager>.instance.Remove((BeUnit) this._enemyUnit, (BarEntityData) this._falterBarUI);
    this._enemyUnit = (EnemyUnit) null;
    this._falterBarUI = (FalterBarData) null;
  }

  private void RegisterEvent()
  {
    if (this._enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "BeUnitBeAim", new Action(this.BeAim));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "OnBeUnitChangeScale", new Action(this.OnBeUnitChangeScale));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "OnFalterEnd", new Action(this.OnFalterEnd));
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this._enemyUnit, "UpdateBar", new Action<float>(this.OnUpdate));
  }

  private void UnRegisterEvent()
  {
    if (this._enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._enemyUnit, "OnBeUnitChangeScale", new Action(this.OnBeUnitChangeScale));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._enemyUnit, "OnFalterEnd", new Action(this.OnFalterEnd));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this._enemyUnit, "UpdateBar", new Action<float>(this.OnUpdate));
  }

  private void OnUpdate(float deltaTime)
  {
    if ((UnityEngine.Object) this._enemyUnit?.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this._falterBarUI?.BarObject == (UnityEngine.Object) null)
      return;
    float percent = this._enemyUnit.GetAttrValue(AttributeType.CurFalter, AttributeStateType.Final, false) / this._enemyUnit.GetAttrValue(AttributeType.MaxFalter, AttributeStateType.Final, false);
    this._falterBarUI.SetFalterAnim(percent);
    bool isShow = Singleton<BarDataManager>.instance.IsBeAim((BeUnit) this._enemyUnit) && !this._enemyUnit.HasState(StateFlag.HideHpBar);
    if (isShow)
    {
      this._falterBarUI.UpdateScale();
      this._falterBarUI.UpdateValue(percent);
    }
    this.ShowHideHpBar(isShow);
  }

  private void LoadBar()
  {
    if (this._falterBarUI != null)
      return;
    EnemyObject beObject = this._enemyUnit.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    int resUi = this.GetResUI();
    if (resUi == 0)
    {
      LogManager.LogError($"@策划 单位{this._enemyUnit.ExcelID}的血条资源ID为0");
    }
    else
    {
      GameObject pointGameObject = beObject.GetPointGameObject(TPSData.PointType.chest);
      float[] barDistanceZoom3D = GameConfigUtilities.HpBarDistanceZoom3D;
      float originalScale = this.GetOriginalScale();
      Vector3 offset = new Vector3(0.0f, this.GetBarHeight() * beObject.transform.lossyScale.y, 0.0f);
      this._falterBarUI = ReferencePool.Acquire<FalterBarData>();
      this._falterBarUI.Init(resUi, pointGameObject, originalScale, offset, barDistanceZoom3D, new CallBack(this.LoadBarFinished));
      Singleton<BarDataManager>.instance.Add((BeUnit) this._enemyUnit, (BarEntityData) this._falterBarUI);
    }
  }

  private void LoadBarFinished()
  {
    if (this._falterBarUI == null || this._enemyUnit == null)
      return;
    double attrValue1 = (double) this._enemyUnit.GetAttrValue(AttributeType.CurFalter, AttributeStateType.Final, false);
    float attrValue2 = this._enemyUnit.GetAttrValue(AttributeType.MaxFalter, AttributeStateType.Final, false);
    double num = (double) attrValue2;
    float percent = (float) (attrValue1 / num);
    this._falterBarUI.SetMaxValue(attrValue2);
    this._falterBarUI.UpdateValue(percent);
    this._falterBarUI.SetFalterAnim(percent);
  }

  private int GetResUI() => !this._enemyUnit.HasFlag(AIFlag.Elite) ? 61266027 : 61266028;

  private float GetOriginalScale() => this._enemyUnit.EnemySht.HpUILong;

  private float GetBarHeight() => this._enemyUnit.EnemySht.HpUIHigh;

  private void BeAim() => this.LoadBar();

  private void OnFalterEnd()
  {
    if (this._enemyUnit == null)
      return;
    this._falterBarUI?.SetFalterEndAnim(this._enemyUnit.EnemyLevelSht.FalterCD / 1000f);
  }

  private void ShowHideHpBar(bool isShow)
  {
    this._falterBarUI?.SetVisible(isShow && Singleton<BarDataManager>.instance.isShowHp);
  }

  private void OnBeUnitChangeScale()
  {
    if (this._falterBarUI == null)
      return;
    float y = this._enemyUnit.beObject.transform.lossyScale.y;
    this._falterBarUI.SetOffset(new Vector3(0.0f, this.GetBarHeight() * y, 0.0f));
  }
}
