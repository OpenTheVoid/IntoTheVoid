// Decompiled with JetBrains decompiler
// Type: TPSData.GuildCommonSht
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
public class GuildCommonSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private GObjectType _Type;
  [SerializeField]
  private int _CreateItemID;
  [SerializeField]
  private int _CreateItemNum;
  [SerializeField]
  private int _ChangeItemID;
  [SerializeField]
  private int _ChangeItemNum;
  [SerializeField]
  private int _DonateCurrency;
  [SerializeField]
  private int[] _DonateTelLocation;
  [SerializeField]
  private int[] _DonateTelRotation;
  [SerializeField]
  private int[] _StorageTelLocation;
  [SerializeField]
  private int[] _StorageTelRotation;
  [SerializeField]
  private int[] _GuildResourceID;
  [SerializeField]
  private int _SpeedUpCost;
  [SerializeField]
  private int _ReJoinCD;
  [SerializeField]
  private int _LeaderQuestLockID;
  [SerializeField]
  private int _MumberQuestLockID;
  [SerializeField]
  private int _QuestLockTips;
  [SerializeField]
  private int _MaxSubLeaderNum;
  [SerializeField]
  private int _MaxGMNum;
  [SerializeField]
  private int[] _GuildMissionValue;
  [SerializeField]
  private int[] _GuildMissionBox;
  [SerializeField]
  private int[] _GuildMissionLvName;
  [SerializeField]
  private int[] _GuildMissionLvValue;
  [SerializeField]
  private int _GuildMissionIntroID;
  [SerializeField]
  private int _GuildSueDays;
  [SerializeField]
  private int _GuildSueLast;
  [SerializeField]
  private int _GuildActiveTime;
  [SerializeField]
  private int _GuildCurrencyLimit;
  [SerializeField]
  private int _GuildResearchLockID;

  public int ID => this._ID;

  public string Name => this._Name;

  public GObjectType Type => this._Type;

  public int CreateItemID => this._CreateItemID;

  public int CreateItemNum => this._CreateItemNum;

  public int ChangeItemID => this._ChangeItemID;

  public int ChangeItemNum => this._ChangeItemNum;

  public int DonateCurrency => this._DonateCurrency;

  public int[] DonateTelLocation => this._DonateTelLocation;

  public int[] DonateTelRotation => this._DonateTelRotation;

  public int[] StorageTelLocation => this._StorageTelLocation;

  public int[] StorageTelRotation => this._StorageTelRotation;

  public int[] GuildResourceID => this._GuildResourceID;

  public int SpeedUpCost => this._SpeedUpCost;

  public int ReJoinCD => this._ReJoinCD;

  public int LeaderQuestLockID => this._LeaderQuestLockID;

  public int MumberQuestLockID => this._MumberQuestLockID;

  public int QuestLockTips => this._QuestLockTips;

  public int MaxSubLeaderNum => this._MaxSubLeaderNum;

  public int MaxGMNum => this._MaxGMNum;

  public int[] GuildMissionValue => this._GuildMissionValue;

  public int[] GuildMissionBox => this._GuildMissionBox;

  public int[] GuildMissionLvName => this._GuildMissionLvName;

  public int[] GuildMissionLvValue => this._GuildMissionLvValue;

  public int GuildMissionIntroID => this._GuildMissionIntroID;

  public int GuildSueDays => this._GuildSueDays;

  public int GuildSueLast => this._GuildSueLast;

  public int GuildActiveTime => this._GuildActiveTime;

  public int GuildCurrencyLimit => this._GuildCurrencyLimit;

  public int GuildResearchLockID => this._GuildResearchLockID;

  public override void OnAfterSerialized()
  {
  }
}
