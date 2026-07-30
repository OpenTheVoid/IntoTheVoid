// Decompiled with JetBrains decompiler
// Type: TPSData.ReactorModAttributeSht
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
public class ReactorModAttributeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private AttributeType _AttributeName;
  [SerializeField]
  private AttributeType _TriggerType;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private float _BasicStats;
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

  public int ID => this._ID;

  public AttributeType AttributeName => this._AttributeName;

  public AttributeType TriggerType => this._TriggerType;

  public string Describe => LanguageManager.GetText(this._Describe);

  public float BasicStats => this._BasicStats;

  public int index => this._index;

  public int Icon => this._Icon;

  public string TextColor => this._TextColor;

  public int IsAdvanced => this._IsAdvanced;

  public int Sequence => this._Sequence;

  public int PositiveShow => this._PositiveShow;

  public int AttributeShowType => this._AttributeShowType;

  public int DecimalPlaces => this._DecimalPlaces;

  public int ModFilter => this._ModFilter;

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
