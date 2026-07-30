// Decompiled with JetBrains decompiler
// Type: TPSData.WheelActionSht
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
public class WheelActionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Describe;
  [SerializeField]
  private int _RareLevel;
  [SerializeField]
  private int[] _ActionName;
  [SerializeField]
  private int _LinkItemID;
  [SerializeField]
  private int _LinkShopItemID;
  [SerializeField]
  private int[] _LinkFrameID;
  [SerializeField]
  private int _LinkIdeResourceID;
  [SerializeField]
  private int _WheelPos;
  [SerializeField]
  private int _SourceText;
  [SerializeField]
  private bool _IsSpecial;
  [SerializeField]
  private bool _IsLoop;

  public int ID => this._ID;

  public string Describe => this._Describe;

  public int RareLevel => this._RareLevel;

  public int[] ActionName => this._ActionName;

  public int LinkItemID => this._LinkItemID;

  public int LinkShopItemID => this._LinkShopItemID;

  public int[] LinkFrameID => this._LinkFrameID;

  public int LinkIdeResourceID => this._LinkIdeResourceID;

  public int WheelPos => this._WheelPos;

  public int SourceText => this._SourceText;

  public bool IsSpecial => this._IsSpecial;

  public bool IsLoop => this._IsLoop;

  public override void OnAfterSerialized()
  {
  }
}
