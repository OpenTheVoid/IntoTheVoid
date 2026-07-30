// Decompiled with JetBrains decompiler
// Type: TPSData.AllValueSht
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
public class AllValueSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private string _ValueField;
  [SerializeField]
  private float _Val_1;
  [SerializeField]
  private float _Val_2;
  [SerializeField]
  private float _Val_3;
  [SerializeField]
  private float _Val_4;
  [SerializeField]
  private float _Val_5;
  [SerializeField]
  private float _Val_6;
  [SerializeField]
  private float _Val_7;
  [SerializeField]
  private float _Val_8;
  [SerializeField]
  private float _Val_9;
  [SerializeField]
  private float _Val_10;
  [SerializeField]
  private float _Val_11;
  [SerializeField]
  private float _Val_12;
  [SerializeField]
  private float _Val_13;
  [SerializeField]
  private float _Val_14;
  [SerializeField]
  private float _Val_15;
  [SerializeField]
  private float _Val_16;
  [SerializeField]
  private float _Val_17;
  [SerializeField]
  private float _Val_18;
  [SerializeField]
  private float _Val_19;
  [SerializeField]
  private float _Val_20;
  [SerializeField]
  private float[] _StackMult_1;
  [SerializeField]
  private float[] _StackMult_2;
  [SerializeField]
  private float[] _StackMult_3;
  [SerializeField]
  private float[] _StackMult_4;
  [SerializeField]
  private float[] _StackMult_5;
  [SerializeField]
  private float[] _StackMult_6;
  [SerializeField]
  private float[] _StackMult_7;
  [SerializeField]
  private float[] _StackMult_8;
  [SerializeField]
  private float[] _StackMult_9;
  [SerializeField]
  private float[] _StackMult_10;
  [SerializeField]
  private float[] _StackMult_11;
  [SerializeField]
  private float[] _StackMult_12;
  [SerializeField]
  private float[] _StackMult_13;
  [SerializeField]
  private float[] _StackMult_14;
  [SerializeField]
  private float[] _StackMult_15;
  [SerializeField]
  private float[] _StackMult_16;
  [SerializeField]
  private float[] _StackMult_17;
  [SerializeField]
  private float[] _StackMult_18;
  [SerializeField]
  private float[] _StackMult_19;
  [SerializeField]
  private float[] _StackMult_20;
  [SerializeField]
  private int[] _LinkBuff;
  [SerializeField]
  private int[] _LinkPrefab;
  [SerializeField]
  private int[] _LinkPool;
  [SerializeField]
  private int[] _LinkSpawner;
  [SerializeField]
  private int[] _LinkEntity;
  [SerializeField]
  private int[] _LinkCard;

  public int ID => this._ID;

  public string Name => this._Name;

  public string ValueField => this._ValueField;

  public float Val_1 => this._Val_1;

  public float Val_2 => this._Val_2;

  public float Val_3 => this._Val_3;

  public float Val_4 => this._Val_4;

  public float Val_5 => this._Val_5;

  public float Val_6 => this._Val_6;

  public float Val_7 => this._Val_7;

  public float Val_8 => this._Val_8;

  public float Val_9 => this._Val_9;

  public float Val_10 => this._Val_10;

  public float Val_11 => this._Val_11;

  public float Val_12 => this._Val_12;

  public float Val_13 => this._Val_13;

  public float Val_14 => this._Val_14;

  public float Val_15 => this._Val_15;

  public float Val_16 => this._Val_16;

  public float Val_17 => this._Val_17;

  public float Val_18 => this._Val_18;

  public float Val_19 => this._Val_19;

  public float Val_20 => this._Val_20;

  public float[] StackMult_1 => this._StackMult_1;

  public float[] StackMult_2 => this._StackMult_2;

  public float[] StackMult_3 => this._StackMult_3;

  public float[] StackMult_4 => this._StackMult_4;

  public float[] StackMult_5 => this._StackMult_5;

  public float[] StackMult_6 => this._StackMult_6;

  public float[] StackMult_7 => this._StackMult_7;

  public float[] StackMult_8 => this._StackMult_8;

  public float[] StackMult_9 => this._StackMult_9;

  public float[] StackMult_10 => this._StackMult_10;

  public float[] StackMult_11 => this._StackMult_11;

  public float[] StackMult_12 => this._StackMult_12;

  public float[] StackMult_13 => this._StackMult_13;

  public float[] StackMult_14 => this._StackMult_14;

  public float[] StackMult_15 => this._StackMult_15;

  public float[] StackMult_16 => this._StackMult_16;

  public float[] StackMult_17 => this._StackMult_17;

  public float[] StackMult_18 => this._StackMult_18;

  public float[] StackMult_19 => this._StackMult_19;

  public float[] StackMult_20 => this._StackMult_20;

  public int[] LinkBuff => this._LinkBuff;

  public int[] LinkPrefab => this._LinkPrefab;

  public int[] LinkPool => this._LinkPool;

  public int[] LinkSpawner => this._LinkSpawner;

  public int[] LinkEntity => this._LinkEntity;

  public int[] LinkCard => this._LinkCard;

  public override void OnAfterSerialized()
  {
  }
}
