// Decompiled with JetBrains decompiler
// Type: TPSData.ProductionFactorySht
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
public class ProductionFactorySht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Level;
  [SerializeField]
  private int _UnlockRRLv;
  [SerializeField]
  private int[] _DeviceProductLimit;
  [SerializeField]
  private int _MaxLimitNum;
  [SerializeField]
  private int _RRLevel;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Level => this._Level;

  public int UnlockRRLv => this._UnlockRRLv;

  public int[] DeviceProductLimit => this._DeviceProductLimit;

  public int MaxLimitNum => this._MaxLimitNum;

  public int RRLevel => this._RRLevel;

  public override void OnAfterSerialized()
  {
  }
}
