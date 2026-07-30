// Decompiled with JetBrains decompiler
// Type: TPSData.MonthlyCheckSht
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
public class MonthlyCheckSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _Items;
  [SerializeField]
  private int[] _Amount;
  [SerializeField]
  private int _ShowName;

  public int ID => this._ID;

  public string Name => this._Name;

  public int[] Items => this._Items;

  public int[] Amount => this._Amount;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
