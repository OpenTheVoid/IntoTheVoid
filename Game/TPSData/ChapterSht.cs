// Decompiled with JetBrains decompiler
// Type: TPSData.ChapterSht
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
public class ChapterSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ChapterType _ChapterType;
  [SerializeField]
  private ResourcesType _ResourcesType;
  [SerializeField]
  private int _Show;
  [SerializeField]
  private int _LevelNumber;
  [SerializeField]
  private int[] _LevelItem;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;

  public int ID => this._ID;

  public string Name => this._Name;

  public ChapterType ChapterType => this._ChapterType;

  public ResourcesType ResourcesType => this._ResourcesType;

  public int Show => this._Show;

  public int LevelNumber => this._LevelNumber;

  public int[] LevelItem => this._LevelItem;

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
