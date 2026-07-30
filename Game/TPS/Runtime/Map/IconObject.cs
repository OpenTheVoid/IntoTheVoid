// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.IconObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class IconObject : IReference
{
  protected BeUnit m_BeUnit;
  protected MapIconData iconData;
  protected MapIconObject iconObject;
  protected Vector2 iconHW;
  protected Vector2 arrowHW;

  public void Init(
    BeUnit beUnit,
    int resID,
    Transform parent,
    TPSFramework.CreateBeObjectSuccessCallback callBack = null)
  {
    this.m_BeUnit = beUnit;
    this.CreateIcon(resID, parent, callBack);
  }

  public virtual void Clear()
  {
    Singleton<MiniMapIconManager>.instance.Recycle(this.iconData);
    this.iconData = (MapIconData) null;
    this.iconObject = (MapIconObject) null;
    this.m_BeUnit = (BeUnit) null;
  }

  protected virtual void CreateIcon(
    int resID,
    Transform parent,
    TPSFramework.CreateBeObjectSuccessCallback callBack)
  {
    this.iconData = Singleton<MiniMapIconManager>.instance.Create(resID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      if ((UnityEngine.Object) entity.transform.parent != (UnityEngine.Object) parent)
        entity.transform.SetParent(parent);
      entity.transform.localPosition = Vector3.zero;
      entity.transform.localScale = Vector3.one * 1.4f;
      this.iconObject = entity as MapIconObject;
      TPSFramework.CreateBeObjectSuccessCallback objectSuccessCallback = callBack;
      if (objectSuccessCallback != null)
        objectSuccessCallback(entity);
      if (!(bool) (UnityEngine.Object) this.iconObject)
        return;
      this.iconHW = this.iconObject.CalculateIconHW(entity.transform.localScale);
      this.arrowHW = this.iconObject.CalculateArrowHW(entity.transform.localScale);
    }));
  }

  public virtual void ChangeIcon(int resID)
  {
  }

  public void ResetSize()
  {
    if ((UnityEngine.Object) this.iconData?.BeObject == (UnityEngine.Object) null)
      return;
    this.iconData.BeObject.transform.localScale = Vector3.one * 1.4f;
  }

  public void SetVisible(bool visible)
  {
    if ((UnityEngine.Object) this.iconData?.BeObject == (UnityEngine.Object) null)
      return;
    this.iconData.BeObject.Visible = visible;
  }

  private void SetPosition(Vector3 position)
  {
    if ((UnityEngine.Object) this.iconData?.BeObject == (UnityEngine.Object) null)
      return;
    this.iconData.BeObject.transform.localPosition = position;
  }

  protected void SetEulerAngles(Vector3 angle)
  {
    if ((UnityEngine.Object) this.iconData?.BeObject == (UnityEngine.Object) null)
      return;
    this.iconData.BeObject.transform.localEulerAngles = angle;
  }

  public virtual void UpdatePos(
    Vector3 characterPos,
    float scale,
    float width,
    float height,
    float offsetAngle)
  {
    if ((UnityEngine.Object) this.m_BeUnit.beObject == (UnityEngine.Object) null)
      return;
    Vector3 vector3 = this.m_BeUnit.beObject.transform.position - characterPos;
    Vector3 position1 = new Vector3(vector3.x, vector3.z, 0.0f) * (185f / 32f) * scale;
    Vector3 position2 = this.StayOnTheCircle(position1, width / 2f);
    this.SetPosition(position2);
    if (!(bool) (UnityEngine.Object) this.iconObject)
      return;
    this.iconObject.UpdateArrow(position1 - position2);
  }

  private Vector3 StayOnTheEdge(
    Vector3 position,
    float halfWidth,
    float halfHeight,
    float offsetAngles)
  {
    Vector3 rhs1 = new Vector3(Mathf.Cos(offsetAngles * ((float) Math.PI / 180f)), Mathf.Sin(offsetAngles * ((float) Math.PI / 180f)), 0.0f);
    float magnitude1 = position.magnitude;
    float f1 = Vector3.Dot(position, rhs1) / magnitude1;
    if ((double) magnitude1 * (double) Mathf.Abs(f1) > (double) halfWidth / 2.0 - (double) this.iconHW.x / 2.0)
      position *= (float) ((double) halfWidth / 2.0 - (double) this.iconHW.x / 2.0) / Mathf.Abs(f1) / magnitude1;
    Vector3 rhs2 = new Vector3(Mathf.Cos((float) (((double) offsetAngles + 90.0) * (Math.PI / 180.0))), Mathf.Sin((float) (((double) offsetAngles + 90.0) * (Math.PI / 180.0))), 0.0f);
    float magnitude2 = position.magnitude;
    float f2 = Vector3.Dot(position, rhs2) / magnitude2;
    if ((double) magnitude2 * (double) Mathf.Abs(f2) > (double) halfHeight / 2.0 - (double) this.iconHW.y / 2.0)
      position *= (float) ((double) halfHeight / 2.0 - (double) this.iconHW.y / 2.0) / Mathf.Abs(f2) / magnitude2;
    return position;
  }

  protected virtual Vector3 StayOnTheCircle(Vector3 position, float radius)
  {
    if ((double) position.magnitude + (double) this.iconHW.x / 2.0 > (double) radius)
      position = position.normalized * (radius - this.iconHW.x / 2f);
    return position;
  }
}
