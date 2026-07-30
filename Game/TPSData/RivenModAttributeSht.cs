// Decompiled with JetBrains decompiler
// Type: TPSData.RivenModAttributeSht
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
public class RivenModAttributeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private AttributeType _AttributeName;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ShowAttributeName;
  [SerializeField]
  private int _Sequence;
  [SerializeField]
  private int _IsAdvanced;
  [SerializeField]
  private int _AttributeShowType;
  [SerializeField]
  private int _PositiveOnly;
  [SerializeField]
  private int _DecimalPlaces;
  [SerializeField]
  private int _Random;
  [SerializeField]
  private TPSData.ModValueMultApply[] _ModValueMultApply;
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
  [SerializeField]
  private int _RivenIcon;
  [SerializeField]
  private int _Richtext;

  public int ID => this._ID;

  public AttributeType AttributeName => this._AttributeName;

  public string Name => this._Name;

  public string ShowAttributeName => LanguageManager.GetName(this._ShowAttributeName);

  public int Sequence => this._Sequence;

  public int IsAdvanced => this._IsAdvanced;

  public int AttributeShowType => this._AttributeShowType;

  public int PositiveOnly => this._PositiveOnly;

  public int DecimalPlaces => this._DecimalPlaces;

  public int Random => this._Random;

  public TPSData.ModValueMultApply[] ModValueMultApply => this._ModValueMultApply;

  public float Rifle => this._Rifle;

  public float Shotgun => this._Shotgun;

  public float Handgun => this._Handgun;

  public float Missile => this._Missile;

  public float Melee => this._Melee;

  public int RivenIcon => this._RivenIcon;

  public string Richtext => LanguageManager.GetText(this._Richtext);

  public string GetShowAttributeNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowAttributeName, strs);
  }

  public string GetRichtextLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Richtext, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
