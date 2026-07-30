// Decompiled with JetBrains decompiler
// Type: TPSData.SliceSht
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
public class SliceSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _MasteryRank;
  [SerializeField]
  private int _RoadSRank;
  [SerializeField]
  private int[] _QuestPass;
  [SerializeField]
  private int[] _QuestActivated;
  [SerializeField]
  private int[] _CityOpen;
  [SerializeField]
  private int[] _ClearCityNormalNode;
  [SerializeField]
  private int[] _ClearCityHardNode;
  [SerializeField]
  private int[] _OwnedCurrency;
  [SerializeField]
  private int[] _OwnedStuffPool;
  [SerializeField]
  private int[] _OwnedRewardChest;
  [SerializeField]
  private int[] _OwnedFrame;
  [SerializeField]
  private int[] _OwnedWeapon;
  [SerializeField]
  private int[] _OwnedMod;
  [SerializeField]
  private int[] _OwnedSkin;
  [SerializeField]
  private int[] _OwnedBlueprint;
  [SerializeField]
  private int[] _TheSlot;
  [SerializeField]
  private int[] _SetState;
  [SerializeField]
  private int[] _CustomizeItem;

  public int ID => this._ID;

  public string Name => this._Name;

  public int MasteryRank => this._MasteryRank;

  public int RoadSRank => this._RoadSRank;

  public int[] QuestPass => this._QuestPass;

  public int[] QuestActivated => this._QuestActivated;

  public int[] CityOpen => this._CityOpen;

  public int[] ClearCityNormalNode => this._ClearCityNormalNode;

  public int[] ClearCityHardNode => this._ClearCityHardNode;

  public int[] OwnedCurrency => this._OwnedCurrency;

  public int[] OwnedStuffPool => this._OwnedStuffPool;

  public int[] OwnedRewardChest => this._OwnedRewardChest;

  public int[] OwnedFrame => this._OwnedFrame;

  public int[] OwnedWeapon => this._OwnedWeapon;

  public int[] OwnedMod => this._OwnedMod;

  public int[] OwnedSkin => this._OwnedSkin;

  public int[] OwnedBlueprint => this._OwnedBlueprint;

  public int[] TheSlot => this._TheSlot;

  public int[] SetState => this._SetState;

  public int[] CustomizeItem => this._CustomizeItem;

  public override void OnAfterSerialized()
  {
  }
}
