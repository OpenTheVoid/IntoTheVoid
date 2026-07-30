// Decompiled with JetBrains decompiler
// Type: TPSData.StateSht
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
public class StateSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _UnitID;
  [SerializeField]
  private int _LinkEntity;
  [SerializeField]
  private int[] _Ink;
  [SerializeField]
  private int _AreaIndex;
  [SerializeField]
  private int _PoolFlag;
  [SerializeField]
  private bool _IsActivated;
  [SerializeField]
  private string _ResourceTag;
  [SerializeField]
  private int[] _LinkResID;

  public int ID => this._ID;

  public string Name => this._Name;

  public int UnitID => this._UnitID;

  public int LinkEntity => this._LinkEntity;

  public int[] Ink => this._Ink;

  public int AreaIndex => this._AreaIndex;

  public int PoolFlag => this._PoolFlag;

  public bool IsActivated => this._IsActivated;

  public string ResourceTag => this._ResourceTag;

  public int[] LinkResID => this._LinkResID;

  public override void OnAfterSerialized()
  {
  }
}
