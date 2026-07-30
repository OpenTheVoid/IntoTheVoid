// Decompiled with JetBrains decompiler
// Type: TPSData.QuestPoolSht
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
public class QuestPoolSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Default;
  [SerializeField]
  private QuestCategory _QuestCategory;
  [SerializeField]
  private int _Prerequisite;
  [SerializeField]
  private int[] _Goto;
  [SerializeField]
  private int _UnlockMR;
  [SerializeField]
  private int[] _Line;
  [SerializeField]
  private PoolRule _PoolRule;
  [SerializeField]
  private PoolType _PoolType;
  [SerializeField]
  private int[] _SubItem;
  [SerializeField]
  private int[] _Weight;
  [SerializeField]
  private int[] _Max;
  [SerializeField]
  private int[] _Min;
  [SerializeField]
  private int[] _Priority;
  [SerializeField]
  private int[] _DefaultCount;
  [SerializeField]
  private int _ShowNameID;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _ShowBG;
  [SerializeField]
  private int _ShowTip;
  [SerializeField]
  private int _LinkExplorationTask;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Default => this._Default;

  public QuestCategory QuestCategory => this._QuestCategory;

  public int Prerequisite => this._Prerequisite;

  public int[] Goto => this._Goto;

  public int UnlockMR => this._UnlockMR;

  public int[] Line => this._Line;

  public PoolRule PoolRule => this._PoolRule;

  public PoolType PoolType => this._PoolType;

  public int[] SubItem => this._SubItem;

  public int[] Weight => this._Weight;

  public int[] Max => this._Max;

  public int[] Min => this._Min;

  public int[] Priority => this._Priority;

  public int[] DefaultCount => this._DefaultCount;

  public int ShowNameID => this._ShowNameID;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public int ShowBG => this._ShowBG;

  public int ShowTip => this._ShowTip;

  public int LinkExplorationTask => this._LinkExplorationTask;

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
