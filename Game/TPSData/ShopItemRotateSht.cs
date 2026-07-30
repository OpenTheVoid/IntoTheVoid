// Decompiled with JetBrains decompiler
// Type: TPSData.ShopItemRotateSht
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
public class ShopItemRotateSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _IsActive;
  [SerializeField]
  private ShopCategoryType _ShopCategoryType;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _Price;
  [SerializeField]
  private Currency _CurrencyType;
  [SerializeField]
  private int _ShopNum;
  [SerializeField]
  private int _StorageNum;
  [SerializeField]
  private int _Quota;
  [SerializeField]
  private int _EventID;
  [SerializeField]
  private int _SeasonNum;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int IsActive => this._IsActive;

  public ShopCategoryType ShopCategoryType => this._ShopCategoryType;

  public int ItemID => this._ItemID;

  public int Price => this._Price;

  public Currency CurrencyType => this._CurrencyType;

  public int ShopNum => this._ShopNum;

  public int StorageNum => this._StorageNum;

  public int Quota => this._Quota;

  public int EventID => this._EventID;

  public int SeasonNum => this._SeasonNum;

  public override void OnAfterSerialized()
  {
  }
}
