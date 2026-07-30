// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Manager.ShopDisplayEntityData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Manager;

public class ShopDisplayEntityData : CommonEntityData
{
  public TimelineBindingInfo TimelineBindingInfo;

  public int ResID { get; set; }

  public int GetUid => this.id;

  public string ResPath { get; private set; }

  public ShopDisplayEntityObject GetBeObject => this.BeObject as ShopDisplayEntityObject;

  public bool IsLoadingComplete { get; set; }

  public bool IsLoadingCancel { get; set; }

  public bool IsDispose { get; set; }

  public Action<GameObject> cbFun { get; set; }

  public static ShopDisplayEntityData Acquire() => ReferencePool.Acquire<ShopDisplayEntityData>();

  public void SetLoadData(int resID, string resPath, Action<GameObject> callBack = null)
  {
    if (this.id == 0)
      this.id = EntityExtension.GenerateSerialId();
    this.ResPath = resPath;
    this.ResID = resID;
    this.cbFun = callBack;
  }

  public void StartLoad()
  {
    this.IsDispose = false;
    this.IsLoadingCancel = false;
    this.IsLoadingComplete = false;
    EntityExtension.ShowShopDisplayObject(this, this.ResPath);
  }

  public void SetSpecificLoadData(TimelineBindingInfo timelineBindingInfo)
  {
    this.TimelineBindingInfo = timelineBindingInfo;
  }

  public void ResetLightmapData()
  {
    if (!(bool) (UnityEngine.Object) this.GetBeObject || this.GetBeObject.TimelineBindingManager == null)
      return;
    this.GetBeObject.TimelineBindingManager.ResetLightmapData();
  }

  public void Recycle()
  {
    if (this.id == 0)
      return;
    this.IsDispose = true;
    if ((bool) (UnityEngine.Object) this.BeObject)
    {
      if (EntityExtension.HideEntityWithLoading(this.BeObject.Id))
        return;
      EntityExtension.HideCommonEntity(this.id);
    }
    else
      EntityExtension.HideCommonEntity(this.id);
  }

  public override void Clear()
  {
    this.ResID = 0;
    this.ResPath = "";
    this.cbFun = (Action<GameObject>) null;
    this.TimelineBindingInfo = (TimelineBindingInfo) null;
    base.Clear();
  }
}
