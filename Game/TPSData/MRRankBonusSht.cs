// Decompiled with JetBrains decompiler
// Type: TPSData.MRRankBonusSht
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
public class MRRankBonusSht : EERowData
{
  [SerializeField]
  private int _MRRank;
  [SerializeField]
  private float _AFKGainUp_MRRank;

  public int MRRank => this._MRRank;

  public float AFKGainUp_MRRank => this._AFKGainUp_MRRank;

  public override void OnAfterSerialized()
  {
  }
}
