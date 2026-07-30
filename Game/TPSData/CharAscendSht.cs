// Decompiled with JetBrains decompiler
// Type: TPSData.CharAscendSht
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
public class CharAscendSht : EERowData
{
  [SerializeField]
  private int _Level;
  [SerializeField]
  private int _Exp;
  [SerializeField]
  private int[] _QuickItem;
  [SerializeField]
  private int _CardPoint;
  [SerializeField]
  private int _Electricity;
  [SerializeField]
  private int _ModSlot;
  [SerializeField]
  private float[] _UpLvAttrValue;

  public int Level => this._Level;

  public int Exp => this._Exp;

  public int[] QuickItem => this._QuickItem;

  public int CardPoint => this._CardPoint;

  public int Electricity => this._Electricity;

  public int ModSlot => this._ModSlot;

  public float[] UpLvAttrValue => this._UpLvAttrValue;

  public override void OnAfterSerialized()
  {
  }
}
