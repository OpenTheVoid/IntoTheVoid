// Decompiled with JetBrains decompiler
// Type: TPSData.ReturnEventSht
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using UnityEngine;
using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
[Serializable]
public class ReturnEventSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private ReturnTimeType _ReturnTimeType;
  [SerializeField]
  private int _TimeVal;
  [SerializeField]
  private TimeType _TimeType;
  [SerializeField]
  private int _LastTime;
  [SerializeField]
  private TimeType _LastTimeType;
  [SerializeField]
  private int[] _OnceReward;
  [SerializeField]
  private int[] _Amount;
  [SerializeField]
  private int _HaveReturnCheck;
  [SerializeField]
  private int _HaveReturnMission;
  [SerializeField]
  private int _HaveReturnShop;
  [SerializeField]
  private ShopCategoryType _ShopCategoryType;
  [SerializeField]
  private int _HaveReturnWelFare;

  public int ID => this._ID;

  public ReturnTimeType ReturnTimeType => this._ReturnTimeType;

  public int TimeVal => this._TimeVal;

  public TimeType TimeType => this._TimeType;

  public int LastTime => this._LastTime;

  public TimeType LastTimeType => this._LastTimeType;

  public int[] OnceReward => this._OnceReward;

  public int[] Amount => this._Amount;

  public int HaveReturnCheck => this._HaveReturnCheck;

  public int HaveReturnMission => this._HaveReturnMission;

  public int HaveReturnShop => this._HaveReturnShop;

  public ShopCategoryType ShopCategoryType => this._ShopCategoryType;

  public int HaveReturnWelFare => this._HaveReturnWelFare;

  public override void OnAfterSerialized()
  {
  }
}
