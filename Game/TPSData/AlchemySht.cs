// Decompiled with JetBrains decompiler
// Type: TPSData.AlchemySht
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
public class AlchemySht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _LinkItemID;
  [SerializeField]
  private int _SynthetizeNum;
  [SerializeField]
  private int _DecomposeNum;
  [SerializeField]
  private int _FormerItemID;
  [SerializeField]
  private int _NextItemID;

  public int ID => this._ID;

  public string Name => this._Name;

  public int LinkItemID => this._LinkItemID;

  public int SynthetizeNum => this._SynthetizeNum;

  public int DecomposeNum => this._DecomposeNum;

  public int FormerItemID => this._FormerItemID;

  public int NextItemID => this._NextItemID;

  public override void OnAfterSerialized()
  {
  }
}
