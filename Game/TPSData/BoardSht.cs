// Decompiled with JetBrains decompiler
// Type: TPSData.BoardSht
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
public class BoardSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private BoardType _BoardType;
  [SerializeField]
  private BoardStyle _BoardStyle;
  [SerializeField]
  private int _ReceiveExpires;
  [SerializeField]
  private int _Tab;
  [SerializeField]
  private int _Title;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _BoardPicture;
  [SerializeField]
  private int _PictureJump;

  public int ID => this._ID;

  public string Name => this._Name;

  public BoardType BoardType => this._BoardType;

  public BoardStyle BoardStyle => this._BoardStyle;

  public int ReceiveExpires => this._ReceiveExpires;

  public string Tab => LanguageManager.GetSubName(this._Tab);

  public string Title => LanguageManager.GetName(this._Title);

  public string Describe => LanguageManager.GetText(this._Describe);

  public int BoardPicture => this._BoardPicture;

  public int PictureJump => this._PictureJump;

  public string GetTabLg(params string[] strs) => LanguageManager.GetSubName(this._Tab, strs);

  public string GetTitleLg(params string[] strs) => LanguageManager.GetName(this._Title, strs);

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
