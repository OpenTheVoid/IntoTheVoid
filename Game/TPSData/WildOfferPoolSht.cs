// Decompiled with JetBrains decompiler
// Type: TPSData.WildOfferPoolSht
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
public class WildOfferPoolSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _ValidShopItems;
  [SerializeField]
  private int _Count;
  [SerializeField]
  private int[] _CurrencyDiscount;
  [SerializeField]
  private int[] _DiscountWeight;

  public int ID => this._ID;

  public string Name => this._Name;

  public int[] ValidShopItems => this._ValidShopItems;

  public int Count => this._Count;

  public int[] CurrencyDiscount => this._CurrencyDiscount;

  public int[] DiscountWeight => this._DiscountWeight;

  public override void OnAfterSerialized()
  {
  }
}
