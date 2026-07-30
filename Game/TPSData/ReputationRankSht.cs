// Decompiled with JetBrains decompiler
// Type: TPSData.ReputationRankSht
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
public class ReputationRankSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private ReputationType _ReputationType;
  [SerializeField]
  private int _ReputationRank;
  [SerializeField]
  private int _ReputationExp;
  [SerializeField]
  private int _NeedGold;
  [SerializeField]
  private int[] _NeedItem;
  [SerializeField]
  private int[] _NeedAmount;
  [SerializeField]
  private int _MaxDailyReputationBase;
  [SerializeField]
  private int[] _Reward;
  [SerializeField]
  private int[] _RewardAmount;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _BGIcon;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int[] _City;

  public int ID => this._ID;

  public ReputationType ReputationType => this._ReputationType;

  public int ReputationRank => this._ReputationRank;

  public int ReputationExp => this._ReputationExp;

  public int NeedGold => this._NeedGold;

  public int[] NeedItem => this._NeedItem;

  public int[] NeedAmount => this._NeedAmount;

  public int MaxDailyReputationBase => this._MaxDailyReputationBase;

  public int[] Reward => this._Reward;

  public int[] RewardAmount => this._RewardAmount;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public int BGIcon => this._BGIcon;

  public int Icon => this._Icon;

  public int[] City => this._City;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
