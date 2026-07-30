// Decompiled with JetBrains decompiler
// Type: TPSData.PadButtonLogicSht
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
public class PadButtonLogicSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _SystemBtnID;
  [SerializeField]
  private int _Enabled;
  [SerializeField]
  private PdaSystemBtnType _PdaSystemBtnType;
  [SerializeField]
  private string _PdaBtnName_PC;
  [SerializeField]
  private string _PdaBtnName_M;
  [SerializeField]
  private int _GoWindowID;
  [SerializeField]
  private string _GoWindowName;
  [SerializeField]
  private int _ForbiddenInCity;

  public int ID => this._ID;

  public string Name => this._Name;

  public int SystemBtnID => this._SystemBtnID;

  public int Enabled => this._Enabled;

  public PdaSystemBtnType PdaSystemBtnType => this._PdaSystemBtnType;

  public string PdaBtnName_PC => this._PdaBtnName_PC;

  public string PdaBtnName_M => this._PdaBtnName_M;

  public int GoWindowID => this._GoWindowID;

  public string GoWindowName => this._GoWindowName;

  public int ForbiddenInCity => this._ForbiddenInCity;

  public override void OnAfterSerialized()
  {
  }
}
