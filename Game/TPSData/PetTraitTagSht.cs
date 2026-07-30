// Decompiled with JetBrains decompiler
// Type: TPSData.PetTraitTagSht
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
public class PetTraitTagSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private float _GoldBonus;
  [SerializeField]
  private float _ModStackBonus;
  [SerializeField]
  private float _CmaterialsBonus;
  [SerializeField]
  private float _BmaterialsBonus;
  [SerializeField]
  private float _AmaterialsBonus;
  [SerializeField]
  private float _RivenPointBonus;
  [SerializeField]
  private float _MoodConsumptionBonus;

  public int ID => this._ID;

  public string Name => this._Name;

  public float GoldBonus => this._GoldBonus;

  public float ModStackBonus => this._ModStackBonus;

  public float CmaterialsBonus => this._CmaterialsBonus;

  public float BmaterialsBonus => this._BmaterialsBonus;

  public float AmaterialsBonus => this._AmaterialsBonus;

  public float RivenPointBonus => this._RivenPointBonus;

  public float MoodConsumptionBonus => this._MoodConsumptionBonus;

  public override void OnAfterSerialized()
  {
  }
}
