// Decompiled with JetBrains decompiler
// Type: TPSData.BlackMarketSht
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
public class BlackMarketSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private string _PrefabName;
  [SerializeField]
  private string _TabPrefabName;
  [SerializeField]
  private TPSData.Currency[] _Currency;
  [SerializeField]
  private TPSData.ShopCategoryType[] _ShopCategoryType;
  [SerializeField]
  private int _BgResID;
  [SerializeField]
  private int _ModelResourceID;
  [SerializeField]
  private int _AnimResourceID;
  [SerializeField]
  private int _CamResourceID;

  public int ID => this._ID;

  public string Name => this._Name;

  public string PrefabName => this._PrefabName;

  public string TabPrefabName => this._TabPrefabName;

  public TPSData.Currency[] Currency => this._Currency;

  public TPSData.ShopCategoryType[] ShopCategoryType => this._ShopCategoryType;

  public int BgResID => this._BgResID;

  public int ModelResourceID => this._ModelResourceID;

  public int AnimResourceID => this._AnimResourceID;

  public int CamResourceID => this._CamResourceID;

  public override void OnAfterSerialized()
  {
  }
}
