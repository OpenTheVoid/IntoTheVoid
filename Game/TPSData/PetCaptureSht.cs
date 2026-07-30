// Decompiled with JetBrains decompiler
// Type: TPSData.PetCaptureSht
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
public class PetCaptureSht : EERowData
{
  [SerializeField]
  private int _Level;
  [SerializeField]
  private int _PetID;
  [SerializeField]
  private int _WeakPetID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _InteractionUnitLevelID;
  [SerializeField]
  private int _NestInteractionLevelID;
  [SerializeField]
  private float _RefreshRate;
  [SerializeField]
  private float _BasicRate;
  [SerializeField]
  private float[] _RateA;
  [SerializeField]
  private float[] _RateB;
  [SerializeField]
  private float[] _RateC;
  [SerializeField]
  private float _LightRate;
  [SerializeField]
  private float[] _SkillNumber;

  public int Level => this._Level;

  public int PetID => this._PetID;

  public int WeakPetID => this._WeakPetID;

  public string Name => this._Name;

  public int InteractionUnitLevelID => this._InteractionUnitLevelID;

  public int NestInteractionLevelID => this._NestInteractionLevelID;

  public float RefreshRate => this._RefreshRate;

  public float BasicRate => this._BasicRate;

  public float[] RateA => this._RateA;

  public float[] RateB => this._RateB;

  public float[] RateC => this._RateC;

  public float LightRate => this._LightRate;

  public float[] SkillNumber => this._SkillNumber;

  public override void OnAfterSerialized()
  {
  }
}
