// Decompiled with JetBrains decompiler
// Type: TPSData.AlliedLevelSht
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
public class AlliedLevelSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _AlliedID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private string _Camp;
  [SerializeField]
  private ThreatType _ThreatType;
  [SerializeField]
  private PolarityType[] _DefaultPolarity;
  [SerializeField]
  private int _AlliedLevel;
  [SerializeField]
  private ElementFlag _InitialElementFlag;
  [SerializeField]
  private float _InitialElementDmg;
  [SerializeField]
  private float _DroppingAbsorb;
  [SerializeField]
  private float _SkillRDmg;
  [SerializeField]
  private float _SkillRDuration;
  [SerializeField]
  private float _SkillRRange;
  [SerializeField]
  private float _MaxHp;
  [SerializeField]
  private float _AtkSpd;
  [SerializeField]
  private float _Attack;
  [SerializeField]
  private float _AtkFix;
  [SerializeField]
  private float _Armor;
  [SerializeField]
  private float _Crit;
  [SerializeField]
  private float _CritMult;
  [SerializeField]
  private float _Shrapnel;
  [SerializeField]
  private float _TriggerRate;
  [SerializeField]
  private float _MaxShd;
  [SerializeField]
  private float _ShdReg;
  [SerializeField]
  private float _ShieldChargingDelay;
  [SerializeField]
  private float _MoveSpd;
  [SerializeField]
  private bool _HpUI;
  [SerializeField]
  private int _HpUIPrefab;
  [SerializeField]
  private float _ResurgenceTime;
  [SerializeField]
  private float _DroneRange;
  [SerializeField]
  private int _AttackSpd;
  [SerializeField]
  private float _TauntedLevel;
  [SerializeField]
  private float _ExtraThreat;
  [SerializeField]
  private int _DmgRange;
  [SerializeField]
  private float _DefFix;
  [SerializeField]
  private float _ExtraDmg;
  [SerializeField]
  private float _DotDuration;
  [SerializeField]
  private float _HpDamageAttackFix;
  [SerializeField]
  private float _ShieldDamageAttackFix;
  [SerializeField]
  private float _HpDamageDefFix;
  [SerializeField]
  private float _ShieldDamageDefFix;
  [SerializeField]
  private int _FleeRange;
  [SerializeField]
  private int _Fly;
  [SerializeField]
  private float _GroundHeight;
  [SerializeField]
  private float _Gradient;
  [SerializeField]
  private float _ProjectileSpd;
  [SerializeField]
  private float _BattleSupStartTime;
  [SerializeField]
  private float _BattleSupDuration;
  [SerializeField]
  private float _BattleSupCoolDown;
  [SerializeField]
  private int[] _SkillPs;
  [SerializeField]
  private int _BehaviorID;

  public int ID => this._ID;

  public int AlliedID => this._AlliedID;

  public string Name => this._Name;

  public string Camp => this._Camp;

  public ThreatType ThreatType => this._ThreatType;

  public PolarityType[] DefaultPolarity => this._DefaultPolarity;

  public int AlliedLevel => this._AlliedLevel;

  public ElementFlag InitialElementFlag => this._InitialElementFlag;

  public float InitialElementDmg => this._InitialElementDmg;

  public float DroppingAbsorb => this._DroppingAbsorb;

  public float SkillRDmg => this._SkillRDmg;

  public float SkillRDuration => this._SkillRDuration;

  public float SkillRRange => this._SkillRRange;

  public float MaxHp => this._MaxHp;

  public float AtkSpd => this._AtkSpd;

  public float Attack => this._Attack;

  public float AtkFix => this._AtkFix;

  public float Armor => this._Armor;

  public float Crit => this._Crit;

  public float CritMult => this._CritMult;

  public float Shrapnel => this._Shrapnel;

  public float TriggerRate => this._TriggerRate;

  public float MaxShd => this._MaxShd;

  public float ShdReg => this._ShdReg;

  public float ShieldChargingDelay => this._ShieldChargingDelay;

  public float MoveSpd => this._MoveSpd;

  public bool HpUI => this._HpUI;

  public int HpUIPrefab => this._HpUIPrefab;

  public float ResurgenceTime => this._ResurgenceTime;

  public float DroneRange => this._DroneRange;

  public int AttackSpd => this._AttackSpd;

  public float TauntedLevel => this._TauntedLevel;

  public float ExtraThreat => this._ExtraThreat;

  public int DmgRange => this._DmgRange;

  public float DefFix => this._DefFix;

  public float ExtraDmg => this._ExtraDmg;

  public float DotDuration => this._DotDuration;

  public float HpDamageAttackFix => this._HpDamageAttackFix;

  public float ShieldDamageAttackFix => this._ShieldDamageAttackFix;

  public float HpDamageDefFix => this._HpDamageDefFix;

  public float ShieldDamageDefFix => this._ShieldDamageDefFix;

  public int FleeRange => this._FleeRange;

  public int Fly => this._Fly;

  public float GroundHeight => this._GroundHeight;

  public float Gradient => this._Gradient;

  public float ProjectileSpd => this._ProjectileSpd;

  public float BattleSupStartTime => this._BattleSupStartTime;

  public float BattleSupDuration => this._BattleSupDuration;

  public float BattleSupCoolDown => this._BattleSupCoolDown;

  public int[] SkillPs => this._SkillPs;

  public int BehaviorID => this._BehaviorID;

  public override void OnAfterSerialized()
  {
  }
}
