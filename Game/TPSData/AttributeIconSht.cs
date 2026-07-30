// Decompiled with JetBrains decompiler
// Type: TPSData.AttributeIconSht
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
public class AttributeIconSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private TPSData.AttributeType _AttributeName;
  [SerializeField]
  private SystemAttributeType _SystemAttributeName;
  [SerializeField]
  private int _AttributeType;
  [SerializeField]
  private ItemType _ItemType;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private WeaponType _WeaponType;
  [SerializeField]
  private TPSData.AttributeType _WeaponTypeLink;
  [SerializeField]
  private int _index;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private string _TextColor;
  [SerializeField]
  private int _IsAdvanced;
  [SerializeField]
  private int _Sequence;
  [SerializeField]
  private int _PositiveShow;
  [SerializeField]
  private int _AttributeShowType;
  [SerializeField]
  private int _DecimalPlaces;
  [SerializeField]
  private int _ModFilter;
  [SerializeField]
  private TPSData.ModType[] _ModType;
  [SerializeField]
  private int _RogueShow;

  public int ID => this._ID;

  public TPSData.AttributeType AttributeName => this._AttributeName;

  public SystemAttributeType SystemAttributeName => this._SystemAttributeName;

  public int AttributeType => this._AttributeType;

  public ItemType ItemType => this._ItemType;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public WeaponType WeaponType => this._WeaponType;

  public TPSData.AttributeType WeaponTypeLink => this._WeaponTypeLink;

  public int index => this._index;

  public int Icon => this._Icon;

  public string TextColor => this._TextColor;

  public int IsAdvanced => this._IsAdvanced;

  public int Sequence => this._Sequence;

  public int PositiveShow => this._PositiveShow;

  public int AttributeShowType => this._AttributeShowType;

  public int DecimalPlaces => this._DecimalPlaces;

  public int ModFilter => this._ModFilter;

  public TPSData.ModType[] ModType => this._ModType;

  public int RogueShow => this._RogueShow;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
