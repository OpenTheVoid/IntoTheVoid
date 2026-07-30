// Decompiled with JetBrains decompiler
// Type: TPSData.LandMarkSht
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
public class LandMarkSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private LandMarkType _LandMarkType;
  [SerializeField]
  private int _Rank;
  [SerializeField]
  private int _Value;
  [SerializeField]
  private int _TotalValue;
  [SerializeField]
  private int _EventID;
  [SerializeField]
  private int _StageID;
  [SerializeField]
  private int[] _Rewards;
  [SerializeField]
  private int[] _RewardsNum;

  public int ID => this._ID;

  public LandMarkType LandMarkType => this._LandMarkType;

  public int Rank => this._Rank;

  public int Value => this._Value;

  public int TotalValue => this._TotalValue;

  public int EventID => this._EventID;

  public int StageID => this._StageID;

  public int[] Rewards => this._Rewards;

  public int[] RewardsNum => this._RewardsNum;

  public override void OnAfterSerialized()
  {
  }
}
