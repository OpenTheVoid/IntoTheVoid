// Decompiled with JetBrains decompiler
// Type: TPSData.ModAscendSht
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
public class ModAscendSht : EERowData
{
  [SerializeField]
  private int _Level;
  [SerializeField]
  private int _Exp;
  [SerializeField]
  private int[] _QuickItem;
  [SerializeField]
  private int _TotalExp;
  [SerializeField]
  private Currency _CostCurrency;
  [SerializeField]
  private int _CostPrice;

  public int Level => this._Level;

  public int Exp => this._Exp;

  public int[] QuickItem => this._QuickItem;

  public int TotalExp => this._TotalExp;

  public Currency CostCurrency => this._CostCurrency;

  public int CostPrice => this._CostPrice;

  public override void OnAfterSerialized()
  {
  }
}
