// Decompiled with JetBrains decompiler
// Type: TPSData.GuildSht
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
public class GuildSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private GObjectType _Type;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _ItemNum;
  [SerializeField]
  private int _GuildScaleLv;
  [SerializeField]
  private int _LanguageID;
  [SerializeField]
  private int _GuildScaleMaxNum;
  [SerializeField]
  private int _GuildScaleLimit;
  [SerializeField]
  private int _GuildScaleIntereactor;
  [SerializeField]
  private int _ResourceID;

  public int ID => this._ID;

  public string Name => this._Name;

  public GObjectType Type => this._Type;

  public int ItemID => this._ItemID;

  public int ItemNum => this._ItemNum;

  public int GuildScaleLv => this._GuildScaleLv;

  public int LanguageID => this._LanguageID;

  public int GuildScaleMaxNum => this._GuildScaleMaxNum;

  public int GuildScaleLimit => this._GuildScaleLimit;

  public int GuildScaleIntereactor => this._GuildScaleIntereactor;

  public int ResourceID => this._ResourceID;

  public override void OnAfterSerialized()
  {
  }
}
