// Decompiled with JetBrains decompiler
// Type: TPSData.FrameRivenModAttributeSht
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
public class FrameRivenModAttributeSht : EERowData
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
  private int _Group;
  [SerializeField]
  private int _GroupRandom;
  [SerializeField]
  private int _Random;
  [SerializeField]
  private int _AttributeShowType;
  [SerializeField]
  private int _PositiveOnly;
  [SerializeField]
  private int _DecimalPlaces;
  [SerializeField]
  private TPSData.ModValueMultApply[] _ModValueMultApply;
  [SerializeField]
  private float _Frame;
  [SerializeField]
  private int _RivenIcon;
  [SerializeField]
  private int _Richtext;

  public int ID => this._ID;

  public AttributeType AttributeName => this._AttributeName;

  public string Name => this._Name;

  public string ShowAttributeName => LanguageManager.GetName(this._ShowAttributeName);

  public int Sequence => this._Sequence;

  public int Group => this._Group;

  public int GroupRandom => this._GroupRandom;

  public int Random => this._Random;

  public int AttributeShowType => this._AttributeShowType;

  public int PositiveOnly => this._PositiveOnly;

  public int DecimalPlaces => this._DecimalPlaces;

  public TPSData.ModValueMultApply[] ModValueMultApply => this._ModValueMultApply;

  public float Frame => this._Frame;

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
