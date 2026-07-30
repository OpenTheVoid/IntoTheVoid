// Decompiled with JetBrains decompiler
// Type: TPSData.FilterConfigSht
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
public class FilterConfigSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private TPSData.FilterType[] _FilterType;
  [SerializeField]
  private ModType[] _WeaponType;
  [SerializeField]
  private int[] _Rare;
  [SerializeField]
  private int[] _MaxRank;
  [SerializeField]
  private TPSData.PolarityType[] _PolarityType;
  [SerializeField]
  private TPSData.ItemCategory[] _ItemCategory;
  [SerializeField]
  private TPSData.SupportGroup[] _SupportGroup;
  [SerializeField]
  private int[] _CurrentChest;
  [SerializeField]
  private TPSData.ChestFilter[] _ChestFilter;
  [SerializeField]
  private TPSData.ModCategory[] _ModCategory;
  [SerializeField]
  private int[] _CharacterGroup;

  public int ID => this._ID;

  public string Name => this._Name;

  public TPSData.FilterType[] FilterType => this._FilterType;

  public ModType[] WeaponType => this._WeaponType;

  public int[] Rare => this._Rare;

  public int[] MaxRank => this._MaxRank;

  public TPSData.PolarityType[] PolarityType => this._PolarityType;

  public TPSData.ItemCategory[] ItemCategory => this._ItemCategory;

  public TPSData.SupportGroup[] SupportGroup => this._SupportGroup;

  public int[] CurrentChest => this._CurrentChest;

  public TPSData.ChestFilter[] ChestFilter => this._ChestFilter;

  public TPSData.ModCategory[] ModCategory => this._ModCategory;

  public int[] CharacterGroup => this._CharacterGroup;

  public override void OnAfterSerialized()
  {
  }
}
