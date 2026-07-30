// Decompiled with JetBrains decompiler
// Type: TPSData.CharacterRankSht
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
public class CharacterRankSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _Character;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private float[] _Rare;
  [SerializeField]
  private int[] _AttributeID;
  [SerializeField]
  private int _CostItem;
  [SerializeField]
  private int[] _CostValue;

  public int ID => this._ID;

  public int Character => this._Character;

  public string Name => this._Name;

  public float[] Rare => this._Rare;

  public int[] AttributeID => this._AttributeID;

  public int CostItem => this._CostItem;

  public int[] CostValue => this._CostValue;

  public override void OnAfterSerialized()
  {
  }
}
