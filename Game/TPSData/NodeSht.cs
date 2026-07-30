// Decompiled with JetBrains decompiler
// Type: TPSData.NodeSht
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
public class NodeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _City;
  [SerializeField]
  private int[] _StoryLevel;
  [SerializeField]
  private int _HaveDifficultyIf;
  [SerializeField]
  private int[] _NormalLevel;
  [SerializeField]
  private int[] _HardLevel;
  [SerializeField]
  private int[] _QuestNormalLevel;
  [SerializeField]
  private int _SpecialLevel;
  [SerializeField]
  private int _HardSpecialLevel;
  [SerializeField]
  private int _OverrideLevel;
  [SerializeField]
  private int _HardOverrideLevel;
  [SerializeField]
  private int _OnlineOverrideLevel;
  [SerializeField]
  private int _HardOnlineOverrideLevel;
  [SerializeField]
  private int _ParadoxLevel;
  [SerializeField]
  private int _JunctionLevel;
  [SerializeField]
  private int _HardJunctionLevel;
  [SerializeField]
  private int[] _OnlineLevel;
  [SerializeField]
  private int[] _HardOnlineLevel;
  [SerializeField]
  private int _OnlineSpecialLevel;
  [SerializeField]
  private int _HardOnlineSpecialLevel;
  [SerializeField]
  private int _OnlineParadoxLevel;
  [SerializeField]
  private int[] _RewardLevel;
  [SerializeField]
  private int[] _OnlineRewardLevel;
  [SerializeField]
  private int[] _SortieLevel;
  [SerializeField]
  private int[] _OnlineSortieLevel;
  [SerializeField]
  private int[] _NightmareLevel;
  [SerializeField]
  private int[] _OnlineNightmareLevel;
  [SerializeField]
  private int[] _ArbitrationLevel;
  [SerializeField]
  private int[] _OnlineArbitrationLevel;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int[] _Adjoining;
  [SerializeField]
  private int _NodeNumber;
  [SerializeField]
  private int[] _CollectableInteraction;
  [SerializeField]
  private int[] _DayPetPool;
  [SerializeField]
  private int[] _NightPetPool;

  public int ID => this._ID;

  public string Name => this._Name;

  public int City => this._City;

  public int[] StoryLevel => this._StoryLevel;

  public int HaveDifficultyIf => this._HaveDifficultyIf;

  public int[] NormalLevel => this._NormalLevel;

  public int[] HardLevel => this._HardLevel;

  public int[] QuestNormalLevel => this._QuestNormalLevel;

  public int SpecialLevel => this._SpecialLevel;

  public int HardSpecialLevel => this._HardSpecialLevel;

  public int OverrideLevel => this._OverrideLevel;

  public int HardOverrideLevel => this._HardOverrideLevel;

  public int OnlineOverrideLevel => this._OnlineOverrideLevel;

  public int HardOnlineOverrideLevel => this._HardOnlineOverrideLevel;

  public int ParadoxLevel => this._ParadoxLevel;

  public int JunctionLevel => this._JunctionLevel;

  public int HardJunctionLevel => this._HardJunctionLevel;

  public int[] OnlineLevel => this._OnlineLevel;

  public int[] HardOnlineLevel => this._HardOnlineLevel;

  public int OnlineSpecialLevel => this._OnlineSpecialLevel;

  public int HardOnlineSpecialLevel => this._HardOnlineSpecialLevel;

  public int OnlineParadoxLevel => this._OnlineParadoxLevel;

  public int[] RewardLevel => this._RewardLevel;

  public int[] OnlineRewardLevel => this._OnlineRewardLevel;

  public int[] SortieLevel => this._SortieLevel;

  public int[] OnlineSortieLevel => this._OnlineSortieLevel;

  public int[] NightmareLevel => this._NightmareLevel;

  public int[] OnlineNightmareLevel => this._OnlineNightmareLevel;

  public int[] ArbitrationLevel => this._ArbitrationLevel;

  public int[] OnlineArbitrationLevel => this._OnlineArbitrationLevel;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public int[] Adjoining => this._Adjoining;

  public int NodeNumber => this._NodeNumber;

  public int[] CollectableInteraction => this._CollectableInteraction;

  public int[] DayPetPool => this._DayPetPool;

  public int[] NightPetPool => this._NightPetPool;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
