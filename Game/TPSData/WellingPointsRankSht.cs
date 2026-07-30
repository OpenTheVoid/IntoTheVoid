// Decompiled with JetBrains decompiler
// Type: TPSData.WellingPointsRankSht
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
public class WellingPointsRankSht : EERowData
{
  [SerializeField]
  private int _WellingPointsRank;
  [SerializeField]
  private int _WellingtonPoints;
  [SerializeField]
  private int _TotalPoints;
  [SerializeField]
  private int[] _RewardItem;
  [SerializeField]
  private int[] _RewardItemAmount;

  public int WellingPointsRank => this._WellingPointsRank;

  public int WellingtonPoints => this._WellingtonPoints;

  public int TotalPoints => this._TotalPoints;

  public int[] RewardItem => this._RewardItem;

  public int[] RewardItemAmount => this._RewardItemAmount;

  public override void OnAfterSerialized()
  {
  }
}
