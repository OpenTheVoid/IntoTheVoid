// Decompiled with JetBrains decompiler
// Type: TPSData.FrameSht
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
public class FrameSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _VersionControl;
  [SerializeField]
  private int _Rare;
  [SerializeField]
  private float _MaxHp;
  [SerializeField]
  private float _Armor;
  [SerializeField]
  private float _CurEnergy;
  [SerializeField]
  private float _MaxEnergy;
  [SerializeField]
  private float _MoveSpd;
  [SerializeField]
  private float _DroppingAbsorb;
  [SerializeField]
  private int _Luck;
  [SerializeField]
  private int _UnlockMR;
  [SerializeField]
  private PolarityType[] _DefaultPolarity;
  [SerializeField]
  private ElementFlag[] _FrameElementFlag;
  [SerializeField]
  private BrandType _FrameBrand;
  [SerializeField]
  private int _ShowTeam;
  [SerializeField]
  private int[] _LabelGroup;
  [SerializeField]
  private TPSData.ModType[] _ModType;
  [SerializeField]
  private RivenType _RivenType;
  [SerializeField]
  private AttributeType[] _UpAttribute;
  [SerializeField]
  private float _MaxStamina;
  [SerializeField]
  private float _StaminaReg;
  [SerializeField]
  private float _MaxShd;
  [SerializeField]
  private float _CDReduce;
  [SerializeField]
  private float _SkillRDmg;
  [SerializeField]
  private float _SkillRDuration;
  [SerializeField]
  private float _SkillRRange;
  [SerializeField]
  private float _FrameShrapnelFix;
  [SerializeField]
  private float _FrameCirt;
  [SerializeField]
  private float _FrameCirtMult;
  [SerializeField]
  private float _FrameTriggerRate;
  [SerializeField]
  private float _SpellRigidity;
  [SerializeField]
  private float _SelfDebuffTime;
  [SerializeField]
  private float _EnemyDebuffTime;
  [SerializeField]
  private float _GravityCorrectionFix;
  [SerializeField]
  private float _SkillRCost;
  [SerializeField]
  private float _SkillIntervalTime;
  [SerializeField]
  private float _MovementSpeed;
  [SerializeField]
  private float _DefFix;
  [SerializeField]
  private float _DmgIncrease;
  [SerializeField]
  private float _InsideWEFDmgFix;
  [SerializeField]
  private float _LootEffect;
  [SerializeField]
  private float _HpRegPerSec;
  [SerializeField]
  private float _BonusRate;
  [SerializeField]
  private float _ShdReg;
  [SerializeField]
  private float _ShieldChargingDelay;
  [SerializeField]
  private float _ShieldGatingTiming;
  [SerializeField]
  private float _ShdReInterval;
  [SerializeField]
  private float _EnergyRegPerSec;
  [SerializeField]
  private float _EnergyReg;
  [SerializeField]
  private float _EnergyRegPrepare;
  [SerializeField]
  private float _HenshinFuel;
  [SerializeField]
  private float _MaxFuel;
  [SerializeField]
  private float _FuelCost;
  [SerializeField]
  private float _FuelRegenerate;
  [SerializeField]
  private float _CancelMechaFuelCost;
  [SerializeField]
  private float _BattleSupStartTime;
  [SerializeField]
  private float _BattleSupDuration;
  [SerializeField]
  private float _BattleSupCoolDown;
  [SerializeField]
  private float[] _FMElementDmgFix;
  [SerializeField]
  private int _Character;
  [SerializeField]
  private int _CharacterUI;
  [SerializeField]
  private int _DefSkill_A;
  [SerializeField]
  private int[] _Skill_A_List;
  [SerializeField]
  private int _DefSkill_R;
  [SerializeField]
  private int[] _Skill_R_List;
  [SerializeField]
  private int _DefSkill_P;
  [SerializeField]
  private int[] _Skill_P_List;
  [SerializeField]
  private int _DefSkill_A5;
  [SerializeField]
  private int[] _Skill_A5_List;
  [SerializeField]
  private int[] _Skill_A4;
  [SerializeField]
  private int _Skill_A5;
  [SerializeField]
  private int _FrameASkill;
  [SerializeField]
  private int _FrameRSkill;
  [SerializeField]
  private int _Skill_P1;
  [SerializeField]
  private int[] _Skill_P4;
  [SerializeField]
  private int _FrameSkin;
  [SerializeField]
  private int _DefaultSuit;
  [SerializeField]
  private int[] _FrameSuit;
  [SerializeField]
  private int _DoublJumpSkill;
  [SerializeField]
  private int _ChargeJump;
  [SerializeField]
  private int _ChargeJumpTime;
  [SerializeField]
  private int _ExecuteQTE;
  [SerializeField]
  private int _QutHenshin;
  [SerializeField]
  private int[] _Switch_Skill_N;
  [SerializeField]
  private int _SkillVideoIndex;
  [SerializeField]
  private bool _DisableFocus;
  [SerializeField]
  private bool _DisableReload;
  [SerializeField]
  private int[] _CityBuff;
  [SerializeField]
  private int _Model;
  [SerializeField]
  private int _ShowModel;
  [SerializeField]
  private int _FrameUI;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _AlliedID;
  [SerializeField]
  private float _PlayerNameHeight;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _Story;
  [SerializeField]
  private int[] _ActionGroup;
  [SerializeField]
  private float _ActionZoom;
  [SerializeField]
  private int[] _FreeAvatarItem;
  [SerializeField]
  private int _Craft;
  [SerializeField]
  private int _CraftQuest;
  [SerializeField]
  private int _LinkItemID;
  [SerializeField]
  private int _ShopItemID;
  [SerializeField]
  private int _ModWildOfferPoolID;
  [SerializeField]
  private string _GunPoint;
  [SerializeField]
  private string _GunTail;
  [SerializeField]
  private string[] _ExtraSlot;
  [SerializeField]
  private int[] _ExtraBaseSlot;
  [SerializeField]
  private float _MonsterRadarRange;
  [SerializeField]
  private float _DropsRadarRange;
  [SerializeField]
  private int _ResearchPoint;
  [SerializeField]
  private int _LevelUpResearchPoint;
  [SerializeField]
  private float _FrameTendencyFix;

  public int ID => this._ID;

  public string Name => this._Name;

  public int VersionControl => this._VersionControl;

  public int Rare => this._Rare;

  public float MaxHp => this._MaxHp;

  public float Armor => this._Armor;

  public float CurEnergy => this._CurEnergy;

  public float MaxEnergy => this._MaxEnergy;

  public float MoveSpd => this._MoveSpd;

  public float DroppingAbsorb => this._DroppingAbsorb;

  public int Luck => this._Luck;

  public int UnlockMR => this._UnlockMR;

  public PolarityType[] DefaultPolarity => this._DefaultPolarity;

  public ElementFlag[] FrameElementFlag => this._FrameElementFlag;

  public BrandType FrameBrand => this._FrameBrand;

  public int ShowTeam => this._ShowTeam;

  public int[] LabelGroup => this._LabelGroup;

  public TPSData.ModType[] ModType => this._ModType;

  public RivenType RivenType => this._RivenType;

  public AttributeType[] UpAttribute => this._UpAttribute;

  public float MaxStamina => this._MaxStamina;

  public float StaminaReg => this._StaminaReg;

  public float MaxShd => this._MaxShd;

  public float CDReduce => this._CDReduce;

  public float SkillRDmg => this._SkillRDmg;

  public float SkillRDuration => this._SkillRDuration;

  public float SkillRRange => this._SkillRRange;

  public float FrameShrapnelFix => this._FrameShrapnelFix;

  public float FrameCirt => this._FrameCirt;

  public float FrameCirtMult => this._FrameCirtMult;

  public float FrameTriggerRate => this._FrameTriggerRate;

  public float SpellRigidity => this._SpellRigidity;

  public float SelfDebuffTime => this._SelfDebuffTime;

  public float EnemyDebuffTime => this._EnemyDebuffTime;

  public float GravityCorrectionFix => this._GravityCorrectionFix;

  public float SkillRCost => this._SkillRCost;

  public float SkillIntervalTime => this._SkillIntervalTime;

  public float MovementSpeed => this._MovementSpeed;

  public float DefFix => this._DefFix;

  public float DmgIncrease => this._DmgIncrease;

  public float InsideWEFDmgFix => this._InsideWEFDmgFix;

  public float LootEffect => this._LootEffect;

  public float HpRegPerSec => this._HpRegPerSec;

  public float BonusRate => this._BonusRate;

  public float ShdReg => this._ShdReg;

  public float ShieldChargingDelay => this._ShieldChargingDelay;

  public float ShieldGatingTiming => this._ShieldGatingTiming;

  public float ShdReInterval => this._ShdReInterval;

  public float EnergyRegPerSec => this._EnergyRegPerSec;

  public float EnergyReg => this._EnergyReg;

  public float EnergyRegPrepare => this._EnergyRegPrepare;

  public float HenshinFuel => this._HenshinFuel;

  public float MaxFuel => this._MaxFuel;

  public float FuelCost => this._FuelCost;

  public float FuelRegenerate => this._FuelRegenerate;

  public float CancelMechaFuelCost => this._CancelMechaFuelCost;

  public float BattleSupStartTime => this._BattleSupStartTime;

  public float BattleSupDuration => this._BattleSupDuration;

  public float BattleSupCoolDown => this._BattleSupCoolDown;

  public float[] FMElementDmgFix => this._FMElementDmgFix;

  public int Character => this._Character;

  public int CharacterUI => this._CharacterUI;

  public int DefSkill_A => this._DefSkill_A;

  public int[] Skill_A_List => this._Skill_A_List;

  public int DefSkill_R => this._DefSkill_R;

  public int[] Skill_R_List => this._Skill_R_List;

  public int DefSkill_P => this._DefSkill_P;

  public int[] Skill_P_List => this._Skill_P_List;

  public int DefSkill_A5 => this._DefSkill_A5;

  public int[] Skill_A5_List => this._Skill_A5_List;

  public int[] Skill_A4 => this._Skill_A4;

  public int Skill_A5 => this._Skill_A5;

  public int FrameASkill => this._FrameASkill;

  public int FrameRSkill => this._FrameRSkill;

  public int Skill_P1 => this._Skill_P1;

  public int[] Skill_P4 => this._Skill_P4;

  public int FrameSkin => this._FrameSkin;

  public int DefaultSuit => this._DefaultSuit;

  public int[] FrameSuit => this._FrameSuit;

  public int DoublJumpSkill => this._DoublJumpSkill;

  public int ChargeJump => this._ChargeJump;

  public int ChargeJumpTime => this._ChargeJumpTime;

  public int ExecuteQTE => this._ExecuteQTE;

  public int QutHenshin => this._QutHenshin;

  public int[] Switch_Skill_N => this._Switch_Skill_N;

  public int SkillVideoIndex => this._SkillVideoIndex;

  public bool DisableFocus => this._DisableFocus;

  public bool DisableReload => this._DisableReload;

  public int[] CityBuff => this._CityBuff;

  public int Model => this._Model;

  public int ShowModel => this._ShowModel;

  public int FrameUI => this._FrameUI;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public int AlliedID => this._AlliedID;

  public float PlayerNameHeight => this._PlayerNameHeight;

  public string Describe => LanguageManager.GetText(this._Describe);

  public string Story => LanguageManager.GetSubText(this._Story);

  public int[] ActionGroup => this._ActionGroup;

  public float ActionZoom => this._ActionZoom;

  public int[] FreeAvatarItem => this._FreeAvatarItem;

  public int Craft => this._Craft;

  public int CraftQuest => this._CraftQuest;

  public int LinkItemID => this._LinkItemID;

  public int ShopItemID => this._ShopItemID;

  public int ModWildOfferPoolID => this._ModWildOfferPoolID;

  public string GunPoint => this._GunPoint;

  public string GunTail => this._GunTail;

  public string[] ExtraSlot => this._ExtraSlot;

  public int[] ExtraBaseSlot => this._ExtraBaseSlot;

  public float MonsterRadarRange => this._MonsterRadarRange;

  public float DropsRadarRange => this._DropsRadarRange;

  public int ResearchPoint => this._ResearchPoint;

  public int LevelUpResearchPoint => this._LevelUpResearchPoint;

  public float FrameTendencyFix => this._FrameTendencyFix;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetStoryLg(params string[] strs) => LanguageManager.GetSubText(this._Story, strs);

  public override void OnAfterSerialized()
  {
  }
}
