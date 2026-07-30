// Decompiled with JetBrains decompiler
// Type: TPSData.HandBookDungeonSht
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
public class HandBookDungeonSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ShowSeq;
  [SerializeField]
  private DungeonType _DungeonType;
  [SerializeField]
  private DungeonStyle _DungeonStyle;
  [SerializeField]
  private int[] _SubLevelID;
  [SerializeField]
  private int _ShowIcon;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _LevelDescribe;
  [SerializeField]
  private int[] _ModeDescribe;
  [SerializeField]
  private DungeonAlternateType _DungeonAlternateType;
  [SerializeField]
  private int[] _BaseItemDrop;
  [SerializeField]
  private int _DungeonTypeImage;
  [SerializeField]
  private int _LevelImage;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ShowSeq => this._ShowSeq;

  public DungeonType DungeonType => this._DungeonType;

  public DungeonStyle DungeonStyle => this._DungeonStyle;

  public int[] SubLevelID => this._SubLevelID;

  public int ShowIcon => this._ShowIcon;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string LevelDescribe => LanguageManager.GetText(this._LevelDescribe);

  public int[] ModeDescribe => this._ModeDescribe;

  public DungeonAlternateType DungeonAlternateType => this._DungeonAlternateType;

  public int[] BaseItemDrop => this._BaseItemDrop;

  public int DungeonTypeImage => this._DungeonTypeImage;

  public int LevelImage => this._LevelImage;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetLevelDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._LevelDescribe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
