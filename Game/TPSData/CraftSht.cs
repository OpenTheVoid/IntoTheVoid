// Decompiled with JetBrains decompiler
// Type: TPSData.CraftSht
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
public class CraftSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _CraftItem;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _MR;
  [SerializeField]
  private int _Consumption;
  [SerializeField]
  private int _Toufang;
  [SerializeField]
  private int _Rare;
  [SerializeField]
  private BlueprintCategory _BlueprintCategory;
  [SerializeField]
  private int[] _InputItems;
  [SerializeField]
  private int[] _InputAmount;
  [SerializeField]
  private int _CraftAmount;
  [SerializeField]
  private Currency _CurrencyType;
  [SerializeField]
  private int _CraftCurrency;
  [SerializeField]
  private int _Time;
  [SerializeField]
  private Currency _RushCurrency;
  [SerializeField]
  private int _IntialRushCost;
  [SerializeField]
  private int _BlueprintItemID;
  [SerializeField]
  private int _CanCraft;

  public int ID => this._ID;

  public int CraftItem => this._CraftItem;

  public string Name => this._Name;

  public int MR => this._MR;

  public int Consumption => this._Consumption;

  public int Toufang => this._Toufang;

  public int Rare => this._Rare;

  public BlueprintCategory BlueprintCategory => this._BlueprintCategory;

  public int[] InputItems => this._InputItems;

  public int[] InputAmount => this._InputAmount;

  public int CraftAmount => this._CraftAmount;

  public Currency CurrencyType => this._CurrencyType;

  public int CraftCurrency => this._CraftCurrency;

  public int Time => this._Time;

  public Currency RushCurrency => this._RushCurrency;

  public int IntialRushCost => this._IntialRushCost;

  public int BlueprintItemID => this._BlueprintItemID;

  public int CanCraft => this._CanCraft;

  public override void OnAfterSerialized()
  {
  }
}
