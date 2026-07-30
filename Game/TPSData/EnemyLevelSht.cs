// Decompiled with JetBrains decompiler
// Type: TPSData.EnemyLevelSht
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
public class EnemyLevelSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _EnemyID;
  [SerializeField]
  private string _FormalName;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private EnmType _EnmType;
  [SerializeField]
  private FactionType _FactionType;
  [SerializeField]
  private TokenType _TokenType;
  [SerializeField]
  private MaterialType _EnmMaterial;
  [SerializeField]
  private string _Camp;
  [SerializeField]
  private ThreatType _ThreatType;
  [SerializeField]
  private int _BaseLevel;
  [SerializeField]
  private int _DropExp;
  [SerializeField]
  private int _BaseHp;
  [SerializeField]
  private int _BaseShield;
  [SerializeField]
  private int _BaseAttack;
  [SerializeField]
  private int _BaseArmor;
  [SerializeField]
  private float _DmgIncrease;
  [SerializeField]
  private float _DotDuration;
  [SerializeField]
  private float _DefFix;
  [SerializeField]
  private int _Precision;
  [SerializeField]
  private int _Toughness;
  [SerializeField]
  private float _HpDamageAttackFix;
  [SerializeField]
  private float _ShieldDamageAttackFix;
  [SerializeField]
  private float _HpDamageDefFix;
  [SerializeField]
  private float _ShieldDamageDefFix;
  [SerializeField]
  private float _CritFix;
  [SerializeField]
  private float _CritMultFix;
  [SerializeField]
  private float _BonusRate;
  [SerializeField]
  private int _HpReg;
  [SerializeField]
  private ShdType _ShdType;
  [SerializeField]
  private MaterialType _ShdMaterial;
  [SerializeField]
  private float _ShdReg;
  [SerializeField]
  private float _ShdReInterval;
  [SerializeField]
  private int _AttackSpd;
  [SerializeField]
  private float _Seek;
  [SerializeField]
  private int[] _IdealRange;
  [SerializeField]
  private float _MoveSection;
  [SerializeField]
  private int _SkillEnergy;
  [SerializeField]
  private int _Gold;
  [SerializeField]
  private int _Exp;
  [SerializeField]
  private float _FalterClock;
  [SerializeField]
  private float _MaxFalter;
  [SerializeField]
  private float _FalterTime;
  [SerializeField]
  private float _FalterCD;
  [SerializeField]
  private float _ExtraDmg;
  [SerializeField]
  private int _FleeRange;
  [SerializeField]
  private float _GroundHeight;
  [SerializeField]
  private float _Jump;
  [SerializeField]
  private int _JumpHeight;
  [SerializeField]
  private float _Gradient;
  [SerializeField]
  private float _ProjectileSpd;
  [SerializeField]
  private int[] _SkillPs;
  [SerializeField]
  private float _Size;
  [SerializeField]
  private int _Fly;
  [SerializeField]
  private int _BehaviorID;
  [SerializeField]
  private int _BHConfigID;
  [SerializeField]
  private int _BaseThreat;
  [SerializeField]
  private int _Threat;
  [SerializeField]
  private float _MoveSpd;
  [SerializeField]
  private float _PatrolRange;
  [SerializeField]
  private float[] _BHSpd;
  [SerializeField]
  private int _Range;
  [SerializeField]
  private int _ThreatRange;
  [SerializeField]
  private int _Volume;
  [SerializeField]
  private int _HPUI;
  [SerializeField]
  private int _EpicHPType;
  [SerializeField]
  private int _MiniMapIcon;
  [SerializeField]
  private float[] _EnergyDropRate;
  [SerializeField]
  private int[] _EnergyDropAmount;
  [SerializeField]
  private float[] _HealthDropRate;
  [SerializeField]
  private int[] _HealthDropAmount;
  [SerializeField]
  private float[] _ConsumableDropRate;
  [SerializeField]
  private float[] _ConsumableExecuteRate;
  [SerializeField]
  private int _ConsumableDropPool;
  [SerializeField]
  private int[] _ConsumableDropAmount;
  [SerializeField]
  private float _FuelAmount;
  [SerializeField]
  private int[] _ModDropAmount;
  [SerializeField]
  private float[] _ModDropRate;
  [SerializeField]
  private float _DropRelicRate;
  [SerializeField]
  private float[] _EliteRate;
  [SerializeField]
  private EnemyGetGold _EnemyGetGold;
  [SerializeField]
  private int _Cost;
  [SerializeField]
  private int _IsSummoned;
  [SerializeField]
  private int _EntityMiniMapIconType;

  public int ID => this._ID;

  public int EnemyID => this._EnemyID;

  public string FormalName => this._FormalName;

  public string Name => this._Name;

  public EnmType EnmType => this._EnmType;

  public FactionType FactionType => this._FactionType;

  public TokenType TokenType => this._TokenType;

  public MaterialType EnmMaterial => this._EnmMaterial;

  public string Camp => this._Camp;

  public ThreatType ThreatType => this._ThreatType;

  public int BaseLevel => this._BaseLevel;

  public int DropExp => this._DropExp;

  public int BaseHp => this._BaseHp;

  public int BaseShield => this._BaseShield;

  public int BaseAttack => this._BaseAttack;

  public int BaseArmor => this._BaseArmor;

  public float DmgIncrease => this._DmgIncrease;

  public float DotDuration => this._DotDuration;

  public float DefFix => this._DefFix;

  public int Precision => this._Precision;

  public int Toughness => this._Toughness;

  public float HpDamageAttackFix => this._HpDamageAttackFix;

  public float ShieldDamageAttackFix => this._ShieldDamageAttackFix;

  public float HpDamageDefFix => this._HpDamageDefFix;

  public float ShieldDamageDefFix => this._ShieldDamageDefFix;

  public float CritFix => this._CritFix;

  public float CritMultFix => this._CritMultFix;

  public float BonusRate => this._BonusRate;

  public int HpReg => this._HpReg;

  public ShdType ShdType => this._ShdType;

  public MaterialType ShdMaterial => this._ShdMaterial;

  public float ShdReg => this._ShdReg;

  public float ShdReInterval => this._ShdReInterval;

  public int AttackSpd => this._AttackSpd;

  public float Seek => this._Seek;

  public int[] IdealRange => this._IdealRange;

  public float MoveSection => this._MoveSection;

  public int SkillEnergy => this._SkillEnergy;

  public int Gold => this._Gold;

  public int Exp => this._Exp;

  public float FalterClock => this._FalterClock;

  public float MaxFalter => this._MaxFalter;

  public float FalterTime => this._FalterTime;

  public float FalterCD => this._FalterCD;

  public float ExtraDmg => this._ExtraDmg;

  public int FleeRange => this._FleeRange;

  public float GroundHeight => this._GroundHeight;

  public float Jump => this._Jump;

  public int JumpHeight => this._JumpHeight;

  public float Gradient => this._Gradient;

  public float ProjectileSpd => this._ProjectileSpd;

  public int[] SkillPs => this._SkillPs;

  public float Size => this._Size;

  public int Fly => this._Fly;

  public int BehaviorID => this._BehaviorID;

  public int BHConfigID => this._BHConfigID;

  public int BaseThreat => this._BaseThreat;

  public int Threat => this._Threat;

  public float MoveSpd => this._MoveSpd;

  public float PatrolRange => this._PatrolRange;

  public float[] BHSpd => this._BHSpd;

  public int Range => this._Range;

  public int ThreatRange => this._ThreatRange;

  public int Volume => this._Volume;

  public int HPUI => this._HPUI;

  public int EpicHPType => this._EpicHPType;

  public int MiniMapIcon => this._MiniMapIcon;

  public float[] EnergyDropRate => this._EnergyDropRate;

  public int[] EnergyDropAmount => this._EnergyDropAmount;

  public float[] HealthDropRate => this._HealthDropRate;

  public int[] HealthDropAmount => this._HealthDropAmount;

  public float[] ConsumableDropRate => this._ConsumableDropRate;

  public float[] ConsumableExecuteRate => this._ConsumableExecuteRate;

  public int ConsumableDropPool => this._ConsumableDropPool;

  public int[] ConsumableDropAmount => this._ConsumableDropAmount;

  public float FuelAmount => this._FuelAmount;

  public int[] ModDropAmount => this._ModDropAmount;

  public float[] ModDropRate => this._ModDropRate;

  public float DropRelicRate => this._DropRelicRate;

  public float[] EliteRate => this._EliteRate;

  public EnemyGetGold EnemyGetGold => this._EnemyGetGold;

  public int Cost => this._Cost;

  public int IsSummoned => this._IsSummoned;

  public int EntityMiniMapIconType => this._EntityMiniMapIconType;

  public override void OnAfterSerialized() => this.OptimizeStringFields();
}
