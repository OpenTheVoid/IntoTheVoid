// Decompiled with JetBrains decompiler
// Type: TPSData.RecommendationSht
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
public class RecommendationSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private string _StartTime;
  [SerializeField]
  private string _EndTime;
  [SerializeField]
  private int _LanguageID;
  [SerializeField]
  private int _ResourceID;
  [SerializeField]
  private GotoCategory _GotoCategory;
  [SerializeField]
  private int _GotoShopItemID;
  [SerializeField]
  private int _GotoLine;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public string StartTime => this._StartTime;

  public string EndTime => this._EndTime;

  public int LanguageID => this._LanguageID;

  public int ResourceID => this._ResourceID;

  public GotoCategory GotoCategory => this._GotoCategory;

  public int GotoShopItemID => this._GotoShopItemID;

  public int GotoLine => this._GotoLine;

  public override void OnAfterSerialized()
  {
  }
}
