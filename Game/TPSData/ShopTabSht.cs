// Decompiled with JetBrains decompiler
// Type: TPSData.ShopTabSht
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
public class ShopTabSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private string _PrefabName;
  [SerializeField]
  private int _MainTabSort;
  [SerializeField]
  private int _OnIcon;
  [SerializeField]
  private int _OffIcon;
  [SerializeField]
  private string _TabResName;
  [SerializeField]
  private string _BtnText;
  [SerializeField]
  private string _BtnEngText;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public string PrefabName => this._PrefabName;

  public int MainTabSort => this._MainTabSort;

  public int OnIcon => this._OnIcon;

  public int OffIcon => this._OffIcon;

  public string TabResName => this._TabResName;

  public string BtnText => this._BtnText;

  public string BtnEngText => this._BtnEngText;

  public override void OnAfterSerialized()
  {
  }
}
