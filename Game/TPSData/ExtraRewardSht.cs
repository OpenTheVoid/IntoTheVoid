// Decompiled with JetBrains decompiler
// Type: TPSData.ExtraRewardSht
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
public class ExtraRewardSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _BoostRoundX;
  [SerializeField]
  private int[] _ItemRoundX;
  [SerializeField]
  private int[] _ItemRoundXNum;
  [SerializeField]
  private int[] _ItemLoopRound;
  [SerializeField]
  private int[] _ItemLoopRoundNum;

  public int ID => this._ID;

  public string Name => this._Name;

  public int[] BoostRoundX => this._BoostRoundX;

  public int[] ItemRoundX => this._ItemRoundX;

  public int[] ItemRoundXNum => this._ItemRoundXNum;

  public int[] ItemLoopRound => this._ItemLoopRound;

  public int[] ItemLoopRoundNum => this._ItemLoopRoundNum;

  public override void OnAfterSerialized()
  {
  }
}
