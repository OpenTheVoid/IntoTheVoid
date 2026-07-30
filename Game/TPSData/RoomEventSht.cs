// Decompiled with JetBrains decompiler
// Type: TPSData.RoomEventSht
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
public class RoomEventSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private LevelEventType _LevelEventType;
  [SerializeField]
  private TPSData.ConditionPoints[] _ConditionPoints;
  [SerializeField]
  private int _ConditionVal;
  [SerializeField]
  private int _ControllerEntity;
  [SerializeField]
  private ControllerArea _ControllerArea;
  [SerializeField]
  private int _Spawner;
  [SerializeField]
  private int _Pool;
  [SerializeField]
  private int[] _LinkRoom;
  [SerializeField]
  private int[] _EventReward;
  [SerializeField]
  private int _Val_1;
  [SerializeField]
  private int _Val_2;
  [SerializeField]
  private int _Val_3;
  [SerializeField]
  private int _Val_4;

  public int ID => this._ID;

  public string Name => this._Name;

  public LevelEventType LevelEventType => this._LevelEventType;

  public TPSData.ConditionPoints[] ConditionPoints => this._ConditionPoints;

  public int ConditionVal => this._ConditionVal;

  public int ControllerEntity => this._ControllerEntity;

  public ControllerArea ControllerArea => this._ControllerArea;

  public int Spawner => this._Spawner;

  public int Pool => this._Pool;

  public int[] LinkRoom => this._LinkRoom;

  public int[] EventReward => this._EventReward;

  public int Val_1 => this._Val_1;

  public int Val_2 => this._Val_2;

  public int Val_3 => this._Val_3;

  public int Val_4 => this._Val_4;

  public override void OnAfterSerialized()
  {
  }
}
