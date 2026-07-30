// Decompiled with JetBrains decompiler
// Type: TPSData.ServantRankSht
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
public class ServantRankSht : EERowData
{
  [SerializeField]
  private int _ServantRank;
  [SerializeField]
  private int _ServantExp;
  [SerializeField]
  private int _TotalExp;
  [SerializeField]
  private int _Electricity;
  [SerializeField]
  private int _ModSlot;
  [SerializeField]
  private int _ProvideMastery;

  public int ServantRank => this._ServantRank;

  public int ServantExp => this._ServantExp;

  public int TotalExp => this._TotalExp;

  public int Electricity => this._Electricity;

  public int ModSlot => this._ModSlot;

  public int ProvideMastery => this._ProvideMastery;

  public override void OnAfterSerialized()
  {
  }
}
