// Decompiled with JetBrains decompiler
// Type: TPSData.ReputationShopSht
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
public class ReputationShopSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Default;
  [SerializeField]
  private ReputationType _ReputationType;
  [SerializeField]
  private int _ReputationRank;
  [SerializeField]
  private int _BundleType;
  [SerializeField]
  private int[] _ItemID;
  [SerializeField]
  private int _MainItemID;
  [SerializeField]
  private int _ShopNum;
  [SerializeField]
  private int _StorageNum;
  [SerializeField]
  private int _Price;
  [SerializeField]
  private int _Discount;
  [SerializeField]
  private int _ShowQuota;
  [SerializeField]
  private int _Quota;
  [SerializeField]
  private int _QuestRequirement;
  [SerializeField]
  private int _Goto;
  [SerializeField]
  private int _UseDiscount;
  [SerializeField]
  private int _BluePrintShopID;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Default => this._Default;

  public ReputationType ReputationType => this._ReputationType;

  public int ReputationRank => this._ReputationRank;

  public int BundleType => this._BundleType;

  public int[] ItemID => this._ItemID;

  public int MainItemID => this._MainItemID;

  public int ShopNum => this._ShopNum;

  public int StorageNum => this._StorageNum;

  public int Price => this._Price;

  public int Discount => this._Discount;

  public int ShowQuota => this._ShowQuota;

  public int Quota => this._Quota;

  public int QuestRequirement => this._QuestRequirement;

  public int Goto => this._Goto;

  public int UseDiscount => this._UseDiscount;

  public int BluePrintShopID => this._BluePrintShopID;

  public override void OnAfterSerialized()
  {
  }
}
