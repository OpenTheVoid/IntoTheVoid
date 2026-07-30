// Decompiled with JetBrains decompiler
// Type: TPSData.ModFactorSht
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
public class ModFactorSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _Rare;
  [SerializeField]
  private int _RareFactor;
  [SerializeField]
  private PolarityType _PolarityType;
  [SerializeField]
  private int _PolarityTypeFactor;
  [SerializeField]
  private ModType _ModType;
  [SerializeField]
  private int _ModTypeFactor;

  public int ID => this._ID;

  public int Rare => this._Rare;

  public int RareFactor => this._RareFactor;

  public PolarityType PolarityType => this._PolarityType;

  public int PolarityTypeFactor => this._PolarityTypeFactor;

  public ModType ModType => this._ModType;

  public int ModTypeFactor => this._ModTypeFactor;

  public override void OnAfterSerialized()
  {
  }
}
