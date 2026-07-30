// Decompiled with JetBrains decompiler
// Type: TPSData.AllChangeListSht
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
public class AllChangeListSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private FixMode _FixMode;
  [SerializeField]
  private int _Val1;
  [SerializeField]
  private int _Val2;
  [SerializeField]
  private int _Val3;

  public int ID => this._ID;

  public string Name => this._Name;

  public FixMode FixMode => this._FixMode;

  public int Val1 => this._Val1;

  public int Val2 => this._Val2;

  public int Val3 => this._Val3;

  public override void OnAfterSerialized()
  {
  }
}
