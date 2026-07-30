// Decompiled with JetBrains decompiler
// Type: TPSData.WeaponBrandPointSht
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
public class WeaponBrandPointSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private BrandType _WeaponBrand;
  [SerializeField]
  private int _PointNum;
  [SerializeField]
  private AttributeType[] _Point1;
  [SerializeField]
  private int[] _AttributeShowType1;
  [SerializeField]
  private ModValueMultApply[] _ModValueMultApply1;
  [SerializeField]
  private float[] _Point1Val;
  [SerializeField]
  private int _Point1Consume;
  [SerializeField]
  private AttributeType[] _Point2;
  [SerializeField]
  private int[] _AttributeShowType2;
  [SerializeField]
  private ModValueMultApply[] _ModValueMultApply2;
  [SerializeField]
  private float[] _Point2Val;
  [SerializeField]
  private int _Point2Consume;
  [SerializeField]
  private AttributeType[] _Point3;
  [SerializeField]
  private int[] _AttributeShowType3;
  [SerializeField]
  private ModValueMultApply[] _ModValueMultApply3;
  [SerializeField]
  private float[] _Point3Val;
  [SerializeField]
  private int _Point3Consume;
  [SerializeField]
  private AttributeType[] _Point4;
  [SerializeField]
  private int[] _AttributeShowType4;
  [SerializeField]
  private ModValueMultApply[] _ModValueMultApply4;
  [SerializeField]
  private float[] _Point4Val;
  [SerializeField]
  private int _Point4Consume;
  [SerializeField]
  private AttributeType[] _Point5;
  [SerializeField]
  private int[] _AttributeShowType5;
  [SerializeField]
  private ModValueMultApply[] _ModValueMultApply5;
  [SerializeField]
  private float[] _Point5Val;
  [SerializeField]
  private int _Point5Consume;

  public int ID => this._ID;

  public string Name => this._Name;

  public BrandType WeaponBrand => this._WeaponBrand;

  public int PointNum => this._PointNum;

  public AttributeType[] Point1 => this._Point1;

  public int[] AttributeShowType1 => this._AttributeShowType1;

  public ModValueMultApply[] ModValueMultApply1 => this._ModValueMultApply1;

  public float[] Point1Val => this._Point1Val;

  public int Point1Consume => this._Point1Consume;

  public AttributeType[] Point2 => this._Point2;

  public int[] AttributeShowType2 => this._AttributeShowType2;

  public ModValueMultApply[] ModValueMultApply2 => this._ModValueMultApply2;

  public float[] Point2Val => this._Point2Val;

  public int Point2Consume => this._Point2Consume;

  public AttributeType[] Point3 => this._Point3;

  public int[] AttributeShowType3 => this._AttributeShowType3;

  public ModValueMultApply[] ModValueMultApply3 => this._ModValueMultApply3;

  public float[] Point3Val => this._Point3Val;

  public int Point3Consume => this._Point3Consume;

  public AttributeType[] Point4 => this._Point4;

  public int[] AttributeShowType4 => this._AttributeShowType4;

  public ModValueMultApply[] ModValueMultApply4 => this._ModValueMultApply4;

  public float[] Point4Val => this._Point4Val;

  public int Point4Consume => this._Point4Consume;

  public AttributeType[] Point5 => this._Point5;

  public int[] AttributeShowType5 => this._AttributeShowType5;

  public ModValueMultApply[] ModValueMultApply5 => this._ModValueMultApply5;

  public float[] Point5Val => this._Point5Val;

  public int Point5Consume => this._Point5Consume;

  public override void OnAfterSerialized()
  {
  }
}
