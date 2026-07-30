// Decompiled with JetBrains decompiler
// Type: TPSData.ChestSht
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
public class ChestSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private Currency _CostItem;
  [SerializeField]
  private int _CostValue;
  [SerializeField]
  private int _ResetGachaAmountRare;
  [SerializeField]
  private int[] _GachaAmount;
  [SerializeField]
  private int[] _PoolID;
  [SerializeField]
  private int _SafetyRare;
  [SerializeField]
  private int _SafetyTimes;
  [SerializeField]
  private int _SafetyPool;
  [SerializeField]
  private int _ShowName;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int Icon => this._Icon;

  public Currency CostItem => this._CostItem;

  public int CostValue => this._CostValue;

  public int ResetGachaAmountRare => this._ResetGachaAmountRare;

  public int[] GachaAmount => this._GachaAmount;

  public int[] PoolID => this._PoolID;

  public int SafetyRare => this._SafetyRare;

  public int SafetyTimes => this._SafetyTimes;

  public int SafetyPool => this._SafetyPool;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
