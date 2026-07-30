// Decompiled with JetBrains decompiler
// Type: TPSData.CharacterSht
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
public class CharacterSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _OriginChar;
  [SerializeField]
  private CampType _CampType;
  [SerializeField]
  private int _Rare;
  [SerializeField]
  private float _MaxHp;
  [SerializeField]
  private ElementFlag _CharecterElementFlag;
  [SerializeField]
  private float _HpReg;
  [SerializeField]
  private float _MaxEnergy;
  [SerializeField]
  private float _MaxEnergyT1;
  [SerializeField]
  private float _MaxEnergyT2;
  [SerializeField]
  private float _EnergyReg;
  [SerializeField]
  private float _EnergyRegPrepare;
  [SerializeField]
  private float _Attack;
  [SerializeField]
  private float _AttackDistance;
  [SerializeField]
  private float _AtkSpdFix;
  [SerializeField]
  private float _AtkSpd;
  [SerializeField]
  private float _Armor;
  [SerializeField]
  private float _OutsideMoveSpd;
  [SerializeField]
  private float _MoveSpdChange;
  [SerializeField]
  private float _RunScale;
  [SerializeField]
  private float _RunSpdChange;
  [SerializeField]
  private float _FocusSpdChange;
  [SerializeField]
  private float _JumpHeight;
  [SerializeField]
  private float _JumpAddNumber;
  [SerializeField]
  private float _FalterAdd;
  [SerializeField]
  private float _Crit;
  [SerializeField]
  private float _CritMult;
  [SerializeField]
  private float _AimAttackAdd;
  [SerializeField]
  private float _ExtraDmg;
  [SerializeField]
  private float _CDReduce;
  [SerializeField]
  private float _Luck;
  [SerializeField]
  private float _AttenuationFix;
  [SerializeField]
  private float _MAXAttenuationFix;
  [SerializeField]
  private float _CrosshairRange;
  [SerializeField]
  private float _FocusScale;
  [SerializeField]
  private int _DefaultSkin;
  [SerializeField]
  private int[] _SkinList;
  [SerializeField]
  private int _Prefab;
  [SerializeField]
  private int _PrefabShow;
  [SerializeField]
  private int[] _PrefabList;
  [SerializeField]
  private int[] _PrefabShowList;
  [SerializeField]
  private PointType _HitSkeleton;
  [SerializeField]
  private float _ProjectileSpd;
  [SerializeField]
  private int _Skill_T_Qte;
  [SerializeField]
  private int _Skill_R;
  [SerializeField]
  private int _Skill_A1;
  [SerializeField]
  private int _Skill_A2;
  [SerializeField]
  private int _Skill_T1;
  [SerializeField]
  private int _Skill_A4;
  [SerializeField]
  private PolarityType[] _DefaultPolarity;
  [SerializeField]
  private int _Skill_A5;
  [SerializeField]
  private int _Skill_J;
  [SerializeField]
  private int[] _Skill_Reserve;
  [SerializeField]
  private int _Skill_KillReplace;
  [SerializeField]
  private int _Skill_Replace;
  [SerializeField]
  private int _Skill_P1;
  [SerializeField]
  private int _Skill_P2;
  [SerializeField]
  private int[] _Skill_P3;
  [SerializeField]
  private int _ComboBuff;
  [SerializeField]
  private int[] _UpgradeByTalent;
  [SerializeField]
  private int[] _UpgradeByLevel;
  [SerializeField]
  private int[] _TalentLine;
  [SerializeField]
  private AttributeType[] _UpAttribute;
  [SerializeField]
  private TPSData.ModType _WeaponType;
  [SerializeField]
  private int _DefaultWeapon;
  [SerializeField]
  private int[] _TempWeaponList;
  [SerializeField]
  private int[] _ShowWeaponList;
  [SerializeField]
  private int[] _WeaponList;
  [SerializeField]
  private int _DefaultFrame;
  [SerializeField]
  private int[] _TempFrameList;
  [SerializeField]
  private int[] _ShowFrameList;
  [SerializeField]
  private int[] _FrameList;
  [SerializeField]
  private BrandType _Alignment;
  [SerializeField]
  private int _Threat;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _ShowName2;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _CharIcon;
  [SerializeField]
  private int _CharCardIcon;
  [SerializeField]
  private int _CharacterUI;
  [SerializeField]
  private int _DoorIcon;
  [SerializeField]
  private int _DoorIcon2;
  [SerializeField]
  private TPSData.ModType[] _ModType;
  [SerializeField]
  private int _UnlockMR;
  [SerializeField]
  private int _Craft;
  [SerializeField]
  private int _CraftQuest;
  [SerializeField]
  private string _PlayerNum;
  [SerializeField]
  private int _ShopItemID;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int OriginChar => this._OriginChar;

  public CampType CampType => this._CampType;

  public int Rare => this._Rare;

  public float MaxHp => this._MaxHp;

  public ElementFlag CharecterElementFlag => this._CharecterElementFlag;

  public float HpReg => this._HpReg;

  public float MaxEnergy => this._MaxEnergy;

  public float MaxEnergyT1 => this._MaxEnergyT1;

  public float MaxEnergyT2 => this._MaxEnergyT2;

  public float EnergyReg => this._EnergyReg;

  public float EnergyRegPrepare => this._EnergyRegPrepare;

  public float Attack => this._Attack;

  public float AttackDistance => this._AttackDistance;

  public float AtkSpdFix => this._AtkSpdFix;

  public float AtkSpd => this._AtkSpd;

  public float Armor => this._Armor;

  public float OutsideMoveSpd => this._OutsideMoveSpd;

  public float MoveSpdChange => this._MoveSpdChange;

  public float RunScale => this._RunScale;

  public float RunSpdChange => this._RunSpdChange;

  public float FocusSpdChange => this._FocusSpdChange;

  public float JumpHeight => this._JumpHeight;

  public float JumpAddNumber => this._JumpAddNumber;

  public float FalterAdd => this._FalterAdd;

  public float Crit => this._Crit;

  public float CritMult => this._CritMult;

  public float AimAttackAdd => this._AimAttackAdd;

  public float ExtraDmg => this._ExtraDmg;

  public float CDReduce => this._CDReduce;

  public float Luck => this._Luck;

  public float AttenuationFix => this._AttenuationFix;

  public float MAXAttenuationFix => this._MAXAttenuationFix;

  public float CrosshairRange => this._CrosshairRange;

  public float FocusScale => this._FocusScale;

  public int DefaultSkin => this._DefaultSkin;

  public int[] SkinList => this._SkinList;

  public int Prefab => this._Prefab;

  public int PrefabShow => this._PrefabShow;

  public int[] PrefabList => this._PrefabList;

  public int[] PrefabShowList => this._PrefabShowList;

  public PointType HitSkeleton => this._HitSkeleton;

  public float ProjectileSpd => this._ProjectileSpd;

  public int Skill_T_Qte => this._Skill_T_Qte;

  public int Skill_R => this._Skill_R;

  public int Skill_A1 => this._Skill_A1;

  public int Skill_A2 => this._Skill_A2;

  public int Skill_T1 => this._Skill_T1;

  public int Skill_A4 => this._Skill_A4;

  public PolarityType[] DefaultPolarity => this._DefaultPolarity;

  public int Skill_A5 => this._Skill_A5;

  public int Skill_J => this._Skill_J;

  public int[] Skill_Reserve => this._Skill_Reserve;

  public int Skill_KillReplace => this._Skill_KillReplace;

  public int Skill_Replace => this._Skill_Replace;

  public int Skill_P1 => this._Skill_P1;

  public int Skill_P2 => this._Skill_P2;

  public int[] Skill_P3 => this._Skill_P3;

  public int ComboBuff => this._ComboBuff;

  public int[] UpgradeByTalent => this._UpgradeByTalent;

  public int[] UpgradeByLevel => this._UpgradeByLevel;

  public int[] TalentLine => this._TalentLine;

  public AttributeType[] UpAttribute => this._UpAttribute;

  public TPSData.ModType WeaponType => this._WeaponType;

  public int DefaultWeapon => this._DefaultWeapon;

  public int[] TempWeaponList => this._TempWeaponList;

  public int[] ShowWeaponList => this._ShowWeaponList;

  public int[] WeaponList => this._WeaponList;

  public int DefaultFrame => this._DefaultFrame;

  public int[] TempFrameList => this._TempFrameList;

  public int[] ShowFrameList => this._ShowFrameList;

  public int[] FrameList => this._FrameList;

  public BrandType Alignment => this._Alignment;

  public int Threat => this._Threat;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string ShowName2 => LanguageManager.GetSubName(this._ShowName2);

  public string Describe => LanguageManager.GetText(this._Describe);

  public int CharIcon => this._CharIcon;

  public int CharCardIcon => this._CharCardIcon;

  public int CharacterUI => this._CharacterUI;

  public int DoorIcon => this._DoorIcon;

  public int DoorIcon2 => this._DoorIcon2;

  public TPSData.ModType[] ModType => this._ModType;

  public int UnlockMR => this._UnlockMR;

  public int Craft => this._Craft;

  public int CraftQuest => this._CraftQuest;

  public string PlayerNum => this._PlayerNum;

  public int ShopItemID => this._ShopItemID;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetShowName2Lg(params string[] strs)
  {
    return LanguageManager.GetSubName(this._ShowName2, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
