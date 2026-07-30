// Decompiled with JetBrains decompiler
// Type: TPSData.ExpansionSht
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
public class ExpansionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private string _OpenTime;
  [SerializeField]
  private string _StartTime;
  [SerializeField]
  private string _EndTime;
  [SerializeField]
  private string _CloseTime;
  [SerializeField]
  private int _DetailPrefab;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _LinkID;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Icon => this._Icon;

  public string OpenTime => this._OpenTime;

  public string StartTime => this._StartTime;

  public string EndTime => this._EndTime;

  public string CloseTime => this._CloseTime;

  public int DetailPrefab => this._DetailPrefab;

  public int ShowName => this._ShowName;

  public int LinkID => this._LinkID;

  public override void OnAfterSerialized()
  {
  }
}
