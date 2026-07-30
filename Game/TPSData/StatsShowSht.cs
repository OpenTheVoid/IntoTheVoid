// Decompiled with JetBrains decompiler
// Type: TPSData.StatsShowSht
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
public class StatsShowSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private string _LinkStats;
  [SerializeField]
  private int _IsShow;
  [SerializeField]
  private int _IsTotalShow;
  [SerializeField]
  private StatsCategory _StatsCategory;
  [SerializeField]
  private int _Sequence;
  [SerializeField]
  private int _StatsShowType;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;

  public int ID => this._ID;

  public string Name => this._Name;

  public string LinkStats => this._LinkStats;

  public int IsShow => this._IsShow;

  public int IsTotalShow => this._IsTotalShow;

  public StatsCategory StatsCategory => this._StatsCategory;

  public int Sequence => this._Sequence;

  public int StatsShowType => this._StatsShowType;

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
