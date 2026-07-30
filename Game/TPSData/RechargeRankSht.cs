// Decompiled with JetBrains decompiler
// Type: TPSData.RechargeRankSht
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
public class RechargeRankSht : EERowData
{
  [SerializeField]
  private int _RechargeRank;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _RechargeEXP;
  [SerializeField]
  private int _TotalRechargeRank;
  [SerializeField]
  private int[] _UnlockReward;
  [SerializeField]
  private int[] _UnlockRewardData;

  public int RechargeRank => this._RechargeRank;

  public string Name => this._Name;

  public int RechargeEXP => this._RechargeEXP;

  public int TotalRechargeRank => this._TotalRechargeRank;

  public int[] UnlockReward => this._UnlockReward;

  public int[] UnlockRewardData => this._UnlockRewardData;

  public override void OnAfterSerialized()
  {
  }
}
