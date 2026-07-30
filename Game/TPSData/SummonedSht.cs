// Decompiled with JetBrains decompiler
// Type: TPSData.SummonedSht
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
public class SummonedSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _RelationEntity;
  [SerializeField]
  private int _Prefab;
  [SerializeField]
  private string _Camp;
  [SerializeField]
  private CampType _CampType;
  [SerializeField]
  private bool _FollowCreatorDie;
  [SerializeField]
  private bool _AttachType;
  [SerializeField]
  private bool _BeThreat;
  [SerializeField]
  private int _BaseHp;
  [SerializeField]
  private float _AttachFix;
  [SerializeField]
  private MaterialType _MaterialType;
  [SerializeField]
  private float[] _ElementExtraRate;
  [SerializeField]
  private int _BaseAttack;
  [SerializeField]
  private int _BaseArmor;
  [SerializeField]
  private float _HpDamageAttackFix;
  [SerializeField]
  private float _ShieldDamageAttackFix;
  [SerializeField]
  private float _HpDamageDefFix;
  [SerializeField]
  private float _ShieldDamageDefFix;
  [SerializeField]
  private bool _DmgShowBool;
  [SerializeField]
  private int _DropExp;
  [SerializeField]
  private int[] _SkillPs;
  [SerializeField]
  private int[] _EnergyDropAmount;
  [SerializeField]
  private int[] _EnergyDropRate;
  [SerializeField]
  private float _HpUIHigh;

  public int ID => this._ID;

  public string Name => this._Name;

  public int RelationEntity => this._RelationEntity;

  public int Prefab => this._Prefab;

  public string Camp => this._Camp;

  public CampType CampType => this._CampType;

  public bool FollowCreatorDie => this._FollowCreatorDie;

  public bool AttachType => this._AttachType;

  public bool BeThreat => this._BeThreat;

  public int BaseHp => this._BaseHp;

  public float AttachFix => this._AttachFix;

  public MaterialType MaterialType => this._MaterialType;

  public float[] ElementExtraRate => this._ElementExtraRate;

  public int BaseAttack => this._BaseAttack;

  public int BaseArmor => this._BaseArmor;

  public float HpDamageAttackFix => this._HpDamageAttackFix;

  public float ShieldDamageAttackFix => this._ShieldDamageAttackFix;

  public float HpDamageDefFix => this._HpDamageDefFix;

  public float ShieldDamageDefFix => this._ShieldDamageDefFix;

  public bool DmgShowBool => this._DmgShowBool;

  public int DropExp => this._DropExp;

  public int[] SkillPs => this._SkillPs;

  public int[] EnergyDropAmount => this._EnergyDropAmount;

  public int[] EnergyDropRate => this._EnergyDropRate;

  public float HpUIHigh => this._HpUIHigh;

  public override void OnAfterSerialized()
  {
  }
}
