// Decompiled with JetBrains decompiler
// Type: TPSData.WeaponSht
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
public class WeaponSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ItemId;
  [SerializeField]
  private ElementFlag[] _WeaponElementFlag;
  [SerializeField]
  private float[] _WeaponElementFlagDmg;
  [SerializeField]
  private float _WeaponElementFlagDmgFix;
  [SerializeField]
  private float[] _WeaponElementFlagDmg0;
  [SerializeField]
  private float[] _WeaponElementFlagDmg1;
  [SerializeField]
  private float[] _WeaponElementFlagDmg2;
  [SerializeField]
  private float[] _WeaponElementFlagDmg3;
  [SerializeField]
  private float[] _WeaponElementFlagDmg4;
  [SerializeField]
  private float[] _WeaponElementFlagDmg5;
  [SerializeField]
  private float[] _WeaponElementFlagDmg6;
  [SerializeField]
  private float[] _WeaponElementFlagDmg7;
  [SerializeField]
  private float[] _WeaponElementFlagDmg8;
  [SerializeField]
  private float[] _WeaponElementFlagDmg9;
  [SerializeField]
  private float[] _WeaponElementFlagDmg10;
  [SerializeField]
  private float[] _RangeElementFlagDmg0;
  [SerializeField]
  private float[] _RangeElementFlagDmg1;
  [SerializeField]
  private float[] _RangeElementFlagDmg2;
  [SerializeField]
  private float[] _RangeElementFlagDmg3;
  [SerializeField]
  private float[] _RangeElementFlagDmg4;
  [SerializeField]
  private float[] _RangeElementFlagDmg5;
  [SerializeField]
  private float[] _RangeElementFlagDmg6;
  [SerializeField]
  private float[] _RangeElementFlagDmg7;
  [SerializeField]
  private float[] _RangeElementFlagDmg8;
  [SerializeField]
  private float[] _RangeElementFlagDmg9;
  [SerializeField]
  private float[] _RangeElementFlagDmg10;
  [SerializeField]
  private float[] _ChargeWeaponElementFlagDmgFix;
  [SerializeField]
  private float[] _RangeWeaponElementFlagDmgFix;
  [SerializeField]
  private float _DotDuration;
  [SerializeField]
  private float _ComboDuration;
  [SerializeField]
  private float _MeleeComboTime;
  [SerializeField]
  private float _ComboAtkFix;
  [SerializeField]
  private float _AddComboChance;
  [SerializeField]
  private float _InitialCombo;
  [SerializeField]
  private float _HAEfficiency;
  [SerializeField]
  private float _HADmgFix;
  [SerializeField]
  private float _SlamDmgFix;
  [SerializeField]
  private float _HeavySlamDmgFix;
  [SerializeField]
  private float _SwordWaveRange;
  [SerializeField]
  private float _SwordWaveDmgFix;
  [SerializeField]
  private BrandType _WeaponBrand;
  [SerializeField]
  private PolarityType[] _WeaponPolarity;
  [SerializeField]
  private string[] _ExtraSlot;
  [SerializeField]
  private int[] _Character;
  [SerializeField]
  private int _Frame;
  [SerializeField]
  private int _UnlockMR;
  [SerializeField]
  private RivenType _RivenType;
  [SerializeField]
  private int _Rare;
  [SerializeField]
  private TPSData.ModType[] _ModType;
  [SerializeField]
  private TPSData.ModType _WeaponAudioType;
  [SerializeField]
  private TPSData.WeaponType[] _WeaponType;
  [SerializeField]
  private int[] _WeaponType2;
  [SerializeField]
  private float _Attack;
  [SerializeField]
  private float _AttackFix;
  [SerializeField]
  private float _AtkFix;
  [SerializeField]
  private float _HpDamageAttackFix;
  [SerializeField]
  private float _ShieldDamageAttackFix;
  [SerializeField]
  private float _RealWeaponDmg;
  [SerializeField]
  private float _RealCrossHair;
  [SerializeField]
  private float _DmgRange;
  [SerializeField]
  private float[] _ChargeDmgRangeFix;
  [SerializeField]
  private float[] _RangeDmgRangeFix;
  [SerializeField]
  private float _HitRecoveryPower;
  [SerializeField]
  private float _AttackRigidity;
  [SerializeField]
  private float _BulletSpeed;
  [SerializeField]
  private float _MinAtkSpd;
  [SerializeField]
  private float _AtkSpd;
  [SerializeField]
  private float _MaxAtkSpd;
  [SerializeField]
  private float _PierceRate;
  [SerializeField]
  private float _Pierce;
  [SerializeField]
  private float _ExtraAttachFix;
  [SerializeField]
  private FireMode _FireMode;
  [SerializeField]
  private float _TriggerRate;
  [SerializeField]
  private float[] _ChargeTriggerRateFix;
  [SerializeField]
  private float[] _RangeTriggerRateFix;
  [SerializeField]
  private float _Crit;
  [SerializeField]
  private float _CritMult;
  [SerializeField]
  private float[] _ChargeCritFix;
  [SerializeField]
  private float[] _ChargeCritMultFix;
  [SerializeField]
  private float[] _RangeCritFix;
  [SerializeField]
  private float[] _RangeCritMultFix;
  [SerializeField]
  private float _SpecialAtk1;
  [SerializeField]
  private float _SpecialAtk2;
  [SerializeField]
  private float _SpecialAtk3;
  [SerializeField]
  private float _SpecialAtk4;
  [SerializeField]
  private float _AttackDistance;
  [SerializeField]
  private float _AutoFireDistance;
  [SerializeField]
  private float _OutOfDistance;
  [SerializeField]
  private float _OptimalRange;
  [SerializeField]
  private float _MaxAttenuationRange;
  [SerializeField]
  private float _AttenuationFix;
  [SerializeField]
  private float _MAXAttenuationFix;
  [SerializeField]
  private float _AARange;
  [SerializeField]
  private float _AimAssistAngle;
  [SerializeField]
  private float _MaxAimAssistAngle;
  [SerializeField]
  private float _VertRecoilFix;
  [SerializeField]
  private float _HoriRecoilFix;
  [SerializeField]
  private float _CrosshairRange;
  [SerializeField]
  private float _VertRecoil;
  [SerializeField]
  private float _HoriRecoil;
  [SerializeField]
  private float _WPFrontMultiplier;
  [SerializeField]
  private float _WPBackCirtMultiplier;
  [SerializeField]
  private int[] _TriggerEffect;
  [SerializeField]
  private int _MinAmmo;
  [SerializeField]
  private int _MaxAmmo;
  [SerializeField]
  private int _AmmoLimit;
  [SerializeField]
  private int _Shrapnel;
  [SerializeField]
  private float _Refire;
  [SerializeField]
  private int _ReloadTime;
  [SerializeField]
  private int _ChargeTime;
  [SerializeField]
  private int _SkillN1;
  [SerializeField]
  private int _SkillN2;
  [SerializeField]
  private int[] _SkillNList;
  [SerializeField]
  private int _Skill_AC;
  [SerializeField]
  private float[] _WPElementDmgFix;
  [SerializeField]
  private float[] _AimUISize;
  [SerializeField]
  private int _Model;
  [SerializeField]
  private int _ShowModel;
  [SerializeField]
  private int[] _ModelGroup;
  [SerializeField]
  private int _AimUI;
  [SerializeField]
  private int _AimFocusUI;
  [SerializeField]
  private float _OpticalMagnification;
  [SerializeField]
  private int _CurGear;
  [SerializeField]
  private float _RealReloadRatio;
  [SerializeField]
  private int _ReloadUI;
  [SerializeField]
  private int _HitMarker;
  [SerializeField]
  private int _HitMarkerWeak;
  [SerializeField]
  private int _HitMarkerKill;
  [SerializeField]
  private int _HitMarkerWeakKill;
  [SerializeField]
  private float _AddEnergy;
  [SerializeField]
  private int _WeaponSketchUI;
  [SerializeField]
  private int _Craft;
  [SerializeField]
  private int _CraftQuest;
  [SerializeField]
  private int[] _ResistMod;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private float _TendencyFix;
  [SerializeField]
  private int _ShopItemID;
  [SerializeField]
  private int _DamageTextMaxExitCount;
  [SerializeField]
  private int _WeaponRare;
  [SerializeField]
  private int _ModWildOfferPoolID;
  [SerializeField]
  private int _FocusIcon;
  [SerializeField]
  private int _WeaponSkin;
  [SerializeField]
  private int _WeaponInscription;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _Story;
  [SerializeField]
  private int _BPColorTypeDesc;
  [SerializeField]
  private string[] _WeaponValueApply;
  [SerializeField]
  private int _ResearchPoint;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ItemId => this._ItemId;

  public ElementFlag[] WeaponElementFlag => this._WeaponElementFlag;

  public float[] WeaponElementFlagDmg => this._WeaponElementFlagDmg;

  public float WeaponElementFlagDmgFix => this._WeaponElementFlagDmgFix;

  public float[] WeaponElementFlagDmg0 => this._WeaponElementFlagDmg0;

  public float[] WeaponElementFlagDmg1 => this._WeaponElementFlagDmg1;

  public float[] WeaponElementFlagDmg2 => this._WeaponElementFlagDmg2;

  public float[] WeaponElementFlagDmg3 => this._WeaponElementFlagDmg3;

  public float[] WeaponElementFlagDmg4 => this._WeaponElementFlagDmg4;

  public float[] WeaponElementFlagDmg5 => this._WeaponElementFlagDmg5;

  public float[] WeaponElementFlagDmg6 => this._WeaponElementFlagDmg6;

  public float[] WeaponElementFlagDmg7 => this._WeaponElementFlagDmg7;

  public float[] WeaponElementFlagDmg8 => this._WeaponElementFlagDmg8;

  public float[] WeaponElementFlagDmg9 => this._WeaponElementFlagDmg9;

  public float[] WeaponElementFlagDmg10 => this._WeaponElementFlagDmg10;

  public float[] RangeElementFlagDmg0 => this._RangeElementFlagDmg0;

  public float[] RangeElementFlagDmg1 => this._RangeElementFlagDmg1;

  public float[] RangeElementFlagDmg2 => this._RangeElementFlagDmg2;

  public float[] RangeElementFlagDmg3 => this._RangeElementFlagDmg3;

  public float[] RangeElementFlagDmg4 => this._RangeElementFlagDmg4;

  public float[] RangeElementFlagDmg5 => this._RangeElementFlagDmg5;

  public float[] RangeElementFlagDmg6 => this._RangeElementFlagDmg6;

  public float[] RangeElementFlagDmg7 => this._RangeElementFlagDmg7;

  public float[] RangeElementFlagDmg8 => this._RangeElementFlagDmg8;

  public float[] RangeElementFlagDmg9 => this._RangeElementFlagDmg9;

  public float[] RangeElementFlagDmg10 => this._RangeElementFlagDmg10;

  public float[] ChargeWeaponElementFlagDmgFix => this._ChargeWeaponElementFlagDmgFix;

  public float[] RangeWeaponElementFlagDmgFix => this._RangeWeaponElementFlagDmgFix;

  public float DotDuration => this._DotDuration;

  public float ComboDuration => this._ComboDuration;

  public float MeleeComboTime => this._MeleeComboTime;

  public float ComboAtkFix => this._ComboAtkFix;

  public float AddComboChance => this._AddComboChance;

  public float InitialCombo => this._InitialCombo;

  public float HAEfficiency => this._HAEfficiency;

  public float HADmgFix => this._HADmgFix;

  public float SlamDmgFix => this._SlamDmgFix;

  public float HeavySlamDmgFix => this._HeavySlamDmgFix;

  public float SwordWaveRange => this._SwordWaveRange;

  public float SwordWaveDmgFix => this._SwordWaveDmgFix;

  public BrandType WeaponBrand => this._WeaponBrand;

  public PolarityType[] WeaponPolarity => this._WeaponPolarity;

  public string[] ExtraSlot => this._ExtraSlot;

  public int[] Character => this._Character;

  public int Frame => this._Frame;

  public int UnlockMR => this._UnlockMR;

  public RivenType RivenType => this._RivenType;

  public int Rare => this._Rare;

  public TPSData.ModType[] ModType => this._ModType;

  public TPSData.ModType WeaponAudioType => this._WeaponAudioType;

  public TPSData.WeaponType[] WeaponType => this._WeaponType;

  public int[] WeaponType2 => this._WeaponType2;

  public float Attack => this._Attack;

  public float AttackFix => this._AttackFix;

  public float AtkFix => this._AtkFix;

  public float HpDamageAttackFix => this._HpDamageAttackFix;

  public float ShieldDamageAttackFix => this._ShieldDamageAttackFix;

  public float RealWeaponDmg => this._RealWeaponDmg;

  public float RealCrossHair => this._RealCrossHair;

  public float DmgRange => this._DmgRange;

  public float[] ChargeDmgRangeFix => this._ChargeDmgRangeFix;

  public float[] RangeDmgRangeFix => this._RangeDmgRangeFix;

  public float HitRecoveryPower => this._HitRecoveryPower;

  public float AttackRigidity => this._AttackRigidity;

  public float BulletSpeed => this._BulletSpeed;

  public float MinAtkSpd => this._MinAtkSpd;

  public float AtkSpd => this._AtkSpd;

  public float MaxAtkSpd => this._MaxAtkSpd;

  public float PierceRate => this._PierceRate;

  public float Pierce => this._Pierce;

  public float ExtraAttachFix => this._ExtraAttachFix;

  public FireMode FireMode => this._FireMode;

  public float TriggerRate => this._TriggerRate;

  public float[] ChargeTriggerRateFix => this._ChargeTriggerRateFix;

  public float[] RangeTriggerRateFix => this._RangeTriggerRateFix;

  public float Crit => this._Crit;

  public float CritMult => this._CritMult;

  public float[] ChargeCritFix => this._ChargeCritFix;

  public float[] ChargeCritMultFix => this._ChargeCritMultFix;

  public float[] RangeCritFix => this._RangeCritFix;

  public float[] RangeCritMultFix => this._RangeCritMultFix;

  public float SpecialAtk1 => this._SpecialAtk1;

  public float SpecialAtk2 => this._SpecialAtk2;

  public float SpecialAtk3 => this._SpecialAtk3;

  public float SpecialAtk4 => this._SpecialAtk4;

  public float AttackDistance => this._AttackDistance;

  public float AutoFireDistance => this._AutoFireDistance;

  public float OutOfDistance => this._OutOfDistance;

  public float OptimalRange => this._OptimalRange;

  public float MaxAttenuationRange => this._MaxAttenuationRange;

  public float AttenuationFix => this._AttenuationFix;

  public float MAXAttenuationFix => this._MAXAttenuationFix;

  public float AARange => this._AARange;

  public float AimAssistAngle => this._AimAssistAngle;

  public float MaxAimAssistAngle => this._MaxAimAssistAngle;

  public float VertRecoilFix => this._VertRecoilFix;

  public float HoriRecoilFix => this._HoriRecoilFix;

  public float CrosshairRange => this._CrosshairRange;

  public float VertRecoil => this._VertRecoil;

  public float HoriRecoil => this._HoriRecoil;

  public float WPFrontMultiplier => this._WPFrontMultiplier;

  public float WPBackCirtMultiplier => this._WPBackCirtMultiplier;

  public int[] TriggerEffect => this._TriggerEffect;

  public int MinAmmo => this._MinAmmo;

  public int MaxAmmo => this._MaxAmmo;

  public int AmmoLimit => this._AmmoLimit;

  public int Shrapnel => this._Shrapnel;

  public float Refire => this._Refire;

  public int ReloadTime => this._ReloadTime;

  public int ChargeTime => this._ChargeTime;

  public int SkillN1 => this._SkillN1;

  public int SkillN2 => this._SkillN2;

  public int[] SkillNList => this._SkillNList;

  public int Skill_AC => this._Skill_AC;

  public float[] WPElementDmgFix => this._WPElementDmgFix;

  public float[] AimUISize => this._AimUISize;

  public int Model => this._Model;

  public int ShowModel => this._ShowModel;

  public int[] ModelGroup => this._ModelGroup;

  public int AimUI => this._AimUI;

  public int AimFocusUI => this._AimFocusUI;

  public float OpticalMagnification => this._OpticalMagnification;

  public int CurGear => this._CurGear;

  public float RealReloadRatio => this._RealReloadRatio;

  public int ReloadUI => this._ReloadUI;

  public int HitMarker => this._HitMarker;

  public int HitMarkerWeak => this._HitMarkerWeak;

  public int HitMarkerKill => this._HitMarkerKill;

  public int HitMarkerWeakKill => this._HitMarkerWeakKill;

  public float AddEnergy => this._AddEnergy;

  public int WeaponSketchUI => this._WeaponSketchUI;

  public int Craft => this._Craft;

  public int CraftQuest => this._CraftQuest;

  public int[] ResistMod => this._ResistMod;

  public int Icon => this._Icon;

  public float TendencyFix => this._TendencyFix;

  public int ShopItemID => this._ShopItemID;

  public int DamageTextMaxExitCount => this._DamageTextMaxExitCount;

  public int WeaponRare => this._WeaponRare;

  public int ModWildOfferPoolID => this._ModWildOfferPoolID;

  public int FocusIcon => this._FocusIcon;

  public int WeaponSkin => this._WeaponSkin;

  public int WeaponInscription => this._WeaponInscription;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string Story => LanguageManager.GetSubText(this._Story);

  public string BPColorTypeDesc => LanguageManager.GetBPText(this._BPColorTypeDesc);

  public string[] WeaponValueApply => this._WeaponValueApply;

  public int ResearchPoint => this._ResearchPoint;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetStoryLg(params string[] strs) => LanguageManager.GetSubText(this._Story, strs);

  public string GetBPColorTypeDescLg(params string[] strs)
  {
    return LanguageManager.GetBPText(this._BPColorTypeDesc, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
