// Decompiled with JetBrains decompiler
// Type: TPSData.ProductionLevelSht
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
public class ProductionLevelSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Level;
  [SerializeField]
  private int[] _ProductCostLv;
  [SerializeField]
  private int[] _ProductCostNum;
  [SerializeField]
  private int _LimitNum;
  [SerializeField]
  private int _UpGradeLimitLv;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Level => this._Level;

  public int[] ProductCostLv => this._ProductCostLv;

  public int[] ProductCostNum => this._ProductCostNum;

  public int LimitNum => this._LimitNum;

  public int UpGradeLimitLv => this._UpGradeLimitLv;

  public override void OnAfterSerialized()
  {
  }
}
