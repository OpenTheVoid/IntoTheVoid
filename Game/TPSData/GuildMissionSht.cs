// Decompiled with JetBrains decompiler
// Type: TPSData.GuildMissionSht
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
public class GuildMissionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _MissionType;
  [SerializeField]
  private AchieveCompleteType _CategoryType;
  [SerializeField]
  private GuildMissionTag _LinkTag;
  [SerializeField]
  private int _LinkQuestID;
  [SerializeField]
  private int _Count;
  [SerializeField]
  private int[] _RewardCurrency;
  [SerializeField]
  private int[] _CurrencyNum;
  [SerializeField]
  private int _RewardPoint;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _GroupMission;
  [SerializeField]
  private ItemInteractive _GoTo;
  [SerializeField]
  private int _GoToParam;

  public int ID => this._ID;

  public string Name => this._Name;

  public int MissionType => this._MissionType;

  public AchieveCompleteType CategoryType => this._CategoryType;

  public GuildMissionTag LinkTag => this._LinkTag;

  public int LinkQuestID => this._LinkQuestID;

  public int Count => this._Count;

  public int[] RewardCurrency => this._RewardCurrency;

  public int[] CurrencyNum => this._CurrencyNum;

  public int RewardPoint => this._RewardPoint;

  public string ShowName => LanguageManager.GetText(this._ShowName);

  public int GroupMission => this._GroupMission;

  public ItemInteractive GoTo => this._GoTo;

  public int GoToParam => this._GoToParam;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetText(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
