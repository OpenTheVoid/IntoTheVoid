// Decompiled with JetBrains decompiler
// Type: TPSData.PetBoxSht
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
public class PetBoxSht : EERowData
{
  [SerializeField]
  private int _PetBoxRank;
  [SerializeField]
  private int _MaxPetSlotsNum;
  [SerializeField]
  private int _UnlockMR;
  [SerializeField]
  private int[] _InputItems;
  [SerializeField]
  private int[] _InputAmount;
  [SerializeField]
  private int _CraftCurrency;
  [SerializeField]
  private int[] _ItemIDs;
  [SerializeField]
  private float[] _Rate;
  [SerializeField]
  private int _Describe;

  public int PetBoxRank => this._PetBoxRank;

  public int MaxPetSlotsNum => this._MaxPetSlotsNum;

  public int UnlockMR => this._UnlockMR;

  public int[] InputItems => this._InputItems;

  public int[] InputAmount => this._InputAmount;

  public int CraftCurrency => this._CraftCurrency;

  public int[] ItemIDs => this._ItemIDs;

  public float[] Rate => this._Rate;

  public string Describe => LanguageManager.GetText(this._Describe);

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
