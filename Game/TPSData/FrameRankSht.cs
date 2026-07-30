// Decompiled with JetBrains decompiler
// Type: TPSData.FrameRankSht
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
public class FrameRankSht : EERowData
{
  [SerializeField]
  private int _FrameRank;
  [SerializeField]
  private int _FrameExp;
  [SerializeField]
  private int _TotalExp;
  [SerializeField]
  private int _Electricity;
  [SerializeField]
  private int _ModSlot;
  [SerializeField]
  private float[] _UpLvAttrValue;
  [SerializeField]
  private float[] _MechaUpLvAttrValue;
  [SerializeField]
  private int _ProvideMastery;
  [SerializeField]
  private int _A1Level;
  [SerializeField]
  private int _A5Level;
  [SerializeField]
  private int _PassiveLevel;
  [SerializeField]
  private int _R1Level;
  [SerializeField]
  private int _QTELevel;
  [SerializeField]
  private int _Dash;
  [SerializeField]
  private int _UpAmount;

  public int FrameRank => this._FrameRank;

  public int FrameExp => this._FrameExp;

  public int TotalExp => this._TotalExp;

  public int Electricity => this._Electricity;

  public int ModSlot => this._ModSlot;

  public float[] UpLvAttrValue => this._UpLvAttrValue;

  public float[] MechaUpLvAttrValue => this._MechaUpLvAttrValue;

  public int ProvideMastery => this._ProvideMastery;

  public int A1Level => this._A1Level;

  public int A5Level => this._A5Level;

  public int PassiveLevel => this._PassiveLevel;

  public int R1Level => this._R1Level;

  public int QTELevel => this._QTELevel;

  public int Dash => this._Dash;

  public int UpAmount => this._UpAmount;

  public override void OnAfterSerialized()
  {
  }
}
