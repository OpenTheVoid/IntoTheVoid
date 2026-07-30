// Decompiled with JetBrains decompiler
// Type: TPSData.ShopItemStorageSht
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
public class ShopItemStorageSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _StorageNum;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ItemID => this._ItemID;

  public int StorageNum => this._StorageNum;

  public override void OnAfterSerialized()
  {
  }
}
