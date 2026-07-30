// Decompiled with JetBrains decompiler
// Type: TPSData.PetRateSht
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
public class PetRateSht : EERowData
{
  [SerializeField]
  private int[] _PetID;
  [SerializeField]
  private float[] _RateColor;
  [SerializeField]
  private int[] _AppearColorID;
  [SerializeField]
  private float[] _RatePatterns;
  [SerializeField]
  private int[] _AppearPatternsID;
  [SerializeField]
  private float[] _RateFace;
  [SerializeField]
  private int[] _AppearFaceID;
  [SerializeField]
  private float[] _RateTail;
  [SerializeField]
  private int[] _AppearTailID;
  [SerializeField]
  private float[] _RateFoot;
  [SerializeField]
  private int[] _AppearFootID;

  public int[] PetID => this._PetID;

  public float[] RateColor => this._RateColor;

  public int[] AppearColorID => this._AppearColorID;

  public float[] RatePatterns => this._RatePatterns;

  public int[] AppearPatternsID => this._AppearPatternsID;

  public float[] RateFace => this._RateFace;

  public int[] AppearFaceID => this._AppearFaceID;

  public float[] RateTail => this._RateTail;

  public int[] AppearTailID => this._AppearTailID;

  public float[] RateFoot => this._RateFoot;

  public int[] AppearFootID => this._AppearFootID;

  public override void OnAfterSerialized()
  {
  }
}
