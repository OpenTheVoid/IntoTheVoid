// Decompiled with JetBrains decompiler
// Type: TPSFramework.HpBarData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class HpBarData : BarEntityData
{
  private HpBarEntityObject hpBarObject;

  public void Init(
    int resID,
    GameObject followObject,
    float scale,
    Vector3 offset,
    float[] scaleConfig,
    Transform parentCanvas,
    CallBack cb = null)
  {
    this.m_FollowObject = followObject;
    this.m_OriginalScale = scale;
    this.m_Offset = offset;
    this.m_ScaleConfig = scaleConfig;
    this.m_ParentCanvas = (bool) (UnityEngine.Object) parentCanvas ? parentCanvas : Singleton<SkillUIManager>.instance.GetEnemyBarCanvas();
    this.ShowEntity<HpBarEntityObject>(resID, (CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(this.m_ParentCanvas);
      this.BarObject = (BarEntityObjectBase) (this.hpBarObject = (HpBarEntityObject) entity);
      this.hpBarObject.InitFollowObject(this.m_FollowObject, this.m_Offset, this.m_ParentCanvas);
      this.UpdateScale(true);
      this.SetVisible(false);
      CallBack callBack = cb;
      if (callBack == null)
        return;
      callBack();
    }));
  }

  public override void SetFadeAnimation()
  {
    base.SetFadeAnimation();
    this.hpBarObject = (HpBarEntityObject) null;
  }

  public void SetShieldMaxValue(float value)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.SetShieldValueMax((int) Math.Floor((double) value));
  }

  public void UpdateLevel(int level)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.ChangeValueLvText(level);
  }

  public void UpdateShieldValue(float percent)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.SetShieldValueF(percent);
  }

  public void SetHpColor(Color hpColor)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.SetHpColor(hpColor);
  }

  public void SetShieldColor(Color color)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.SetShieldColor(color);
  }

  public void UpdateDotIcon(ElementFlag elementFlag, int buffLayer)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.UpdateDotIcon(elementFlag, buffLayer);
  }

  public void UpdateLeft(BuffUnit buffUnit)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.UpdateLeft(buffUnit);
  }

  public void UpdateBuffIcon(BuffUnit buffUnit)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.UpdateBuffIcon(buffUnit);
  }

  public void ChangeFrameColor(BuffUnit buffUnit)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.ChangeFrameColor(buffUnit);
  }

  public void SetHpText(string text)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.SetHpText(text);
  }

  public void SetShieldShinePoint(float percent)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.SetShieldShinePoint(percent);
  }

  public void SetHpShinePoint(float percent)
  {
    if (!(bool) (UnityEngine.Object) this.hpBarObject)
      return;
    this.hpBarObject.SetHpShinePoint(percent);
  }
}
