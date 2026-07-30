// Decompiled with JetBrains decompiler
// Type: TPSData.PetAppearanceSht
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
public class PetAppearanceSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private PetPartType _PetPartType;
  [SerializeField]
  private int _PetEggID;
  [SerializeField]
  private int _PetID;
  [SerializeField]
  private int _ResID;
  [SerializeField]
  private string _ShowName;
  [SerializeField]
  private int _ColorIndex;

  public int ID => this._ID;

  public string Name => this._Name;

  public PetPartType PetPartType => this._PetPartType;

  public int PetEggID => this._PetEggID;

  public int PetID => this._PetID;

  public int ResID => this._ResID;

  public string ShowName => this._ShowName;

  public int ColorIndex => this._ColorIndex;

  public override void OnAfterSerialized()
  {
  }
}
