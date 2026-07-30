// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventAttachPointUnitHpSliderHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventAttachPointUnitHpSliderHUD : GameEventAttachPointUnitSliderHUDBase
{
  private float _beHitTimer;
  private float oldCurHp;

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    if (this.m_BeAttachPointUnit == null)
      return;
    this._parent = Singleton<SkillUIManager>.GetInstance().GetEnemy2DBarCanvas();
    if (!(bool) (Object) this._parent)
      LogManager.LogError("找不到parent, 路径:LevelSetup/CanvasRoot/Enemy2DBarCanvas");
    else
      this.RegisterEvent();
  }

  protected override void OnUpdate(float deltaTime)
  {
    if ((Object) this._hpBarUI?.BarObject == (Object) null)
      return;
    this._beHitTimer += deltaTime;
    if ((double) this._beHitTimer > 1.0)
      this._isBeHit = false;
    bool isShow = this._isBeHit && (double) this.m_BeAttachPointUnit.CurHp > 0.0;
    if (isShow)
    {
      this._hpBarUI.UpdateScale();
      float percent = this.m_BeAttachPointUnit.CurHp / this.m_BeAttachPointUnit.MaxHp;
      this._hpBarUI.SetMaxValue(this.m_BeAttachPointUnit.MaxHp);
      this._hpBarUI.UpdateValue(percent);
      if ((double) this.oldCurHp != (double) this.m_BeAttachPointUnit.CurHp)
      {
        this._hpBarUI.SetHpText(Mathf.Floor(percent * 100f).ToString() + "%");
        this._hpBarUI.SetHpShinePoint(percent);
        this.oldCurHp = this.m_BeAttachPointUnit.CurHp;
      }
    }
    this.ShowHideHpBar(isShow);
  }

  protected override int GetResUI() => 61270052;

  protected override void LoadBarFinished()
  {
    base.LoadBarFinished();
    if (this._hpBarUI == null || this.m_BeAttachPointUnit == null)
      return;
    float percent = Mathf.Max(0.0f, this.m_BeAttachPointUnit.CurHp) / this.m_BeAttachPointUnit.MaxHp;
    this._hpBarUI.SetMaxValue(this.m_BeAttachPointUnit.MaxHp);
    this._hpBarUI.SetHpText(Mathf.Floor(percent * 100f).ToString() + "%");
    this._hpBarUI.UpdateValue(percent);
  }

  protected override void BeHit(DamageProcessInfo damageInfo)
  {
    base.BeHit(damageInfo);
    this._beHitTimer = 0.0f;
    this.LoadBar();
  }
}
