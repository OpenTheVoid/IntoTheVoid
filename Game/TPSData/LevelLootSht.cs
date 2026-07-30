// Decompiled with JetBrains decompiler
// Type: TPSData.LevelLootSht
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
public class LevelLootSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private LevelLootType _LevelLootType;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int[] _LevelCard;
  [SerializeField]
  private int[] _RelicPool;
  [SerializeField]
  private int[] _LootCount;
  [SerializeField]
  private int _LinkEntity;
  [SerializeField]
  private int _Compensation;
  [SerializeField]
  private int _ConditionPoints;
  [SerializeField]
  private int _Weight;
  [SerializeField]
  private int _Max;
  [SerializeField]
  private int _Min;
  [SerializeField]
  private int _Priority;

  public int ID => this._ID;

  public string Name => this._Name;

  public LevelLootType LevelLootType => this._LevelLootType;

  public int Icon => this._Icon;

  public int[] LevelCard => this._LevelCard;

  public int[] RelicPool => this._RelicPool;

  public int[] LootCount => this._LootCount;

  public int LinkEntity => this._LinkEntity;

  public int Compensation => this._Compensation;

  public int ConditionPoints => this._ConditionPoints;

  public int Weight => this._Weight;

  public int Max => this._Max;

  public int Min => this._Min;

  public int Priority => this._Priority;

  public override void OnAfterSerialized()
  {
  }
}
