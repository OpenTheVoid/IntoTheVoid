// Decompiled with JetBrains decompiler
// Type: TPSData.RivenModSht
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
public class RivenModSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private AttributeType _AttributeName;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Sequence;
  [SerializeField]
  private float _Random;
  [SerializeField]
  private float _Rifle;
  [SerializeField]
  private float _Shotgun;
  [SerializeField]
  private float _Handgun;
  [SerializeField]
  private float _Missile;
  [SerializeField]
  private float _Melee;

  public int ID => this._ID;

  public AttributeType AttributeName => this._AttributeName;

  public string Name => this._Name;

  public int Sequence => this._Sequence;

  public float Random => this._Random;

  public float Rifle => this._Rifle;

  public float Shotgun => this._Shotgun;

  public float Handgun => this._Handgun;

  public float Missile => this._Missile;

  public float Melee => this._Melee;

  public override void OnAfterSerialized()
  {
  }
}
