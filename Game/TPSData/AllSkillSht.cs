// Decompiled with JetBrains decompiler
// Type: TPSData.AllSkillSht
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
public class AllSkillSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _CharacterSkill;
  [SerializeField]
  private string _EditorPath;
  [SerializeField]
  private SkillModule _Module;
  [SerializeField]
  private int _LinkCharacter;
  [SerializeField]
  private SkillTag _SkillTag;
  [SerializeField]
  private TPSData.DmgTag[] _DmgTag;
  [SerializeField]
  private float _SkillMult;
  [SerializeField]
  private SkillInteractive _Interactive;
  [SerializeField]
  private int _CoolDown;
  [SerializeField]
  private int _ProtectCD;
  [SerializeField]
  private bool _IgnoreCD;
  [SerializeField]
  private int _Stack;
  [SerializeField]
  private float _Tier;
  [SerializeField]
  private int _ChildAnimationValue;
  [SerializeField]
  private string[] _ChildAnimationName;
  [SerializeField]
  private string _UiValue;
  [SerializeField]
  private SkillCost _CostType;
  [SerializeField]
  private TimeCostEnergy _TimeCostEnergy;
  [SerializeField]
  private TimeEnterCD _TimeEnterCD;
  [SerializeField]
  private AnimationType _AnimationType;
  [SerializeField]
  private bool _Reentry;
  [SerializeField]
  private SkillAnimationType _SkillAnimationType;
  [SerializeField]
  private SkillSpeedType _SkillSpeedType;
  [SerializeField]
  private bool _SendOnSkillStart;
  [SerializeField]
  private bool _IntoFocus;
  [SerializeField]
  private bool _ExitFocus;
  [SerializeField]
  private bool _HitSuspend;
  [SerializeField]
  private int _CostValue;
  [SerializeField]
  private int _WeakSkill;
  [SerializeField]
  private int _WeakSkillTime;
  [SerializeField]
  private int[] _SkillSwitchGroup;
  [SerializeField]
  private int _SkillSwitchTime;
  [SerializeField]
  private int _QteEnergyExpireTime;
  [SerializeField]
  private int _QteEnergyMax;
  [SerializeField]
  private int _AISkillRange;
  [SerializeField]
  private float _SkillSpeed;
  [SerializeField]
  private float _Range;
  [SerializeField]
  private float _Duration;
  [SerializeField]
  private float _Dmg;
  [SerializeField]
  private float _IntervalTime;
  [SerializeField]
  private float _RangeFix;
  [SerializeField]
  private float _DurationFix;
  [SerializeField]
  private float _DmgFix;
  [SerializeField]
  private float _IntervalTimeFix;
  [SerializeField]
  private float _SkillCrit;
  [SerializeField]
  private float _SkillCritMult;
  [SerializeField]
  private float _SkillWeaponMult;
  [SerializeField]
  private float _SkillTriggerRate;
  [SerializeField]
  private int[] _Cards;
  [SerializeField]
  private float _TriggerFix;
  [SerializeField]
  private DisableState _DisableState;
  [SerializeField]
  private float _AddEnergy;
  [SerializeField]
  private float _HitRecoveryPower;
  [SerializeField]
  private string[] _SkillValueMultApply;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _SubDescribe;
  [SerializeField]
  private int[] _SkillLabelGroup;
  [SerializeField]
  private int _SkillVideo;
  [SerializeField]
  private int _SkillVocIndex;
  [SerializeField]
  private int[] _OnAddBuffChangeSkill;
  [SerializeField]
  private int _CombatState;
  [SerializeField]
  private float[] _StackMult_R;
  [SerializeField]
  private float[] _StackMult_D;
  [SerializeField]
  private float[] _StackMult_Dmg;
  [SerializeField]
  private float[] _StackMult_IntervalTime;

  public int ID => this._ID;

  public string Name => this._Name;

  public int CharacterSkill => this._CharacterSkill;

  public string EditorPath => this._EditorPath;

  public SkillModule Module => this._Module;

  public int LinkCharacter => this._LinkCharacter;

  public SkillTag SkillTag => this._SkillTag;

  public TPSData.DmgTag[] DmgTag => this._DmgTag;

  public float SkillMult => this._SkillMult;

  public SkillInteractive Interactive => this._Interactive;

  public int CoolDown => this._CoolDown;

  public int ProtectCD => this._ProtectCD;

  public bool IgnoreCD => this._IgnoreCD;

  public int Stack => this._Stack;

  public float Tier => this._Tier;

  public int ChildAnimationValue => this._ChildAnimationValue;

  public string[] ChildAnimationName => this._ChildAnimationName;

  public string UiValue => this._UiValue;

  public SkillCost CostType => this._CostType;

  public TimeCostEnergy TimeCostEnergy => this._TimeCostEnergy;

  public TimeEnterCD TimeEnterCD => this._TimeEnterCD;

  public AnimationType AnimationType => this._AnimationType;

  public bool Reentry => this._Reentry;

  public SkillAnimationType SkillAnimationType => this._SkillAnimationType;

  public SkillSpeedType SkillSpeedType => this._SkillSpeedType;

  public bool SendOnSkillStart => this._SendOnSkillStart;

  public bool IntoFocus => this._IntoFocus;

  public bool ExitFocus => this._ExitFocus;

  public bool HitSuspend => this._HitSuspend;

  public int CostValue => this._CostValue;

  public int WeakSkill => this._WeakSkill;

  public int WeakSkillTime => this._WeakSkillTime;

  public int[] SkillSwitchGroup => this._SkillSwitchGroup;

  public int SkillSwitchTime => this._SkillSwitchTime;

  public int QteEnergyExpireTime => this._QteEnergyExpireTime;

  public int QteEnergyMax => this._QteEnergyMax;

  public int AISkillRange => this._AISkillRange;

  public float SkillSpeed => this._SkillSpeed;

  public float Range => this._Range;

  public float Duration => this._Duration;

  public float Dmg => this._Dmg;

  public float IntervalTime => this._IntervalTime;

  public float RangeFix => this._RangeFix;

  public float DurationFix => this._DurationFix;

  public float DmgFix => this._DmgFix;

  public float IntervalTimeFix => this._IntervalTimeFix;

  public float SkillCrit => this._SkillCrit;

  public float SkillCritMult => this._SkillCritMult;

  public float SkillWeaponMult => this._SkillWeaponMult;

  public float SkillTriggerRate => this._SkillTriggerRate;

  public int[] Cards => this._Cards;

  public float TriggerFix => this._TriggerFix;

  public DisableState DisableState => this._DisableState;

  public float AddEnergy => this._AddEnergy;

  public float HitRecoveryPower => this._HitRecoveryPower;

  public string[] SkillValueMultApply => this._SkillValueMultApply;

  public int Icon => this._Icon;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string SubDescribe => LanguageManager.GetSubText(this._SubDescribe);

  public int[] SkillLabelGroup => this._SkillLabelGroup;

  public int SkillVideo => this._SkillVideo;

  public int SkillVocIndex => this._SkillVocIndex;

  public int[] OnAddBuffChangeSkill => this._OnAddBuffChangeSkill;

  public int CombatState => this._CombatState;

  public float[] StackMult_R => this._StackMult_R;

  public float[] StackMult_D => this._StackMult_D;

  public float[] StackMult_Dmg => this._StackMult_Dmg;

  public float[] StackMult_IntervalTime => this._StackMult_IntervalTime;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetSubDescribeLg(params string[] strs)
  {
    return LanguageManager.GetSubText(this._SubDescribe, strs);
  }

  public override void OnAfterSerialized() => this.OptimizeStringFields();
}
