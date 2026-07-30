// Decompiled with JetBrains decompiler
// Type: TPSData.BattlePassRankSht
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
public class BattlePassRankSht : EERowData
{
  [SerializeField]
  private int _BattlePassRank;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _BattlePass;
  [SerializeField]
  private int _TotalBattlePass;
  [SerializeField]
  private int[] _UnlockReward;
  [SerializeField]
  private int[] _RewardAmount;
  [SerializeField]
  private int[] _UnlockRewardL;
  [SerializeField]
  private int[] _RewardLAmount;

  public int BattlePassRank => this._BattlePassRank;

  public string Name => this._Name;

  public int BattlePass => this._BattlePass;

  public int TotalBattlePass => this._TotalBattlePass;

  public int[] UnlockReward => this._UnlockReward;

  public int[] RewardAmount => this._RewardAmount;

  public int[] UnlockRewardL => this._UnlockRewardL;

  public int[] RewardLAmount => this._RewardLAmount;

  public override void OnAfterSerialized()
  {
  }
}
