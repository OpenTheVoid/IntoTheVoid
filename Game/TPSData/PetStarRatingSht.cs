// Decompiled with JetBrains decompiler
// Type: TPSData.PetStarRatingSht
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
public class PetStarRatingSht : EERowData
{
  [SerializeField]
  private int _Star;
  [SerializeField]
  private int[] _TagNumber;
  [SerializeField]
  private float[] _TagNumberRate;
  [SerializeField]
  private int[] _TagRarity;
  [SerializeField]
  private float[] _TagRarityRate;
  [SerializeField]
  private int _ReleaseMedalNumber;

  public int Star => this._Star;

  public int[] TagNumber => this._TagNumber;

  public float[] TagNumberRate => this._TagNumberRate;

  public int[] TagRarity => this._TagRarity;

  public float[] TagRarityRate => this._TagRarityRate;

  public int ReleaseMedalNumber => this._ReleaseMedalNumber;

  public override void OnAfterSerialized()
  {
  }
}
