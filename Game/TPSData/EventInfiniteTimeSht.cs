// Decompiled with JetBrains decompiler
// Type: TPSData.EventInfiniteTimeSht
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
public class EventInfiniteTimeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Avaliable;
  [SerializeField]
  private string _StartTime;
  [SerializeField]
  private string _EndTime;
  [SerializeField]
  private EventInfiniteTimeType _EventInfiniteTimeType;
  [SerializeField]
  private int _EventID;
  [SerializeField]
  private int _StageID;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Avaliable => this._Avaliable;

  public string StartTime => this._StartTime;

  public string EndTime => this._EndTime;

  public EventInfiniteTimeType EventInfiniteTimeType => this._EventInfiniteTimeType;

  public int EventID => this._EventID;

  public int StageID => this._StageID;

  public override void OnAfterSerialized()
  {
  }
}
