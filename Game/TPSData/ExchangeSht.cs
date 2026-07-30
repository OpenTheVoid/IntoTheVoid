// Decompiled with JetBrains decompiler
// Type: TPSData.ExchangeSht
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
public class ExchangeSht : EERowData
{
  [SerializeField]
  private int _InputID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Storage;
  [SerializeField]
  private int _StorageAmount;
  [SerializeField]
  private int _RivenShop;
  [SerializeField]
  private int _RivenAmount;
  [SerializeField]
  private int _ModStack;
  [SerializeField]
  private int _ModAmount;
  [SerializeField]
  private int _ResearchEquipment;
  [SerializeField]
  private int _ResearchEquipmentAmount;
  [SerializeField]
  private int _AccessoryShop;
  [SerializeField]
  private int _AccessoryShopGoldAmount;

  public int InputID => this._InputID;

  public string Name => this._Name;

  public int Storage => this._Storage;

  public int StorageAmount => this._StorageAmount;

  public int RivenShop => this._RivenShop;

  public int RivenAmount => this._RivenAmount;

  public int ModStack => this._ModStack;

  public int ModAmount => this._ModAmount;

  public int ResearchEquipment => this._ResearchEquipment;

  public int ResearchEquipmentAmount => this._ResearchEquipmentAmount;

  public int AccessoryShop => this._AccessoryShop;

  public int AccessoryShopGoldAmount => this._AccessoryShopGoldAmount;

  public override void OnAfterSerialized()
  {
  }
}
