// Decompiled with JetBrains decompiler
// Type: TPSData.PetSpeSht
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
public class PetSpeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private string _Language;
  [SerializeField]
  private int _PoolType;
  [SerializeField]
  private float _RateWeight;
  [SerializeField]
  private int[] _GeneCode;
  [SerializeField]
  private int _LinkSkill;
  [SerializeField]
  private int _AvatarIcon;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public string Language => this._Language;

  public int PoolType => this._PoolType;

  public float RateWeight => this._RateWeight;

  public int[] GeneCode => this._GeneCode;

  public int LinkSkill => this._LinkSkill;

  public int AvatarIcon => this._AvatarIcon;

  public override void OnAfterSerialized()
  {
  }
}
