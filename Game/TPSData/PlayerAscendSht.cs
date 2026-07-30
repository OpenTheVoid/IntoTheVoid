// Decompiled with JetBrains decompiler
// Type: TPSData.PlayerAscendSht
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
public class PlayerAscendSht : EERowData
{
  [SerializeField]
  private int _Level;
  [SerializeField]
  private int _PlayerExp;
  [SerializeField]
  private int _MaxPlayPoint;
  [SerializeField]
  private int _MaxModLv;
  [SerializeField]
  private int _MaxCharLv;
  [SerializeField]
  private int _MaxShellLv;
  [SerializeField]
  private int _MaxWeaponLv;
  [SerializeField]
  private int _TotalExp;

  public int Level => this._Level;

  public int PlayerExp => this._PlayerExp;

  public int MaxPlayPoint => this._MaxPlayPoint;

  public int MaxModLv => this._MaxModLv;

  public int MaxCharLv => this._MaxCharLv;

  public int MaxShellLv => this._MaxShellLv;

  public int MaxWeaponLv => this._MaxWeaponLv;

  public int TotalExp => this._TotalExp;

  public override void OnAfterSerialized()
  {
  }
}
