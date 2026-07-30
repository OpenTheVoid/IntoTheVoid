// Decompiled with JetBrains decompiler
// Type: TPSData.LevelRewardSht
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
public class LevelRewardSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _RewardRequirement;
  [SerializeField]
  private int _RewardShow;
  [SerializeField]
  private int _FirstReward;
  [SerializeField]
  private int _FollowingReward;

  public int ID => this._ID;

  public string Name => this._Name;

  public int[] RewardRequirement => this._RewardRequirement;

  public int RewardShow => this._RewardShow;

  public int FirstReward => this._FirstReward;

  public int FollowingReward => this._FollowingReward;

  public override void OnAfterSerialized()
  {
  }
}
