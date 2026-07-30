// Decompiled with JetBrains decompiler
// Type: TPSData.BuffSht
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
public class BuffSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private string _EditorPath;
  [SerializeField]
  private BuffType _BuffType;
  [SerializeField]
  private BuffCategory _BuffCategory;
  [SerializeField]
  private ModSide _ModSide;
  [SerializeField]
  private bool _SingleLayerRemove;
  [SerializeField]
  private bool _AddNoTRefreshDuration;
  [SerializeField]
  private bool _RemoveNoTRefreshDuration;
  [SerializeField]
  private bool _Permanent;
  [SerializeField]
  private SubBuffType _SubBuffType;
  [SerializeField]
  private BuffEffect _BuffEffect;
  [SerializeField]
  private TPSData.BuffFlag[] _BuffFlag;
  [SerializeField]
  private TPSData.BuffFlag[] _BuffImmuneFlag;
  [SerializeField]
  private TPSData.BuffFlag[] _BuffRemoveFlag;
  [SerializeField]
  private TPSData.BuffTag[] _BuffTag;
  [SerializeField]
  private TPSData.BuffTag[] _BuffImmuneTag;
  [SerializeField]
  private int _MaxStack;
  [SerializeField]
  private int _TagLevel;
  [SerializeField]
  private int _Duration;
  [SerializeField]
  private int _IntervalTime;
  [SerializeField]
  private int _Priority;
  [SerializeField]
  private int _Show;
  [SerializeField]
  private int _RealTime;
  [SerializeField]
  private int[] _ShowBuffID;
  [SerializeField]
  private StateType _ModifyState;
  [SerializeField]
  private TPSData.DmgTag[] _DmgTag;
  [SerializeField]
  private TPSData.AttributeType[] _AttributeType;
  [SerializeField]
  private float[] _ModifyAttributeMult;
  [SerializeField]
  private float[] _ModifyAttributeAdd;
  [SerializeField]
  private float _HitRecoveryPower;
  [SerializeField]
  private int _Resource;
  [SerializeField]
  private string[] _VisualRes;
  [SerializeField]
  private float _TriggerFix;
  [SerializeField]
  private bool _TimeStretch;
  [SerializeField]
  private string[] _BuffValueMultApply;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _SubName;
  [SerializeField]
  private int _SubText;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _InEditor;
  [SerializeField]
  private int _Rare;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public string EditorPath => this._EditorPath;

  public BuffType BuffType => this._BuffType;

  public BuffCategory BuffCategory => this._BuffCategory;

  public ModSide ModSide => this._ModSide;

  public bool SingleLayerRemove => this._SingleLayerRemove;

  public bool AddNoTRefreshDuration => this._AddNoTRefreshDuration;

  public bool RemoveNoTRefreshDuration => this._RemoveNoTRefreshDuration;

  public bool Permanent => this._Permanent;

  public SubBuffType SubBuffType => this._SubBuffType;

  public BuffEffect BuffEffect => this._BuffEffect;

  public TPSData.BuffFlag[] BuffFlag => this._BuffFlag;

  public TPSData.BuffFlag[] BuffImmuneFlag => this._BuffImmuneFlag;

  public TPSData.BuffFlag[] BuffRemoveFlag => this._BuffRemoveFlag;

  public TPSData.BuffTag[] BuffTag => this._BuffTag;

  public TPSData.BuffTag[] BuffImmuneTag => this._BuffImmuneTag;

  public int MaxStack => this._MaxStack;

  public int TagLevel => this._TagLevel;

  public int Duration => this._Duration;

  public int IntervalTime => this._IntervalTime;

  public int Priority => this._Priority;

  public int Show => this._Show;

  public int RealTime => this._RealTime;

  public int[] ShowBuffID => this._ShowBuffID;

  public StateType ModifyState => this._ModifyState;

  public TPSData.DmgTag[] DmgTag => this._DmgTag;

  public TPSData.AttributeType[] AttributeType => this._AttributeType;

  public float[] ModifyAttributeMult => this._ModifyAttributeMult;

  public float[] ModifyAttributeAdd => this._ModifyAttributeAdd;

  public float HitRecoveryPower => this._HitRecoveryPower;

  public int Resource => this._Resource;

  public string[] VisualRes => this._VisualRes;

  public float TriggerFix => this._TriggerFix;

  public bool TimeStretch => this._TimeStretch;

  public string[] BuffValueMultApply => this._BuffValueMultApply;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string SubName => LanguageManager.GetSubName(this._SubName);

  public string SubText => LanguageManager.GetSubText(this._SubText);

  public int Icon => this._Icon;

  public int InEditor => this._InEditor;

  public int Rare => this._Rare;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetSubNameLg(params string[] strs)
  {
    return LanguageManager.GetSubName(this._SubName, strs);
  }

  public string GetSubTextLg(params string[] strs)
  {
    return LanguageManager.GetSubText(this._SubText, strs);
  }

  public override void OnAfterSerialized() => this.OptimizeStringFields();
}
