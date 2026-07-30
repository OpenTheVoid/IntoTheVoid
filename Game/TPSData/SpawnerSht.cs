// Decompiled with JetBrains decompiler
// Type: TPSData.SpawnerSht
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
public class SpawnerSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private SpawnerType _SpawnerType;
  [SerializeField]
  private int _Credit;
  [SerializeField]
  private int[] _FarEnemyRange;
  [SerializeField]
  private int _FarEnemyWaveDiameter;
  [SerializeField]
  private float[] _TimeInterval;
  [SerializeField]
  private float[] _CountInterval;
  [SerializeField]
  private SpawnerIncident[] _IncidentJudge;
  [SerializeField]
  private float[] _SpawnInterval;
  [SerializeField]
  private float[] _StartDelay;
  [SerializeField]
  private int _StartCondition;

  public int ID => this._ID;

  public string Name => this._Name;

  public SpawnerType SpawnerType => this._SpawnerType;

  public int Credit => this._Credit;

  public int[] FarEnemyRange => this._FarEnemyRange;

  public int FarEnemyWaveDiameter => this._FarEnemyWaveDiameter;

  public float[] TimeInterval => this._TimeInterval;

  public float[] CountInterval => this._CountInterval;

  public SpawnerIncident[] IncidentJudge => this._IncidentJudge;

  public float[] SpawnInterval => this._SpawnInterval;

  public float[] StartDelay => this._StartDelay;

  public int StartCondition => this._StartCondition;

  public override void OnAfterSerialized()
  {
  }
}
