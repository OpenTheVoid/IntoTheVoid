// Decompiled with JetBrains decompiler
// Type: TPSData.WheelItemSht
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
public class WheelItemSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Describe;
  [SerializeField]
  private int _Default;
  [SerializeField]
  private ObjectType _ObjectType;
  [SerializeField]
  private int _ObjectID;
  [SerializeField]
  private int _UnlockMR;
  [SerializeField]
  private LimitsType _LimitsType;

  public int ID => this._ID;

  public string Describe => this._Describe;

  public int Default => this._Default;

  public ObjectType ObjectType => this._ObjectType;

  public int ObjectID => this._ObjectID;

  public int UnlockMR => this._UnlockMR;

  public LimitsType LimitsType => this._LimitsType;

  public override void OnAfterSerialized()
  {
  }
}
