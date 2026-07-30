// Decompiled with JetBrains decompiler
// Type: TPSData.CurrencyLinkSht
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
public class CurrencyLinkSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private ItemType _ItemType;
  [SerializeField]
  private Currency _CurrencyType;
  [SerializeField]
  private string _TopCurrencyType;

  public int ID => this._ID;

  public int ItemID => this._ItemID;

  public ItemType ItemType => this._ItemType;

  public Currency CurrencyType => this._CurrencyType;

  public string TopCurrencyType => this._TopCurrencyType;

  public override void OnAfterSerialized()
  {
  }
}
