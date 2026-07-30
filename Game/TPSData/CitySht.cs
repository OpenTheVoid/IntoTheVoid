// Decompiled with JetBrains decompiler
// Type: TPSData.CitySht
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
public class CitySht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Sounds;
  [SerializeField]
  private int _Show;
  [SerializeField]
  private int _CityType;
  [SerializeField]
  private int _NodeNumber;
  [SerializeField]
  private int _NormalNodeNumber;
  [SerializeField]
  private int[] _NodeItem;
  [SerializeField]
  private int[] _UnlimitedNode;
  [SerializeField]
  private int _CityLevelID;
  [SerializeField]
  private int[] _OtherNode;
  [SerializeField]
  private int[] _StoryNode;
  [SerializeField]
  private int[] _ChapterData;
  [SerializeField]
  private int[] _LockRequire;
  [SerializeField]
  private int[] _MainQuest;
  [SerializeField]
  private int[] _SideQuest;
  [SerializeField]
  private int[] _CityQuest;
  [SerializeField]
  private int[] _CityExplorationArea;
  [SerializeField]
  private int[] _ExplorationPointReward;
  [SerializeField]
  private int[] _ExplorationPointRequire;
  [SerializeField]
  private int[] _CollectBluePrint;
  [SerializeField]
  private int[] _CollectMod;
  [SerializeField]
  private int[] _CollectBoss;
  [SerializeField]
  private int[] _CityResource;
  [SerializeField]
  private int[] _CityGroup;
  [SerializeField]
  private int[] _EnemyLevel;
  [SerializeField]
  private int _CityNumber;
  [SerializeField]
  private int _CityIcon;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _SubDescribe;
  [SerializeField]
  private string _CityNodePrefabName;
  [SerializeField]
  private int _AreaNameRes;
  [SerializeField]
  private int _CityMapRes;
  [SerializeField]
  private string _IconRes;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Sounds => this._Sounds;

  public int Show => this._Show;

  public int CityType => this._CityType;

  public int NodeNumber => this._NodeNumber;

  public int NormalNodeNumber => this._NormalNodeNumber;

  public int[] NodeItem => this._NodeItem;

  public int[] UnlimitedNode => this._UnlimitedNode;

  public int CityLevelID => this._CityLevelID;

  public int[] OtherNode => this._OtherNode;

  public int[] StoryNode => this._StoryNode;

  public int[] ChapterData => this._ChapterData;

  public int[] LockRequire => this._LockRequire;

  public int[] MainQuest => this._MainQuest;

  public int[] SideQuest => this._SideQuest;

  public int[] CityQuest => this._CityQuest;

  public int[] CityExplorationArea => this._CityExplorationArea;

  public int[] ExplorationPointReward => this._ExplorationPointReward;

  public int[] ExplorationPointRequire => this._ExplorationPointRequire;

  public int[] CollectBluePrint => this._CollectBluePrint;

  public int[] CollectMod => this._CollectMod;

  public int[] CollectBoss => this._CollectBoss;

  public int[] CityResource => this._CityResource;

  public int[] CityGroup => this._CityGroup;

  public int[] EnemyLevel => this._EnemyLevel;

  public int CityNumber => this._CityNumber;

  public int CityIcon => this._CityIcon;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string SubDescribe => LanguageManager.GetSubText(this._SubDescribe);

  public string CityNodePrefabName => this._CityNodePrefabName;

  public int AreaNameRes => this._AreaNameRes;

  public int CityMapRes => this._CityMapRes;

  public string IconRes => this._IconRes;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetSubDescribeLg(params string[] strs)
  {
    return LanguageManager.GetSubText(this._SubDescribe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
