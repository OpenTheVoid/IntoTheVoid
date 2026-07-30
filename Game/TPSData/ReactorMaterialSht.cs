// Decompiled with JetBrains decompiler
// Type: TPSData.ReactorMaterialSht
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
public class ReactorMaterialSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _RequiredPower;
  [SerializeField]
  private float _ProductionSpeed;
  [SerializeField]
  private int _BasicCap;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ItemID => this._ItemID;

  public int RequiredPower => this._RequiredPower;

  public float ProductionSpeed => this._ProductionSpeed;

  public int BasicCap => this._BasicCap;

  public override void OnAfterSerialized()
  {
  }
}
