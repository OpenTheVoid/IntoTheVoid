// Decompiled with JetBrains decompiler
// Type: TPSData.ModSht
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
public class ModSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ModSlotType _ModSlotType;
  [SerializeField]
  private int _ModShow;
  [SerializeField]
  private int[] _WhereToufang;
  [SerializeField]
  private string _PrimeIfnot;
  [SerializeField]
  private int _JumpItemId;
  [SerializeField]
  private int _SetNumber;
  [SerializeField]
  private float _BasePoint;
  [SerializeField]
  private string _Tips;
  [SerializeField]
  private int _Rare;
  [SerializeField]
  private PolarityType _PolarityType;
  [SerializeField]
  private TechTreeBuffType[] _TechTreeBuffTypeList;
  [SerializeField]
  private float[] _TechTreeBuffTypeValue;
  [SerializeField]
  private int _UnitID;
  [SerializeField]
  private int _Sametype;
  [SerializeField]
  private int _LogSameType;
  [SerializeField]
  private int[] _ItemID;
  [SerializeField]
  private ModCategory _ModCategory;
  [SerializeField]
  private ModType _ModType;
  [SerializeField]
  private ModType _UIModType;
  [SerializeField]
  private ModCardTrait _ModCardTrait;
  [SerializeField]
  private TPSData.AttributeType[] _ModAttributeType;
  [SerializeField]
  private int _MaxLv;
  [SerializeField]
  private int _ModBuff;
  [SerializeField]
  private int _Electricity;
  [SerializeField]
  private ElementFlag _ElementPick;
  [SerializeField]
  private TPSData.AttributeType[] _TriggerType;
  [SerializeField]
  private TPSData.AttributeType[] _AttributeType;
  [SerializeField]
  private string[] _ModValueMultApply;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _AscendDescribe;
  [SerializeField]
  private int _BPColorTypeDesc;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _BackIcon;
  [SerializeField]
  private RivenType[] _RivenTypePool;
  [SerializeField]
  private int[] _CombinationId;
  [SerializeField]
  private int[] _AdditionObject;
  [SerializeField]
  private int _ExchangeCan;
  [SerializeField]
  private int _ExchangeBaseWeight;

  public int ID => this._ID;

  public string Name => this._Name;

  public ModSlotType ModSlotType => this._ModSlotType;

  public int ModShow => this._ModShow;

  public int[] WhereToufang => this._WhereToufang;

  public string PrimeIfnot => this._PrimeIfnot;

  public int JumpItemId => this._JumpItemId;

  public int SetNumber => this._SetNumber;

  public float BasePoint => this._BasePoint;

  public string Tips => this._Tips;

  public int Rare => this._Rare;

  public PolarityType PolarityType => this._PolarityType;

  public TechTreeBuffType[] TechTreeBuffTypeList => this._TechTreeBuffTypeList;

  public float[] TechTreeBuffTypeValue => this._TechTreeBuffTypeValue;

  public int UnitID => this._UnitID;

  public int Sametype => this._Sametype;

  public int LogSameType => this._LogSameType;

  public int[] ItemID => this._ItemID;

  public ModCategory ModCategory => this._ModCategory;

  public ModType ModType => this._ModType;

  public ModType UIModType => this._UIModType;

  public ModCardTrait ModCardTrait => this._ModCardTrait;

  public TPSData.AttributeType[] ModAttributeType => this._ModAttributeType;

  public int MaxLv => this._MaxLv;

  public int ModBuff => this._ModBuff;

  public int Electricity => this._Electricity;

  public ElementFlag ElementPick => this._ElementPick;

  public TPSData.AttributeType[] TriggerType => this._TriggerType;

  public TPSData.AttributeType[] AttributeType => this._AttributeType;

  public string[] ModValueMultApply => this._ModValueMultApply;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string AscendDescribe => LanguageManager.GetSubText(this._AscendDescribe);

  public string BPColorTypeDesc => LanguageManager.GetBPText(this._BPColorTypeDesc);

  public int Icon => this._Icon;

  public int BackIcon => this._BackIcon;

  public RivenType[] RivenTypePool => this._RivenTypePool;

  public int[] CombinationId => this._CombinationId;

  public int[] AdditionObject => this._AdditionObject;

  public int ExchangeCan => this._ExchangeCan;

  public int ExchangeBaseWeight => this._ExchangeBaseWeight;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetAscendDescribeLg(params string[] strs)
  {
    return LanguageManager.GetSubText(this._AscendDescribe, strs);
  }

  public string GetBPColorTypeDescLg(params string[] strs)
  {
    return LanguageManager.GetBPText(this._BPColorTypeDesc, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
