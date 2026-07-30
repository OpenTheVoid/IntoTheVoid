// Decompiled with JetBrains decompiler
// Type: TPSData.SupportSht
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
public class SupportSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _MaxLimit;
  [SerializeField]
  private int _MinTeamLimit;
  [SerializeField]
  private int _MaxTeamLimit;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ItemID => this._ItemID;

  public int MaxLimit => this._MaxLimit;

  public int MinTeamLimit => this._MinTeamLimit;

  public int MaxTeamLimit => this._MaxTeamLimit;

  public override void OnAfterSerialized()
  {
  }
}
