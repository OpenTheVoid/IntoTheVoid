// Decompiled with JetBrains decompiler
// Type: TPSData.PetIncubationRankSht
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
public class PetIncubationRankSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Des;
  [SerializeField]
  private int[] _InputItems;
  [SerializeField]
  private int[] _InputAmount;
  [SerializeField]
  private int _CraftCurrency;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _Time;

  public int ID => this._ID;

  public string Des => this._Des;

  public int[] InputItems => this._InputItems;

  public int[] InputAmount => this._InputAmount;

  public int CraftCurrency => this._CraftCurrency;

  public string Describe => LanguageManager.GetText(this._Describe);

  public int Time => this._Time;

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
