// Decompiled with JetBrains decompiler
// Type: TPSData.SystemBtnSht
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
public class SystemBtnSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _RoadSRank;
  [SerializeField]
  private int _LinkQuest;
  [SerializeField]
  private int _LockUIType;
  [SerializeField]
  private int _Icon2;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _SystemName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _UnlockTip;
  [SerializeField]
  private int _SystemUnitID;
  [SerializeField]
  private int _ShowTip;
  [SerializeField]
  private int _LinkRoadsRank;
  [SerializeField]
  private int _DisableSystem;

  public int ID => this._ID;

  public string Name => this._Name;

  public int RoadSRank => this._RoadSRank;

  public int LinkQuest => this._LinkQuest;

  public int LockUIType => this._LockUIType;

  public int Icon2 => this._Icon2;

  public int Icon => this._Icon;

  public string SystemName => LanguageManager.GetName(this._SystemName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string UnlockTip => LanguageManager.GetName(this._UnlockTip);

  public int SystemUnitID => this._SystemUnitID;

  public int ShowTip => this._ShowTip;

  public int LinkRoadsRank => this._LinkRoadsRank;

  public int DisableSystem => this._DisableSystem;

  public string GetSystemNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._SystemName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetUnlockTipLg(params string[] strs)
  {
    return LanguageManager.GetName(this._UnlockTip, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
