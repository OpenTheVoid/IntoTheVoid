// Decompiled with JetBrains decompiler
// Type: TPSData.BattlePassSeasonSht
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
public class BattlePassSeasonSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int[] _UnlockReward;
  [SerializeField]
  private int[] _RewardAmount;
  [SerializeField]
  private int[] _UnlockRewardL;
  [SerializeField]
  private int[] _RewardLAmount;
  [SerializeField]
  private int _BelongPass;
  [SerializeField]
  private int _BelongLevel;

  public int ID => this._ID;

  public int[] UnlockReward => this._UnlockReward;

  public int[] RewardAmount => this._RewardAmount;

  public int[] UnlockRewardL => this._UnlockRewardL;

  public int[] RewardLAmount => this._RewardLAmount;

  public int BelongPass => this._BelongPass;

  public int BelongLevel => this._BelongLevel;

  public override void OnAfterSerialized()
  {
  }
}
