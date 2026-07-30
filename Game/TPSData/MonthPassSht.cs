// Decompiled with JetBrains decompiler
// Type: TPSData.MonthPassSht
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
public class MonthPassSht : EERowData
{
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int[] _NowRewardID;
  [SerializeField]
  private int[] _NowRewardAmount;
  [SerializeField]
  private int _LastRewardID;
  [SerializeField]
  private int _LastRewardAmount;
  [SerializeField]
  private int _LastTime;
  [SerializeField]
  private int[] _ShowItemID;
  [SerializeField]
  private int[] _ShowItemAmount;
  [SerializeField]
  private int _OnceDays;
  [SerializeField]
  private int _DaysLimit;

  public int ItemID => this._ItemID;

  public int[] NowRewardID => this._NowRewardID;

  public int[] NowRewardAmount => this._NowRewardAmount;

  public int LastRewardID => this._LastRewardID;

  public int LastRewardAmount => this._LastRewardAmount;

  public int LastTime => this._LastTime;

  public int[] ShowItemID => this._ShowItemID;

  public int[] ShowItemAmount => this._ShowItemAmount;

  public int OnceDays => this._OnceDays;

  public int DaysLimit => this._DaysLimit;

  public override void OnAfterSerialized()
  {
  }
}
