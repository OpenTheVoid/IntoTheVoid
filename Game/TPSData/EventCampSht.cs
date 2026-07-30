// Decompiled with JetBrains decompiler
// Type: TPSData.EventCampSht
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
public class EventCampSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _EventID;
  [SerializeField]
  private int _StageID;
  [SerializeField]
  private int _RRLimit;
  [SerializeField]
  private int _NodeID;
  [SerializeField]
  private int _DonatRewardLimit;
  [SerializeField]
  private int[] _DonateJoinReward;
  [SerializeField]
  private int[] _DonateRewardAmount;
  [SerializeField]
  private LandMarkType _LandMarkType;
  [SerializeField]
  private int[] _ResultReward;
  [SerializeField]
  private int[] _RewardAmount;
  [SerializeField]
  private int _IconResID;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;

  public int ID => this._ID;

  public string Name => this._Name;

  public int EventID => this._EventID;

  public int StageID => this._StageID;

  public int RRLimit => this._RRLimit;

  public int NodeID => this._NodeID;

  public int DonatRewardLimit => this._DonatRewardLimit;

  public int[] DonateJoinReward => this._DonateJoinReward;

  public int[] DonateRewardAmount => this._DonateRewardAmount;

  public LandMarkType LandMarkType => this._LandMarkType;

  public int[] ResultReward => this._ResultReward;

  public int[] RewardAmount => this._RewardAmount;

  public int IconResID => this._IconResID;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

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
