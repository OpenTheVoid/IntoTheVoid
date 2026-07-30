// Decompiled with JetBrains decompiler
// Type: TPSData.FrameAccessorySht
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
public class FrameAccessorySht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _FrameID;
  [SerializeField]
  private int _FrameSuitID;
  [SerializeField]
  private int _ShopItemID;
  [SerializeField]
  private int _ResID;
  [SerializeField]
  private int _BlueprintID;
  [SerializeField]
  private int _AccessoryBUFF;
  [SerializeField]
  private int _AccessoryName;
  [SerializeField]
  private int _ColorCan;
  [SerializeField]
  private int _IsDefault;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ItemID => this._ItemID;

  public int FrameID => this._FrameID;

  public int FrameSuitID => this._FrameSuitID;

  public int ShopItemID => this._ShopItemID;

  public int ResID => this._ResID;

  public int BlueprintID => this._BlueprintID;

  public int AccessoryBUFF => this._AccessoryBUFF;

  public string AccessoryName => LanguageManager.GetSubName(this._AccessoryName);

  public int ColorCan => this._ColorCan;

  public int IsDefault => this._IsDefault;

  public string GetAccessoryNameLg(params string[] strs)
  {
    return LanguageManager.GetSubName(this._AccessoryName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
