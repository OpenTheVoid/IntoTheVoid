// Decompiled with JetBrains decompiler
// Type: TPSData.PetEggSht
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
public class PetEggSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _PetEgg;
  [SerializeField]
  private int _PetDirectSlice;
  [SerializeField]
  private float[] _RatePet;
  [SerializeField]
  private int[] _AppearPetID;
  [SerializeField]
  private int _PetHatchTime;
  [SerializeField]
  private int _PetBreedTime;
  [SerializeField]
  private int _PetExtractTime;
  [SerializeField]
  private int _ExtractTimes;

  public int ID => this._ID;

  public int PetEgg => this._PetEgg;

  public int PetDirectSlice => this._PetDirectSlice;

  public float[] RatePet => this._RatePet;

  public int[] AppearPetID => this._AppearPetID;

  public int PetHatchTime => this._PetHatchTime;

  public int PetBreedTime => this._PetBreedTime;

  public int PetExtractTime => this._PetExtractTime;

  public int ExtractTimes => this._ExtractTimes;

  public override void OnAfterSerialized()
  {
  }
}
