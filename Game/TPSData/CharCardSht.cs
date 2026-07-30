// Decompiled with JetBrains decompiler
// Type: TPSData.CharCardSht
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
public class CharCardSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private CardType _CardType;
  [SerializeField]
  private string _CardSlot;
  [SerializeField]
  private string _Cardgroup;
  [SerializeField]
  private int _Character;
  [SerializeField]
  private CharLvType _Condition;
  [SerializeField]
  private int _SkillID;
  [SerializeField]
  private int _MaxNumber;
  [SerializeField]
  private int _Flag;
  [SerializeField]
  private TargetFlag[] _Target;
  [SerializeField]
  private int[] _Duration;
  [SerializeField]
  private int[] _CardBuff;
  [SerializeField]
  private int[] _Weight;
  [SerializeField]
  private int[] _Max;
  [SerializeField]
  private int[] _Min;
  [SerializeField]
  private int[] _CPriority;
  [SerializeField]
  private int[] _TPriority;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Level1Describe;
  [SerializeField]
  private int _SubName;
  [SerializeField]
  private int _Level1SubText;
  [SerializeField]
  private string[] _DesShowValue;
  [SerializeField]
  private string[] _SubShowValue;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _SubIcon;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public CardType CardType => this._CardType;

  public string CardSlot => this._CardSlot;

  public string Cardgroup => this._Cardgroup;

  public int Character => this._Character;

  public CharLvType Condition => this._Condition;

  public int SkillID => this._SkillID;

  public int MaxNumber => this._MaxNumber;

  public int Flag => this._Flag;

  public TargetFlag[] Target => this._Target;

  public int[] Duration => this._Duration;

  public int[] CardBuff => this._CardBuff;

  public int[] Weight => this._Weight;

  public int[] Max => this._Max;

  public int[] Min => this._Min;

  public int[] CPriority => this._CPriority;

  public int[] TPriority => this._TPriority;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public int Level1Describe => this._Level1Describe;

  public string SubName => LanguageManager.GetSubName(this._SubName);

  public int Level1SubText => this._Level1SubText;

  public string[] DesShowValue => this._DesShowValue;

  public string[] SubShowValue => this._SubShowValue;

  public int Icon => this._Icon;

  public int SubIcon => this._SubIcon;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetSubNameLg(params string[] strs)
  {
    return LanguageManager.GetSubName(this._SubName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
