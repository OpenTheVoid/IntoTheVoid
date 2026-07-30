// Decompiled with JetBrains decompiler
// Type: TPSData.HandBookActivitySht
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
public class HandBookActivitySht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private AchieveCompleteType _CategoryType;
  [SerializeField]
  private ActionTag _LinkTag;
  [SerializeField]
  private int _Val;
  [SerializeField]
  private int _ActivityReward;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private ItemInteractive _GoTo;
  [SerializeField]
  private int _GoToParam;

  public int ID => this._ID;

  public string Name => this._Name;

  public AchieveCompleteType CategoryType => this._CategoryType;

  public ActionTag LinkTag => this._LinkTag;

  public int Val => this._Val;

  public int ActivityReward => this._ActivityReward;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public ItemInteractive GoTo => this._GoTo;

  public int GoToParam => this._GoToParam;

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
