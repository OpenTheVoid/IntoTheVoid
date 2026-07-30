// Decompiled with JetBrains decompiler
// Type: TPSData.QuestCloudSht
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
public class QuestCloudSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Rare;
  [SerializeField]
  private QuestType _QuestType;
  [SerializeField]
  private int _WithVictory;
  [SerializeField]
  private int _StartCondition;
  [SerializeField]
  private int _FinishCondition;
  [SerializeField]
  private int[] _LevelFinishCondition;
  [SerializeField]
  private int[] _StepLines;
  [SerializeField]
  private int[] _DefaultShowLines;
  [SerializeField]
  private int _PlayTimes;
  [SerializeField]
  private int _Show;
  [SerializeField]
  private int[] _QuestAction;
  [SerializeField]
  private int[] _InvalidAction;
  [SerializeField]
  private int _IsAutoRewarding;
  [SerializeField]
  private int[] _QuestReward;
  [SerializeField]
  private WaveType _WaveType;
  [SerializeField]
  private int[] _Goto;
  [SerializeField]
  private int[] _OpenPool;
  [SerializeField]
  private int _LinkNodeID;
  [SerializeField]
  private int _ShowQuestStart;
  [SerializeField]
  private int _ContractShowCity;
  [SerializeField]
  private int[] _OpenLevel;
  [SerializeField]
  private int[] _CloseLevel;
  [SerializeField]
  private int[] _LinkJunctionLevel;
  [SerializeField]
  private int _SystemFlow;
  [SerializeField]
  private int[] _UnlockSystemBtn;
  [SerializeField]
  private int _LinkAchieveID;
  [SerializeField]
  private int _LinkEventNoobBook;
  [SerializeField]
  private int _Server;
  [SerializeField]
  private int[] _LocalQuestTag;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _RandomGoto;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Rare => this._Rare;

  public QuestType QuestType => this._QuestType;

  public int WithVictory => this._WithVictory;

  public int StartCondition => this._StartCondition;

  public int FinishCondition => this._FinishCondition;

  public int[] LevelFinishCondition => this._LevelFinishCondition;

  public int[] StepLines => this._StepLines;

  public int[] DefaultShowLines => this._DefaultShowLines;

  public int PlayTimes => this._PlayTimes;

  public int Show => this._Show;

  public int[] QuestAction => this._QuestAction;

  public int[] InvalidAction => this._InvalidAction;

  public int IsAutoRewarding => this._IsAutoRewarding;

  public int[] QuestReward => this._QuestReward;

  public WaveType WaveType => this._WaveType;

  public int[] Goto => this._Goto;

  public int[] OpenPool => this._OpenPool;

  public int LinkNodeID => this._LinkNodeID;

  public int ShowQuestStart => this._ShowQuestStart;

  public int ContractShowCity => this._ContractShowCity;

  public int[] OpenLevel => this._OpenLevel;

  public int[] CloseLevel => this._CloseLevel;

  public int[] LinkJunctionLevel => this._LinkJunctionLevel;

  public int SystemFlow => this._SystemFlow;

  public int[] UnlockSystemBtn => this._UnlockSystemBtn;

  public int LinkAchieveID => this._LinkAchieveID;

  public int LinkEventNoobBook => this._LinkEventNoobBook;

  public int Server => this._Server;

  public int[] LocalQuestTag => this._LocalQuestTag;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public int Icon => this._Icon;

  public int RandomGoto => this._RandomGoto;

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
