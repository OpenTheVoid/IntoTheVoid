// Decompiled with JetBrains decompiler
// Type: TPSData.EnemyDropRateSht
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
public class EnemyDropRateSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _BlueprintDropPool;
  [SerializeField]
  private int _BlueprintDropRate;
  [SerializeField]
  private int _MaterialDropPool;
  [SerializeField]
  private int _MaterialDropRate;
  [SerializeField]
  private int _ModDropPool;
  [SerializeField]
  private int _ModDropRate;
  [SerializeField]
  private int _GoldDropPool;
  [SerializeField]
  private int _GoldDropRate;
  [SerializeField]
  private int _StackDropPool;
  [SerializeField]
  private int _StackDropRate;
  [SerializeField]
  private int _OthersDropPool;
  [SerializeField]
  private int _OthersDropRate;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int BlueprintDropPool => this._BlueprintDropPool;

  public int BlueprintDropRate => this._BlueprintDropRate;

  public int MaterialDropPool => this._MaterialDropPool;

  public int MaterialDropRate => this._MaterialDropRate;

  public int ModDropPool => this._ModDropPool;

  public int ModDropRate => this._ModDropRate;

  public int GoldDropPool => this._GoldDropPool;

  public int GoldDropRate => this._GoldDropRate;

  public int StackDropPool => this._StackDropPool;

  public int StackDropRate => this._StackDropRate;

  public int OthersDropPool => this._OthersDropPool;

  public int OthersDropRate => this._OthersDropRate;

  public override void OnAfterSerialized()
  {
  }
}
