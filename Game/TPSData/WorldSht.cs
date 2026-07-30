// Decompiled with JetBrains decompiler
// Type: TPSData.WorldSht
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
public class WorldSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _MaxLevel;
  [SerializeField]
  private int[] _WorldExp;
  [SerializeField]
  private int[] _EnmLevel;
  [SerializeField]
  private int[] _GateEntity;
  [SerializeField]
  private int[] _NotGateEntity;
  [SerializeField]
  private int[] _Maps;
  [SerializeField]
  private int[] _AreaNormalSpawner;
  [SerializeField]
  private int[] _AreaRareSpawner;
  [SerializeField]
  private int[] _AreaUniqueSpawner;
  [SerializeField]
  private int[] _AreaShopSpawner;
  [SerializeField]
  private int[] _AreaTrapSpawner;
  [SerializeField]
  private int[] _AreaTrap1Spawner;
  [SerializeField]
  private int[] _AreaTrap2Spawner;
  [SerializeField]
  private int _ShowName;

  public int ID => this._ID;

  public string Name => this._Name;

  public int MaxLevel => this._MaxLevel;

  public int[] WorldExp => this._WorldExp;

  public int[] EnmLevel => this._EnmLevel;

  public int[] GateEntity => this._GateEntity;

  public int[] NotGateEntity => this._NotGateEntity;

  public int[] Maps => this._Maps;

  public int[] AreaNormalSpawner => this._AreaNormalSpawner;

  public int[] AreaRareSpawner => this._AreaRareSpawner;

  public int[] AreaUniqueSpawner => this._AreaUniqueSpawner;

  public int[] AreaShopSpawner => this._AreaShopSpawner;

  public int[] AreaTrapSpawner => this._AreaTrapSpawner;

  public int[] AreaTrap1Spawner => this._AreaTrap1Spawner;

  public int[] AreaTrap2Spawner => this._AreaTrap2Spawner;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
