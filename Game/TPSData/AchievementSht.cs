// Decompiled with JetBrains decompiler
// Type: TPSData.AchievementSht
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
public class AchievementSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private AchieveCategory _AchieveCategory;
  [SerializeField]
  private AchieveCompleteType _CategoryType;
  [SerializeField]
  private int _Default;
  [SerializeField]
  private int _UnlockMR;
  [SerializeField]
  private int _LinkQuestID;
  [SerializeField]
  private int _LinkQuestPoolID;
  [SerializeField]
  private ProgressType _ProgressType;
  [SerializeField]
  private ActionTag _LinkTag;
  [SerializeField]
  private int _Val1;
  [SerializeField]
  private int _Val2;
  [SerializeField]
  private int _Val3;
  [SerializeField]
  private int _IsHidden;
  [SerializeField]
  private int _MainAchieveID;
  [SerializeField]
  private int _IsProgressShow;
  [SerializeField]
  private int _Count;
  [SerializeField]
  private int[] _Reward;
  [SerializeField]
  private int[] _RewardNum;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;

  public int ID => this._ID;

  public string Name => this._Name;

  public AchieveCategory AchieveCategory => this._AchieveCategory;

  public AchieveCompleteType CategoryType => this._CategoryType;

  public int Default => this._Default;

  public int UnlockMR => this._UnlockMR;

  public int LinkQuestID => this._LinkQuestID;

  public int LinkQuestPoolID => this._LinkQuestPoolID;

  public ProgressType ProgressType => this._ProgressType;

  public ActionTag LinkTag => this._LinkTag;

  public int Val1 => this._Val1;

  public int Val2 => this._Val2;

  public int Val3 => this._Val3;

  public int IsHidden => this._IsHidden;

  public int MainAchieveID => this._MainAchieveID;

  public int IsProgressShow => this._IsProgressShow;

  public int Count => this._Count;

  public int[] Reward => this._Reward;

  public int[] RewardNum => this._RewardNum;

  public int Icon => this._Icon;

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
