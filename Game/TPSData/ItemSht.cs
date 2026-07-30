// Decompiled with JetBrains decompiler
// Type: TPSData.ItemSht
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
public class ItemSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private ItemType _ItemType;
  [SerializeField]
  private ItemCategory _ItemCategory;
  [SerializeField]
  private int _Toufang;
  [SerializeField]
  private int _PrimeIf;
  [SerializeField]
  private int _Rare;
  [SerializeField]
  private int _InstantUse;
  [SerializeField]
  private int _Usable;
  [SerializeField]
  private int _Track;
  [SerializeField]
  private int _TimeLimit;
  [SerializeField]
  private int _Sale;
  [SerializeField]
  private int _Trade;
  [SerializeField]
  private int _SilentGain;
  [SerializeField]
  private int _SilentGain2;
  [SerializeField]
  private int[] _Amount;
  [SerializeField]
  private ItemInteractive _Interactive1;
  [SerializeField]
  private ItemInteractive _Interactive2;
  [SerializeField]
  private int _SourceID;
  [SerializeField]
  private float _RedemptionValue;
  [SerializeField]
  private int _LinkChestPoolID;
  [SerializeField]
  private int[] _Value;
  [SerializeField]
  private int _SellingPrice;
  [SerializeField]
  private int _RoguePrice;
  [SerializeField]
  private int _UpCost;
  [SerializeField]
  private int[] _RankCost;
  [SerializeField]
  private int _MaxNum;
  [SerializeField]
  private int _FloorID;
  [SerializeField]
  private int _FloorAmount;
  [SerializeField]
  private int _Destructible;
  [SerializeField]
  private int _DestructedID;
  [SerializeField]
  private int _DestructedAmount;
  [SerializeField]
  private int _Prefab;
  [SerializeField]
  private int _ResBigPic;
  [SerializeField]
  private int _CutJump;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _Icon2;
  [SerializeField]
  private int _Icon3;
  [SerializeField]
  private int _Icon4;
  [SerializeField]
  private int _Icon5;
  [SerializeField]
  private int _Icon6;
  [SerializeField]
  private int _Icon7;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _BPColorTypeDesc;
  [SerializeField]
  private int _LogDescribe;
  [SerializeField]
  private int _LinkID;
  [SerializeField]
  private int _LinkChestID;
  [SerializeField]
  private int _UseToCraftItem;
  [SerializeField]
  private int[] _WhichNode;
  [SerializeField]
  private int _ShowLog;
  [SerializeField]
  private int _ShowModeInitialValue;
  [SerializeField]
  private int _WheelItemID;
  [SerializeField]
  private int _RGSetID;
  [SerializeField]
  private int _PointLinkEquipItemID;
  [SerializeField]
  private int _AlchemyID;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public ItemType ItemType => this._ItemType;

  public ItemCategory ItemCategory => this._ItemCategory;

  public int Toufang => this._Toufang;

  public int PrimeIf => this._PrimeIf;

  public int Rare => this._Rare;

  public int InstantUse => this._InstantUse;

  public int Usable => this._Usable;

  public int Track => this._Track;

  public int TimeLimit => this._TimeLimit;

  public int Sale => this._Sale;

  public int Trade => this._Trade;

  public int SilentGain => this._SilentGain;

  public int SilentGain2 => this._SilentGain2;

  public int[] Amount => this._Amount;

  public ItemInteractive Interactive1 => this._Interactive1;

  public ItemInteractive Interactive2 => this._Interactive2;

  public int SourceID => this._SourceID;

  public float RedemptionValue => this._RedemptionValue;

  public int LinkChestPoolID => this._LinkChestPoolID;

  public int[] Value => this._Value;

  public int SellingPrice => this._SellingPrice;

  public int RoguePrice => this._RoguePrice;

  public int UpCost => this._UpCost;

  public int[] RankCost => this._RankCost;

  public int MaxNum => this._MaxNum;

  public int FloorID => this._FloorID;

  public int FloorAmount => this._FloorAmount;

  public int Destructible => this._Destructible;

  public int DestructedID => this._DestructedID;

  public int DestructedAmount => this._DestructedAmount;

  public int Prefab => this._Prefab;

  public int ResBigPic => this._ResBigPic;

  public int CutJump => this._CutJump;

  public int Icon => this._Icon;

  public int Icon2 => this._Icon2;

  public int Icon3 => this._Icon3;

  public int Icon4 => this._Icon4;

  public int Icon5 => this._Icon5;

  public int Icon6 => this._Icon6;

  public int Icon7 => this._Icon7;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string BPColorTypeDesc => LanguageManager.GetBPText(this._BPColorTypeDesc);

  public string LogDescribe => LanguageManager.GetSubText(this._LogDescribe);

  public int LinkID => this._LinkID;

  public int LinkChestID => this._LinkChestID;

  public int UseToCraftItem => this._UseToCraftItem;

  public int[] WhichNode => this._WhichNode;

  public int ShowLog => this._ShowLog;

  public int ShowModeInitialValue => this._ShowModeInitialValue;

  public int WheelItemID => this._WheelItemID;

  public int RGSetID => this._RGSetID;

  public int PointLinkEquipItemID => this._PointLinkEquipItemID;

  public int AlchemyID => this._AlchemyID;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetBPColorTypeDescLg(params string[] strs)
  {
    return LanguageManager.GetBPText(this._BPColorTypeDesc, strs);
  }

  public string GetLogDescribeLg(params string[] strs)
  {
    return LanguageManager.GetSubText(this._LogDescribe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
