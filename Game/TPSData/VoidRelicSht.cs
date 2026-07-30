// Decompiled with JetBrains decompiler
// Type: TPSData.VoidRelicSht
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
public class VoidRelicSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _ItemId;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private ChestFilter _ChestFilter;
  [SerializeField]
  private int _LinkChestPoolID;
  [SerializeField]
  private int _MainsenceModel;
  [SerializeField]
  private int _ModelResource;
  [SerializeField]
  private int[] _RewardBoxTextures;
  [SerializeField]
  private int _NextVoidRelic;
  [SerializeField]
  private int _Rare;
  [SerializeField]
  private int _LinkID;
  [SerializeField]
  private int _ChestAirDate;

  public int ID => this._ID;

  public int ItemId => this._ItemId;

  public string NAME => this._NAME;

  public ChestFilter ChestFilter => this._ChestFilter;

  public int LinkChestPoolID => this._LinkChestPoolID;

  public int MainsenceModel => this._MainsenceModel;

  public int ModelResource => this._ModelResource;

  public int[] RewardBoxTextures => this._RewardBoxTextures;

  public int NextVoidRelic => this._NextVoidRelic;

  public int Rare => this._Rare;

  public int LinkID => this._LinkID;

  public int ChestAirDate => this._ChestAirDate;

  public override void OnAfterSerialized()
  {
  }
}
