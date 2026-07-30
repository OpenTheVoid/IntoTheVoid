// Decompiled with JetBrains decompiler
// Type: TPSData.TechTreeNodeSht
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
public class TechTreeNodeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _NodeWeight;
  [SerializeField]
  private int _LinkTreeID;
  [SerializeField]
  private int _Level;
  [SerializeField]
  private int _RRLimit;
  [SerializeField]
  private int _UnlockSystem;
  [SerializeField]
  private int[] _PreLimitPoints;
  [SerializeField]
  private int[] _PostLimitPoint;
  [SerializeField]
  private TechTreeBuffType _TechTreeBuffType;
  [SerializeField]
  private AttributeType[] _TechTreeAttributeType;
  [SerializeField]
  private int _BuffValShowType;
  [SerializeField]
  private float[] _BuffVal;
  [SerializeField]
  private int _BuffID;
  [SerializeField]
  private int[] _ActiveCondition;
  [SerializeField]
  private int[] _ActiveNeed;
  [SerializeField]
  private int[] _Amount;
  [SerializeField]
  private int _IconResID;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Description;

  public int ID => this._ID;

  public string Name => this._Name;

  public int NodeWeight => this._NodeWeight;

  public int LinkTreeID => this._LinkTreeID;

  public int Level => this._Level;

  public int RRLimit => this._RRLimit;

  public int UnlockSystem => this._UnlockSystem;

  public int[] PreLimitPoints => this._PreLimitPoints;

  public int[] PostLimitPoint => this._PostLimitPoint;

  public TechTreeBuffType TechTreeBuffType => this._TechTreeBuffType;

  public AttributeType[] TechTreeAttributeType => this._TechTreeAttributeType;

  public int BuffValShowType => this._BuffValShowType;

  public float[] BuffVal => this._BuffVal;

  public int BuffID => this._BuffID;

  public int[] ActiveCondition => this._ActiveCondition;

  public int[] ActiveNeed => this._ActiveNeed;

  public int[] Amount => this._Amount;

  public int IconResID => this._IconResID;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Description => LanguageManager.GetText(this._Description);

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescriptionLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Description, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
