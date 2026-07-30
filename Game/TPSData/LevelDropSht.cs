// Decompiled with JetBrains decompiler
// Type: TPSData.LevelDropSht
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
public class LevelDropSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _PunyPool;
  [SerializeField]
  private float[] _PunyRate;
  [SerializeField]
  private int[] _PunyAmount;
  [SerializeField]
  private int _OrdinaryPool;
  [SerializeField]
  private float[] _OrdinaryRate;
  [SerializeField]
  private int[] _OrdinaryAmount;
  [SerializeField]
  private int _ElitePool;
  [SerializeField]
  private float[] _EliteRate;
  [SerializeField]
  private int[] _EliteAmount;
  [SerializeField]
  private int _EpicPool;
  [SerializeField]
  private float[] _EpicRate;
  [SerializeField]
  private int[] _EpicAmount;
  [SerializeField]
  private int _SpecialEnm1;
  [SerializeField]
  private int _Enm1Pool;
  [SerializeField]
  private float[] _Enm1Rate;
  [SerializeField]
  private int[] _Enm1Amount;
  [SerializeField]
  private int _SpecialEnm2;
  [SerializeField]
  private int _Enm2Pool;
  [SerializeField]
  private float[] _Enm2Rate;
  [SerializeField]
  private int[] _Enm2Amount;
  [SerializeField]
  private int _SpecialEnm3;
  [SerializeField]
  private int _Enm3Pool;
  [SerializeField]
  private float[] _Enm3Rate;
  [SerializeField]
  private int[] _Enm3Amount;
  [SerializeField]
  private int _SpecialEnm4;
  [SerializeField]
  private int _Enm4Pool;
  [SerializeField]
  private float[] _Enm4Rate;
  [SerializeField]
  private int[] _Enm4Amount;
  [SerializeField]
  private int _SpecialEnm5;
  [SerializeField]
  private int _Enm5Pool;
  [SerializeField]
  private float[] _Enm5Rate;
  [SerializeField]
  private int[] _Enm5Amount;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int PunyPool => this._PunyPool;

  public float[] PunyRate => this._PunyRate;

  public int[] PunyAmount => this._PunyAmount;

  public int OrdinaryPool => this._OrdinaryPool;

  public float[] OrdinaryRate => this._OrdinaryRate;

  public int[] OrdinaryAmount => this._OrdinaryAmount;

  public int ElitePool => this._ElitePool;

  public float[] EliteRate => this._EliteRate;

  public int[] EliteAmount => this._EliteAmount;

  public int EpicPool => this._EpicPool;

  public float[] EpicRate => this._EpicRate;

  public int[] EpicAmount => this._EpicAmount;

  public int SpecialEnm1 => this._SpecialEnm1;

  public int Enm1Pool => this._Enm1Pool;

  public float[] Enm1Rate => this._Enm1Rate;

  public int[] Enm1Amount => this._Enm1Amount;

  public int SpecialEnm2 => this._SpecialEnm2;

  public int Enm2Pool => this._Enm2Pool;

  public float[] Enm2Rate => this._Enm2Rate;

  public int[] Enm2Amount => this._Enm2Amount;

  public int SpecialEnm3 => this._SpecialEnm3;

  public int Enm3Pool => this._Enm3Pool;

  public float[] Enm3Rate => this._Enm3Rate;

  public int[] Enm3Amount => this._Enm3Amount;

  public int SpecialEnm4 => this._SpecialEnm4;

  public int Enm4Pool => this._Enm4Pool;

  public float[] Enm4Rate => this._Enm4Rate;

  public int[] Enm4Amount => this._Enm4Amount;

  public int SpecialEnm5 => this._SpecialEnm5;

  public int Enm5Pool => this._Enm5Pool;

  public float[] Enm5Rate => this._Enm5Rate;

  public int[] Enm5Amount => this._Enm5Amount;

  public override void OnAfterSerialized()
  {
  }
}
