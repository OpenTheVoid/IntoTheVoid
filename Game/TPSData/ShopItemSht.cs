// Decompiled with JetBrains decompiler
// Type: TPSData.ShopItemSht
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
public class ShopItemSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _Default;
  [SerializeField]
  private ShopCategoryType[] _MainTabCategory;
  [SerializeField]
  private int _ShopShowWeight;
  [SerializeField]
  private ShopItemType _ShopItemType;
  [SerializeField]
  private int _ReputationRank;
  [SerializeField]
  private int _LvtoBuy;
  [SerializeField]
  private int _BundleType;
  [SerializeField]
  private int _SuitVoice;
  [SerializeField]
  private int[] _ItemID;
  [SerializeField]
  private int _ShareStorageID;
  [SerializeField]
  private int _MainItemID;
  [SerializeField]
  private int _ShopNum;
  [SerializeField]
  private int _StorageNum;
  [SerializeField]
  private int _ForbidBound;
  [SerializeField]
  private Currency _CurrencyType;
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
  private int _ShowVideoResID;
  [SerializeField]
  private int _ShowResourceID;
  [SerializeField]
  private int _ShowPicResID;
  [SerializeField]
  private int _Goto;
  [SerializeField]
  private int _UseDiscount;
  [SerializeField]
  private int _BluePrintShopID;
  [SerializeField]
  private int[] _Gifts;
  [SerializeField]
  private int _FakePrice;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _GuildScaleLv;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int Default => this._Default;

  public ShopCategoryType[] MainTabCategory => this._MainTabCategory;

  public int ShopShowWeight => this._ShopShowWeight;

  public ShopItemType ShopItemType => this._ShopItemType;

  public int ReputationRank => this._ReputationRank;

  public int LvtoBuy => this._LvtoBuy;

  public int BundleType => this._BundleType;

  public int SuitVoice => this._SuitVoice;

  public int[] ItemID => this._ItemID;

  public int ShareStorageID => this._ShareStorageID;

  public int MainItemID => this._MainItemID;

  public int ShopNum => this._ShopNum;

  public int StorageNum => this._StorageNum;

  public int ForbidBound => this._ForbidBound;

  public Currency CurrencyType => this._CurrencyType;

  public int Price => this._Price;

  public int Discount => this._Discount;

  public int ShowQuota => this._ShowQuota;

  public int Quota => this._Quota;

  public int QuestRequirement => this._QuestRequirement;

  public int ShowVideoResID => this._ShowVideoResID;

  public int ShowResourceID => this._ShowResourceID;

  public int ShowPicResID => this._ShowPicResID;

  public int Goto => this._Goto;

  public int UseDiscount => this._UseDiscount;

  public int BluePrintShopID => this._BluePrintShopID;

  public int[] Gifts => this._Gifts;

  public int FakePrice => this._FakePrice;

  public string Describe => LanguageManager.GetText(this._Describe);

  public int GuildScaleLv => this._GuildScaleLv;

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
