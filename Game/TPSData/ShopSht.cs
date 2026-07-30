// Decompiled with JetBrains decompiler
// Type: TPSData.ShopSht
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
public class ShopSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _IsShow;
  [SerializeField]
  private ShopTabType _MainShowType;
  [SerializeField]
  private string _ContentPanelPrefab;
  [SerializeField]
  private int _MainTabID;
  [SerializeField]
  private int _SubTabID;
  [SerializeField]
  private TPSData.ShopCategoryType[] _ShopCategoryType;
  [SerializeField]
  private int _LinkEventID;
  [SerializeField]
  private Currency _CurrencyType;
  [SerializeField]
  private int _Weight;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int IsShow => this._IsShow;

  public ShopTabType MainShowType => this._MainShowType;

  public string ContentPanelPrefab => this._ContentPanelPrefab;

  public int MainTabID => this._MainTabID;

  public int SubTabID => this._SubTabID;

  public TPSData.ShopCategoryType[] ShopCategoryType => this._ShopCategoryType;

  public int LinkEventID => this._LinkEventID;

  public Currency CurrencyType => this._CurrencyType;

  public int Weight => this._Weight;

  public override void OnAfterSerialized()
  {
  }
}
