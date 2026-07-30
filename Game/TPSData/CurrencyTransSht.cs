// Decompiled with JetBrains decompiler
// Type: TPSData.CurrencyTransSht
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
public class CurrencyTransSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private Currency _InCurrency;
  [SerializeField]
  private int _InNum;
  [SerializeField]
  private Currency _OutCurrency;
  [SerializeField]
  private int _OutNum;

  public int ID => this._ID;

  public Currency InCurrency => this._InCurrency;

  public int InNum => this._InNum;

  public Currency OutCurrency => this._OutCurrency;

  public int OutNum => this._OutNum;

  public override void OnAfterSerialized()
  {
  }
}
