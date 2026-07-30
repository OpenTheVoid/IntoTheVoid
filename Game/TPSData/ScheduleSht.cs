// Decompiled with JetBrains decompiler
// Type: TPSData.ScheduleSht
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
public class ScheduleSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ScheduleType _ScheduleType;
  [SerializeField]
  private int _Available;
  [SerializeField]
  private string _OpenTime;
  [SerializeField]
  private string _StartTime;
  [SerializeField]
  private string _EndTime;
  [SerializeField]
  private string _CloseTime;
  [SerializeField]
  private int _MR;
  [SerializeField]
  private int _Show;
  [SerializeField]
  private ScheduleRunMode _ScheduleRunMode;
  [SerializeField]
  private int[] _RunID;

  public int ID => this._ID;

  public string Name => this._Name;

  public ScheduleType ScheduleType => this._ScheduleType;

  public int Available => this._Available;

  public string OpenTime => this._OpenTime;

  public string StartTime => this._StartTime;

  public string EndTime => this._EndTime;

  public string CloseTime => this._CloseTime;

  public int MR => this._MR;

  public int Show => this._Show;

  public ScheduleRunMode ScheduleRunMode => this._ScheduleRunMode;

  public int[] RunID => this._RunID;

  public override void OnAfterSerialized()
  {
  }
}
