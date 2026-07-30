// Decompiled with JetBrains decompiler
// Type: TPSData.EnemyLootSht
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
public class EnemyLootSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _OrdinaryCount;
  [SerializeField]
  private int _EliteCount;
  [SerializeField]
  private int _EpicCount;
  [SerializeField]
  private int _PunyCount;
  [SerializeField]
  private int _ChestCount;
  [SerializeField]
  private int _linkEnemySet;
  [SerializeField]
  private int _LinkEnemyGroup;

  public int ID => this._ID;

  public string Name => this._Name;

  public int OrdinaryCount => this._OrdinaryCount;

  public int EliteCount => this._EliteCount;

  public int EpicCount => this._EpicCount;

  public int PunyCount => this._PunyCount;

  public int ChestCount => this._ChestCount;

  public int linkEnemySet => this._linkEnemySet;

  public int LinkEnemyGroup => this._LinkEnemyGroup;

  public override void OnAfterSerialized()
  {
  }
}
