// Decompiled with JetBrains decompiler
// Type: TPSData.AdvertiseSht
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
public class AdvertiseSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Available;
  [SerializeField]
  private int _ResID;
  [SerializeField]
  private ItemInteractive _GoWindow;
  [SerializeField]
  private int _ShopTabID;
  [SerializeField]
  private int[] _LinkShopItems;
  [SerializeField]
  private int _OrJudgment;
  [SerializeField]
  private int _Weight;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Available => this._Available;

  public int ResID => this._ResID;

  public ItemInteractive GoWindow => this._GoWindow;

  public int ShopTabID => this._ShopTabID;

  public int[] LinkShopItems => this._LinkShopItems;

  public int OrJudgment => this._OrJudgment;

  public int Weight => this._Weight;

  public override void OnAfterSerialized()
  {
  }
}
