// Decompiled with JetBrains decompiler
// Type: TPSData.ItemMarketSht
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
public class ItemMarketSht : EERowData
{
  [SerializeField]
  private int _InputID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ItemType _ItemType;
  [SerializeField]
  private MarketShowCategory _MarketShowCategory;
  [SerializeField]
  private int _TradePrice;
  [SerializeField]
  private int _DealAmount;
  [SerializeField]
  private int _SellTax;
  [SerializeField]
  private int _BuyTax;
  [SerializeField]
  private int _DealPledge;

  public int InputID => this._InputID;

  public string Name => this._Name;

  public ItemType ItemType => this._ItemType;

  public MarketShowCategory MarketShowCategory => this._MarketShowCategory;

  public int TradePrice => this._TradePrice;

  public int DealAmount => this._DealAmount;

  public int SellTax => this._SellTax;

  public int BuyTax => this._BuyTax;

  public int DealPledge => this._DealPledge;

  public override void OnAfterSerialized()
  {
  }
}
