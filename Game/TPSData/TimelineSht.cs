// Decompiled with JetBrains decompiler
// Type: TPSData.TimelineSht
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
public class TimelineSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private TimelineType _TimelineType;
  [SerializeField]
  private int _LinkPrefab;
  [SerializeField]
  private int[] _LinkTimeline;
  [SerializeField]
  private int _IsTemplate;
  [SerializeField]
  private int _LocationTrack_Clip;
  [SerializeField]
  private int _ShowAreaName;
  [SerializeField]
  private int _ShowRoomName;
  [SerializeField]
  private int _IsStoy;
  [SerializeField]
  private int _IsInside;

  public int ID => this._ID;

  public string Name => this._Name;

  public TimelineType TimelineType => this._TimelineType;

  public int LinkPrefab => this._LinkPrefab;

  public int[] LinkTimeline => this._LinkTimeline;

  public int IsTemplate => this._IsTemplate;

  public int LocationTrack_Clip => this._LocationTrack_Clip;

  public int ShowAreaName => this._ShowAreaName;

  public int ShowRoomName => this._ShowRoomName;

  public int IsStoy => this._IsStoy;

  public int IsInside => this._IsInside;

  public override void OnAfterSerialized()
  {
  }
}
