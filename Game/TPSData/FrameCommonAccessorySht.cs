// Decompiled with JetBrains decompiler
// Type: TPSData.FrameCommonAccessorySht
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
public class FrameCommonAccessorySht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _Display;
  [SerializeField]
  private int _CommonAccessoryPosition;
  [SerializeField]
  private CommonAccessoryPartType _CommonAccessoryPartType;
  [SerializeField]
  private CommonAccessoryType _CommonAccessoryType;
  [SerializeField]
  private int _ShopItemID;
  [SerializeField]
  private int _ResID;
  [SerializeField]
  private int _BlueprintID;
  [SerializeField]
  private int _CommonAccessoryBUFF;
  [SerializeField]
  private int _AccessoryName;
  [SerializeField]
  private int _VideoPreview;
  [SerializeField]
  private int _ColorCan;
  [SerializeField]
  private int _ACost;
  [SerializeField]
  private int _BCost;
  [SerializeField]
  private int _CCost;
  [SerializeField]
  private int _DCost;
  [SerializeField]
  private int _ECost;
  [SerializeField]
  private int _FCost;
  [SerializeField]
  private int _GCost;
  [SerializeField]
  private int _HCost;
  [SerializeField]
  private int _AName;
  [SerializeField]
  private int _BName;
  [SerializeField]
  private int _CName;
  [SerializeField]
  private int _DName;
  [SerializeField]
  private int _EName;
  [SerializeField]
  private int _FName;
  [SerializeField]
  private int _GName;
  [SerializeField]
  private int _HName;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ItemID => this._ItemID;

  public int Display => this._Display;

  public int CommonAccessoryPosition => this._CommonAccessoryPosition;

  public CommonAccessoryPartType CommonAccessoryPartType => this._CommonAccessoryPartType;

  public CommonAccessoryType CommonAccessoryType => this._CommonAccessoryType;

  public int ShopItemID => this._ShopItemID;

  public int ResID => this._ResID;

  public int BlueprintID => this._BlueprintID;

  public int CommonAccessoryBUFF => this._CommonAccessoryBUFF;

  public string AccessoryName => LanguageManager.GetSubName(this._AccessoryName);

  public int VideoPreview => this._VideoPreview;

  public int ColorCan => this._ColorCan;

  public int ACost => this._ACost;

  public int BCost => this._BCost;

  public int CCost => this._CCost;

  public int DCost => this._DCost;

  public int ECost => this._ECost;

  public int FCost => this._FCost;

  public int GCost => this._GCost;

  public int HCost => this._HCost;

  public string AName => LanguageManager.GetName(this._AName);

  public string BName => LanguageManager.GetName(this._BName);

  public string CName => LanguageManager.GetName(this._CName);

  public string DName => LanguageManager.GetName(this._DName);

  public string EName => LanguageManager.GetName(this._EName);

  public string FName => LanguageManager.GetName(this._FName);

  public string GName => LanguageManager.GetName(this._GName);

  public string HName => LanguageManager.GetName(this._HName);

  public string GetAccessoryNameLg(params string[] strs)
  {
    return LanguageManager.GetSubName(this._AccessoryName, strs);
  }

  public string GetANameLg(params string[] strs) => LanguageManager.GetName(this._AName, strs);

  public string GetBNameLg(params string[] strs) => LanguageManager.GetName(this._BName, strs);

  public string GetCNameLg(params string[] strs) => LanguageManager.GetName(this._CName, strs);

  public string GetDNameLg(params string[] strs) => LanguageManager.GetName(this._DName, strs);

  public string GetENameLg(params string[] strs) => LanguageManager.GetName(this._EName, strs);

  public string GetFNameLg(params string[] strs) => LanguageManager.GetName(this._FName, strs);

  public string GetGNameLg(params string[] strs) => LanguageManager.GetName(this._GName, strs);

  public string GetHNameLg(params string[] strs) => LanguageManager.GetName(this._HName, strs);

  public override void OnAfterSerialized()
  {
  }
}
