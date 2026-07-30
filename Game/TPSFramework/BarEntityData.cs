// Decompiled with JetBrains decompiler
// Type: TPSFramework.BarEntityData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class BarEntityData : CommonEntityData
{
  public BarEntityObjectBase BarObject;
  protected GameObject m_FollowObject;
  protected float[] m_ScaleConfig;
  protected float m_OriginalScale;
  private float m_LastScale;
  protected Vector3 m_Offset;
  protected Transform m_ParentCanvas;
  private const string GroupName = "BarEntity";

  private Camera mainCamera => Singleton<CameraManager>.instance.MainCamera;

  public override void Clear()
  {
    EntityExtension.HideEntityWithLoading(this.Id);
    this.BeObject = (CommonEntityObject) null;
    this.BarObject = (BarEntityObjectBase) null;
  }

  protected void ShowEntity<T>(int excelID, CreateBeObjectSuccessCallback onShowEntity)
  {
    this.Init(EntityExtension.GenerateSerialId(), onShowEntity);
    string entityGroupName = this.CheckBarEntityGroup();
    GameEntry.Entity.ShowEntity(this.Id, typeof (T), this.GetPath(excelID), entityGroupName, (object) this);
  }

  private string CheckBarEntityGroup()
  {
    if (!GameEntry.Entity.HasEntityGroup("BarEntity"))
      GameEntry.Entity.AddEntityGroup("BarEntity", 20f, 100, 60f, 0);
    return "BarEntity";
  }

  private string GetPath(int excelID)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (string) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (string.IsNullOrEmpty(path))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
      return (string) null;
    }
    path = AssetPathUtility.GetResFullPath(path);
    return path;
  }

  public bool CanDestroyImmediate()
  {
    return !Singleton<BarDataManager>.instance.isShowHp || !(bool) (UnityEngine.Object) this.BarObject;
  }

  public virtual void SetFadeAnimation()
  {
    this.BarObject.SetFadeAnimation();
    this.BarObject = (BarEntityObjectBase) null;
  }

  public void SetVisible(bool visible)
  {
    if (!((UnityEngine.Object) this.BarObject != (UnityEngine.Object) null))
      return;
    this.BarObject.SetVisible(visible);
  }

  public void SetOriginalScale(float value) => this.m_OriginalScale = value;

  public void UpdateScale(bool force = false)
  {
    if ((UnityEngine.Object) this.BarObject == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this.mainCamera == (UnityEngine.Object) null)
    {
      LogManager.LogError("finderCamera == null");
    }
    else
    {
      if (this.m_ScaleConfig == null || this.m_ScaleConfig.Length != 4)
        return;
      float num1 = this.m_ScaleConfig[0];
      float num2 = this.m_ScaleConfig[1];
      float num3 = this.m_ScaleConfig[2];
      float num4 = this.m_ScaleConfig[3];
      float num5 = Vector3.Distance(this.mainCamera.transform.position, this.m_FollowObject.transform.position);
      float num6 = ((double) num5 < (double) num2 ? ((double) num5 > (double) num1 ? (float) Math.Round((double) (num4 + (float) (((double) num2 - (double) num5) / (double) num2 * ((double) num3 - (double) num4))), 2) : num3) : num4) * this.m_OriginalScale;
      if ((double) Mathf.Abs(this.m_LastScale - num6) < 0.0099999997764825821 && !force)
        return;
      this.m_LastScale = num6;
      this.BarObject.UpdateScale(new Vector3(this.m_LastScale, this.m_LastScale, 1f));
    }
  }

  public void UpdateValue(float percent)
  {
    if (!(bool) (UnityEngine.Object) this.BarObject)
      return;
    this.BarObject.SetValueF(percent);
  }

  public void SetMaxValue(float value)
  {
    if (!(bool) (UnityEngine.Object) this.BarObject)
      return;
    this.BarObject.SetValueMax((int) Math.Floor((double) value));
  }

  public void SetOffset(Vector3 value)
  {
    this.m_Offset = value;
    if (!(bool) (UnityEngine.Object) this.BarObject)
      return;
    this.BarObject.SetOffset(value);
  }
}
