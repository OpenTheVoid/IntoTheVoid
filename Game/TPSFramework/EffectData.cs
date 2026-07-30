// Decompiled with JetBrains decompiler
// Type: TPSFramework.EffectData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class EffectData : DataBase, IReference
{
  public int ExcelID;
  public int OwnerUID;
  public BaseUnit _Owner;

  public BaseUnit Owner
  {
    get => this._Owner;
    set
    {
      if (value == null)
        Debug.LogError((object) "存在创建特效owner = null！！！！");
      this.OwnerUID = value != null ? value.UID : 0;
      this._Owner = value;
    }
  }

  public void ClearOwner()
  {
    this.OwnerUID = 0;
    this._Owner = (BaseUnit) null;
    this.CasterUID = 0;
    this.ExcelID = 0;
  }

  public int CasterUID { get; set; }

  public bool IsIndependent => this.EffectCompose.independentLife || this.EffectCompose.Independent;

  public ComponentType Type { get; set; }

  public EffectCompose EffectCompose { get; set; }

  public LoadSuccessesCallBack CallBack { get; set; }

  public LoadSuccessesNextFrameCallBack NextFrameCallBack { get; set; }

  public EffectObject BeObject { get; set; }

  public bool IsDestroy { get; set; }

  public void PreLoad(
    int uid,
    int excelID,
    EffectCompose effectCompose,
    LoadSuccessesNextFrameCallBack nextFrameCallBack)
  {
    this.id = uid;
    this.ExcelID = excelID;
    this.EffectCompose = effectCompose;
    this.NextFrameCallBack = nextFrameCallBack;
    this.IsDestroy = false;
    Singleton<EffectManager>.GetInstance().PreLoadData(this.ExcelID);
  }

  public void Init(
    int uid,
    int excelID,
    EffectCompose effectCompose,
    LoadSuccessesNextFrameCallBack nextFrameCallBack)
  {
    this.id = uid;
    this.ExcelID = excelID;
    this.EffectCompose = effectCompose;
    this.NextFrameCallBack = nextFrameCallBack;
    this.IsDestroy = false;
    Singleton<EffectManager>.GetInstance().AddEffectData(this.id, this);
  }

  public void Init(
    int uid,
    int excelID,
    EffectCompose effectCompose,
    LoadSuccessesCallBack callBack,
    LoadSuccessesNextFrameCallBack nextFrameCallBack)
  {
    this.CallBack = callBack;
    this.Init(uid, excelID, effectCompose, nextFrameCallBack);
  }

  public void InvokeEffectCompose(EffectObject effectObject)
  {
    this.EffectCompose.Invoke(effectObject);
  }

  public void InvokeNextFrameCallback(EffectObject effectObject)
  {
    LoadSuccessesNextFrameCallBack nextFrameCallBack = this.NextFrameCallBack;
    if (nextFrameCallBack == null)
      return;
    nextFrameCallBack(effectObject);
  }

  public void InvokeCallback(EffectObject effectObject)
  {
    LoadSuccessesCallBack callBack = this.CallBack;
    if (callBack == null)
      return;
    callBack(effectObject);
  }

  public static EffectData Acquire() => ReferencePool.Acquire<EffectData>();

  public void Visible(bool visible)
  {
    if (!this.EffectCompose.VisibleWithCreator || !((Object) this.BeObject != (Object) null))
      return;
    this.BeObject.Visible = visible;
  }

  public void Recycle()
  {
    if (this.IsDestroy)
      return;
    if ((bool) (Object) this.BeObject)
      this.BeObject.OnObjectRecycle();
    else
      this.InternalRecycle();
  }

  public void InternalRecycle()
  {
    if (this.IsDestroy)
      return;
    this.IsDestroy = true;
    EntityExtension.HideEntityWithLoading(this.Id);
    ((IReference) this).Release();
  }

  public void Clear()
  {
    Singleton<EffectManager>.instance.RemoveEffectReference(this.id, this.Owner, this.OwnerUID, this.CasterUID, this.ExcelID, this.IsIndependent, this.Type);
    this.NextFrameCallBack = (LoadSuccessesNextFrameCallBack) null;
    this.BeObject = (EffectObject) null;
    this.CallBack = (LoadSuccessesCallBack) null;
    this.ClearOwner();
  }
}
