// Decompiled with JetBrains decompiler
// Type: TPSData.ReactorLevelSht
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
public class ReactorLevelSht : EERowData
{
  [SerializeField]
  private int _ReactorLevel;
  [SerializeField]
  private int _RoadSRank;
  [SerializeField]
  private int _ReactorCapacity;
  [SerializeField]
  private int _ReactorPower;
  [SerializeField]
  private int _MachineNumber;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _MaterialNumber;

  public int ReactorLevel => this._ReactorLevel;

  public int RoadSRank => this._RoadSRank;

  public int ReactorCapacity => this._ReactorCapacity;

  public int ReactorPower => this._ReactorPower;

  public int MachineNumber => this._MachineNumber;

  public string Name => this._Name;

  public int ItemID => this._ItemID;

  public int MaterialNumber => this._MaterialNumber;

  public override void OnAfterSerialized()
  {
  }
}
