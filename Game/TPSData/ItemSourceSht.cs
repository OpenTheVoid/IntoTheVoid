// Decompiled with JetBrains decompiler
// Type: TPSData.ItemSourceSht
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
public class ItemSourceSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private TPSData.ResourcesType[] _ResourcesType;
  [SerializeField]
  private int[] _SourceByRewardChest;
  [SerializeField]
  private int _SourceByCraft;
  [SerializeField]
  private int[] _SourceByNode;
  [SerializeField]
  private int _SourceByShop;
  [SerializeField]
  private int[] _SourceByShopMulti;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public TPSData.ResourcesType[] ResourcesType => this._ResourcesType;

  public int[] SourceByRewardChest => this._SourceByRewardChest;

  public int SourceByCraft => this._SourceByCraft;

  public int[] SourceByNode => this._SourceByNode;

  public int SourceByShop => this._SourceByShop;

  public int[] SourceByShopMulti => this._SourceByShopMulti;

  public override void OnAfterSerialized()
  {
  }
}
