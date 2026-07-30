// Decompiled with JetBrains decompiler
// Type: TPSData.FormulaUtilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

using Utility = TPS.RunTime.Utility;

#nullable disable
namespace TPSData;

public class FormulaUtilities
{
  public class editor_Sum : 
    IFormulaSupportEditor,
    IDynamicReference,
    IDynamicCopy<IFormulaSupportEditor>,
    IReference
  {
    public SharedPFloat SVal1;
    public SharedPFloat SVal2;
    public SharedPFloat SVal3;
    public SharedPFloat SVal4;
    [NonSerialized]
    public double Val1;
    [NonSerialized]
    public double Val2;
    [NonSerialized]
    public double Val3;
    [NonSerialized]
    public double Val4;

    public void SafeSetReferenceID(int uid)
    {
      this.SVal1?.SafeSetReferenceID(uid);
      this.SVal2?.SafeSetReferenceID(uid);
      this.SVal3?.SafeSetReferenceID(uid);
      this.SVal4?.SafeSetReferenceID(uid);
    }

    public IFormulaSupportEditor Copy()
    {
      FormulaUtilities.editor_Sum editorSum = ReferencePool.Acquire<FormulaUtilities.editor_Sum>();
      editorSum.SVal1 = this.SVal1?.Copy();
      editorSum.SVal2 = this.SVal2?.Copy();
      editorSum.SVal3 = this.SVal3?.Copy();
      editorSum.SVal4 = this.SVal4?.Copy();
      return (IFormulaSupportEditor) editorSum;
    }

    public double CalValue()
    {
      SharedPFloat sval1 = this.SVal1;
      this.Val1 = sval1 != null ? (double) sval1.Value : 0.0;
      SharedPFloat sval2 = this.SVal2;
      this.Val2 = sval2 != null ? (double) sval2.Value : 0.0;
      SharedPFloat sval3 = this.SVal3;
      this.Val3 = sval3 != null ? (double) sval3.Value : 0.0;
      SharedPFloat sval4 = this.SVal4;
      this.Val4 = sval4 != null ? (double) sval4.Value : 0.0;
      return this.GetValue();
    }

    public void Clear()
    {
      SharedPFloat sval1 = this.SVal1;
      if (sval1 != null)
        ((IReference) sval1).Release();
      SharedPFloat sval2 = this.SVal2;
      if (sval2 != null)
        ((IReference) sval2).Release();
      SharedPFloat sval3 = this.SVal3;
      if (sval3 != null)
        ((IReference) sval3).Release();
      SharedPFloat sval4 = this.SVal4;
      if (sval4 == null)
        return;
      ((IReference) sval4).Release();
    }

    public double GetValue() => this.Val1 + this.Val2 + this.Val3 + this.Val4;
  }

  public class editor_Sumproduct : 
    IFormulaSupportEditor,
    IDynamicReference,
    IDynamicCopy<IFormulaSupportEditor>,
    IReference
  {
    public SharedPFloat SVal1;
    public SharedPFloat SVal2;
    public SharedPFloat SVal3;
    public SharedPFloat SVal4;
    [NonSerialized]
    public double Val1;
    [NonSerialized]
    public double Val2;
    [NonSerialized]
    public double Val3;
    [NonSerialized]
    public double Val4;

    public void SafeSetReferenceID(int uid)
    {
      this.SVal1?.SafeSetReferenceID(uid);
      this.SVal2?.SafeSetReferenceID(uid);
      this.SVal3?.SafeSetReferenceID(uid);
      this.SVal4?.SafeSetReferenceID(uid);
    }

    public IFormulaSupportEditor Copy()
    {
      FormulaUtilities.editor_Sumproduct editorSumproduct = ReferencePool.Acquire<FormulaUtilities.editor_Sumproduct>();
      editorSumproduct.SVal1 = this.SVal1?.Copy();
      editorSumproduct.SVal2 = this.SVal2?.Copy();
      editorSumproduct.SVal3 = this.SVal3?.Copy();
      editorSumproduct.SVal4 = this.SVal4?.Copy();
      return (IFormulaSupportEditor) editorSumproduct;
    }

    public double CalValue()
    {
      SharedPFloat sval1 = this.SVal1;
      this.Val1 = sval1 != null ? (double) sval1.Value : 0.0;
      SharedPFloat sval2 = this.SVal2;
      this.Val2 = sval2 != null ? (double) sval2.Value : 0.0;
      SharedPFloat sval3 = this.SVal3;
      this.Val3 = sval3 != null ? (double) sval3.Value : 0.0;
      SharedPFloat sval4 = this.SVal4;
      this.Val4 = sval4 != null ? (double) sval4.Value : 0.0;
      return this.GetValue();
    }

    public void Clear()
    {
      SharedPFloat sval1 = this.SVal1;
      if (sval1 != null)
        ((IReference) sval1).Release();
      SharedPFloat sval2 = this.SVal2;
      if (sval2 != null)
        ((IReference) sval2).Release();
      SharedPFloat sval3 = this.SVal3;
      if (sval3 != null)
        ((IReference) sval3).Release();
      SharedPFloat sval4 = this.SVal4;
      if (sval4 == null)
        return;
      ((IReference) sval4).Release();
    }

    public double GetValue() => this.Val1 * this.Val2 + this.Val3 + this.Val4;
  }

  public class editor_Divide : 
    IFormulaSupportEditor,
    IDynamicReference,
    IDynamicCopy<IFormulaSupportEditor>,
    IReference
  {
    public SharedPFloat SVal1;
    public SharedPFloat SVal2;
    [NonSerialized]
    public double Val1;
    [NonSerialized]
    public double Val2;

    public void SafeSetReferenceID(int uid)
    {
      this.SVal1?.SafeSetReferenceID(uid);
      this.SVal2?.SafeSetReferenceID(uid);
    }

    public IFormulaSupportEditor Copy()
    {
      FormulaUtilities.editor_Divide editorDivide = ReferencePool.Acquire<FormulaUtilities.editor_Divide>();
      editorDivide.SVal1 = this.SVal1?.Copy();
      editorDivide.SVal2 = this.SVal2?.Copy();
      return (IFormulaSupportEditor) editorDivide;
    }

    public double CalValue()
    {
      SharedPFloat sval1 = this.SVal1;
      this.Val1 = sval1 != null ? (double) sval1.Value : 0.0;
      SharedPFloat sval2 = this.SVal2;
      this.Val2 = sval2 != null ? (double) sval2.Value : 0.0;
      return this.GetValue();
    }

    public void Clear()
    {
      SharedPFloat sval1 = this.SVal1;
      if (sval1 != null)
        ((IReference) sval1).Release();
      SharedPFloat sval2 = this.SVal2;
      if (sval2 == null)
        return;
      ((IReference) sval2).Release();
    }

    public double GetValue() => this.Val1 / this.Val2;
  }

  public class editor_MaNianAdd : 
    IFormulaSupportEditor,
    IDynamicReference,
    IDynamicCopy<IFormulaSupportEditor>,
    IReference
  {
    public SharedPFloat SVal1;
    [NonSerialized]
    public double Max;
    [NonSerialized]
    public double Val1;

    public void SafeSetReferenceID(int uid) => this.SVal1?.SafeSetReferenceID(uid);

    public IFormulaSupportEditor Copy()
    {
      FormulaUtilities.editor_MaNianAdd editorMaNianAdd = ReferencePool.Acquire<FormulaUtilities.editor_MaNianAdd>();
      editorMaNianAdd.SVal1 = this.SVal1?.Copy();
      return (IFormulaSupportEditor) editorMaNianAdd;
    }

    public double CalValue()
    {
      SharedPFloat sval1 = this.SVal1;
      this.Val1 = sval1 != null ? (double) sval1.Value : 0.0;
      return this.GetValue();
    }

    public void Clear()
    {
      SharedPFloat sval1 = this.SVal1;
      if (sval1 == null)
        return;
      ((IReference) sval1).Release();
    }

    public double GetValue()
    {
      return 0.1 * Math.Max(0.0, Math.Min(1.0, this.Val1 - 1.0)) + 0.08 * Math.Max(0.0, Math.Min(1.0, this.Val1 - 2.0)) + 0.07 * Math.Max(0.0, Math.Min(1.0, this.Val1 - 3.0)) + 0.05 * Math.Max(0.0, Math.Min(1.0, this.Val1 - 4.0));
    }
  }

  public class AttachDmg
  {
    public double xFinalDmg;
    public double APResistFix;
    public double APDefFix;

    public double GetValue() => this.xFinalDmg * this.APResistFix * this.APDefFix;
  }

  public class FinalDmg
  {
    public double TotalAttribute;
    public double SkillMult;
    public double CompMult;
    public double DmgTagMult;
    public double DmgTakenFix;
    public double EachElmtMult;

    public double GetValue()
    {
      return this.TotalAttribute * this.SkillMult * this.CompMult * this.DmgTagMult * this.DmgTakenFix * this.EachElmtMult * (0.9 + (double) UnityEngine.Random.Range(0.0f, 1f) * 0.1) + (double) UnityEngine.Random.Range(0.0f, 1f) - 0.2;
    }
  }

  public class EnmFinalDmg
  {
    public double SkillMult;
    public double CompMult;
    public double APDefFix;
    public double UnitElementResist;
    public FormulaUtilities.EnmTotalAttribute enmtotalattribute;
    public FormulaUtilities.EnemyExtraDmg enemyextradmg;

    public double GetValue()
    {
      return this.enmtotalattribute.GetValue() * this.SkillMult * this.CompMult * this.APDefFix * this.UnitElementResist * this.enemyextradmg.GetValue() * (0.9 + (double) UnityEngine.Random.Range(0.0f, 1f) * 0.1) + (double) UnityEngine.Random.Range(0.0f, 1f) - 0.5;
    }
  }

  public class EnmTotalAttribute
  {
    public double EnmAttribute;
    public double BuffAttributeMult;
    public double BuffAttributeAdd;

    public double GetValue()
    {
      return this.EnmAttribute * (1.0 + this.BuffAttributeMult) + this.BuffAttributeAdd;
    }
  }

  public class ExAttack
  {
    public double CharAttribute;
    public double EqpAttribute;
    public double ModValueAdd;
    public double AtkFix;
    public double DroneEntryMult;
    public double ModValueMult;
    public double DroneEntryAdd;

    public double GetValue()
    {
      return (this.CharAttribute + this.EqpAttribute + this.ModValueAdd) * (1.0 + this.AtkFix + this.DroneEntryMult + this.ModValueMult) + this.DroneEntryAdd;
    }
  }

  public class ExAttribute
  {
    public double CharAttribute;
    public double EqpAttribute;
    public double PassiveAttributeAdd;
    public double ModValueAdd;
    public double EqpAttributeMult;
    public double CharAttributeMult;
    public double DroneEntryMult;
    public double ModValueMult;
    public double DroneEntryAdd;

    public double GetValue()
    {
      return (this.CharAttribute + this.EqpAttribute + this.PassiveAttributeAdd + this.ModValueAdd) * (1.0 + this.EqpAttributeMult + this.CharAttributeMult + this.DroneEntryMult + this.ModValueMult) + this.DroneEntryAdd;
    }
  }

  public class EnmAtkCD
  {
    public double EnmAttackCD;
    public double BuffAtkSpdFix;

    public double GetValue() => this.EnmAttackCD * this.BuffAtkSpdFix;
  }

  public class AttackSpd
  {
    public double ExAtkSpd;
    public double BuffAtkSpdFix;

    public double GetValue() => 1000.0 / (this.ExAtkSpd + this.BuffAtkSpdFix);
  }

  public class ExAtkSpd
  {
    public double BaseAttackSpd;
    public double ModValueAdd;

    public double GetValue() => this.BaseAttackSpd + this.ModValueAdd;
  }

  public class CharAttribute
  {
    public double Attribute;
    public double BaseAHDOut;

    public double GetValue() => this.Attribute + this.BaseAHDOut;
  }

  public class DroneAttribute
  {
    public double Attribute;
    public double CharLv;
    public double DroneEntryMult;
    public double DroneEntryAdd;

    public double GetValue()
    {
      return this.Attribute * (1.0 + (this.CharLv - 1.0) * 0.1 + this.DroneEntryMult) + this.DroneEntryAdd;
    }
  }

  public class FinalArmor
  {
    public double Armor;
    public double Max;
    public double PierceRate;
    public double Pierce;

    public double GetValue() => this.Armor * Math.Max(0.0, 1.0 - this.PierceRate) - this.Pierce;
  }

  public class DFF
  {
    public double Minute;
    public double AccountLevel;
    public double MapCount;

    public double GetValue()
    {
      return (1.0 + Math.Floor(this.Minute) * 0.30000001192092896 * this.AccountLevel) * Math.Pow(1.1499999761581421, this.MapCount);
    }
  }

  public class ChestCost
  {
    public double BasePrice;
    public double MapCount;

    public double GetValue() => this.BasePrice * Math.Pow(this.MapCount, 1.1000000238418579);
  }

  public class GoldGain_Run
  {
    public double EnmGold;
    public double EnmGoldFix;

    public double GetValue() => this.EnmGold * (1.0 + this.EnmGoldFix);
  }

  public class DroneEXGain_Run
  {
    public double EnmExp;
    public double EnmExpFix;

    public double GetValue() => this.EnmExp * (1.0 + this.EnmExpFix) * 0.5;
  }

  public class CreditEarn
  {
    public double CreditScale;
    public double MapCount;

    public double GetValue()
    {
      return this.CreditScale * (1.0 + 0.10000000149011612 * this.MapCount + 1.0);
    }
  }

  public class EnemySeek
  {
    public double Threat;
    public double Distance;
    public double UIDistance;

    public double GetValue() => this.Threat * this.Distance + 1.0 * Math.Pow(this.UIDistance, 1.1);
  }

  public class EnemySeek_A
  {
    public double Threat;
    public double Distance;
    public double UIDistance;

    public double GetValue() => this.Threat * this.Distance + 1.0 * Math.Pow(this.UIDistance, 1.0);
  }

  public class BuffVal
  {
    public double BuffValue;
    public double BuffStack;
    public double StackMult;

    public double GetValue() => this.BuffValue * (1.0 + (this.BuffStack - 1.0) * this.StackMult);
  }

  public class ChestCount
  {
    public double Max;
    public double MapCount;

    public double GetValue() => Utility.Round(Math.Pow(Math.Max(this.MapCount - 1.0, 0.0), 1.2));
  }

  public class ChestCount_BossParty
  {
    public double TimeLeft;

    public double GetValue() => Math.Floor(Math.Min(this.TimeLeft, 30.0) / 10.0);
  }

  public class FallDmg
  {
    public double MaxHp;

    public double GetValue() => 0.05 * this.MaxHp;
  }

  public class CoolDownFix
  {
    public double CD;
    public double Max;
    public double FinalCDReduce;

    public double GetValue() => this.CD * Math.Max(0.1, this.FinalCDReduce);
  }

  public class x_FinalCDReduce
  {
    public double CDReduceFix;

    public double GetValue() => this.CDReduceFix + 1.0;
  }

  public class DPH_Sim
  {
    public double ExAttack;
    public double ExAttackSpd;
    public double MaxHp;

    public double GetValue() => this.ExAttack * this.ExAttackSpd * this.MaxHp;
  }

  public class DroneDust
  {
    public double Rare;
    public double EntryDust;

    public double GetValue() => this.Rare * 10.0 + this.EntryDust * 0.5;
  }

  public class CollectionCredit
  {
    public double Capacity;
    public double MapCount;

    public double GetValue() => this.Capacity * (1.0 + (this.MapCount - 1.0) * 0.5);
  }

  public class FinalEnergy
  {
    public double EnergyRecovery;
    public double EnergyReg;

    public double GetValue() => this.EnergyRecovery + this.EnergyReg;
  }

  public class FinalEliteCost
  {
    public double Cost;
    public double CostMult;
    public double eCost;

    public double GetValue() => this.Cost + this.CostMult * this.eCost;
  }

  public class FinalHitRecovery
  {
    public double HitRecoveryPower;

    public double GetValue()
    {
      return this.HitRecoveryPower * 1.0 * ((double) UnityEngine.Random.Range(0.0f, 1f) * 1.7 + 0.3);
    }
  }

  public class NodeDF
  {
    public double Tn;
    public double Ta;
    public double RoomNodeFix;
    public double MapCount;

    public double GetValue()
    {
      return (Math.Cos(this.Tn / (this.Ta + 2.0) * 5.0 + 1.0) * (this.Tn + 4.0) / 7.0 + this.Tn / 5.0) * (0.8 + 0.4 * (double) UnityEngine.Random.Range(0.0f, 1f)) * this.RoomNodeFix + this.MapCount;
    }
  }

  public class RoomWeight
  {
    public double LevelWeight;
    public FormulaUtilities.NodeDF nodedf;

    public double GetValue()
    {
      return 10.0 * (1.0 - Math.Abs(this.nodedf.GetValue() - this.LevelWeight) * 0.3);
    }
  }

  public class EnCounterRate
  {
    public double RRC;

    public double GetValue() => 0.15 * this.RRC;
  }

  public class CreditRoom
  {
    public FormulaUtilities.NodeDF nodedf;

    public double GetValue() => 28.0 * Math.Pow(2.2 + this.nodedf.GetValue(), 1.23);
  }

  public class LevelNodeCount
  {
    public double MapCount;
    public double WorldLevel;
    public double MapSize;

    public double GetValue()
    {
      return Math.Floor(0.5 + 1.4 * this.MapCount + this.WorldLevel * this.MapSize);
    }
  }

  public class NodeTrunkCount
  {
    public double x_LevelNodeCount;

    public double GetValue() => Math.Floor(this.x_LevelNodeCount / 2.0 + 1.2);
  }

  public class NodeBranchCount
  {
    public double MapCount;

    public double GetValue()
    {
      return Math.Floor((double) UnityEngine.Random.Range(0.0f, 1f) * 0.0 + (this.MapCount - 1.0) * 0.0) + 1.0;
    }
  }

  public class EnemyThreat
  {
    public double Threat;
    public double Distance;

    public double GetValue() => this.Threat / this.Distance;
  }

  public class FinalProperty
  {
    public double TriggerFix;
    public double Luck;

    public double GetValue() => this.TriggerFix * (1.0 + this.Luck / (this.Luck * 1.2 + 5.0));
  }

  public class FinalShldRegDelay
  {
    public double ShdReg;

    public double GetValue() => 5000.0 * (1.0 - this.ShdReg / (this.ShdReg * 1.3 + 0.9)) * 4.0;
  }

  public class FocusPoint
  {
    public double TriggerFix;

    public double GetValue() => this.TriggerFix * 40.0;
  }

  public class FocusPointLose
  {
    public double FocusPointMax;
    public double FocusKeep;

    public double GetValue() => this.FocusPointMax * (1.0 - this.FocusKeep) * 0.5;
  }

  public class FocusPointLoseDelay
  {
    public double ExAtkSpd;

    public double GetValue() => 2000.0 + 4000.0 / this.ExAtkSpd;
  }

  public class FocusPointLoseDecay
  {
    public double FocusKeep;

    public double GetValue() => 3.0 * (1.0 - 0.5 * this.FocusKeep / (0.3 * this.FocusKeep + 1.0));
  }

  public class AmmoSupplyTotalTime
  {
    public double ExAtkSpd;

    public double GetValue() => 500.0 + 500.0 / this.ExAtkSpd;
  }

  public class AmmoSupplyLoseDelay
  {
    public double ExAtkSpd;

    public double GetValue() => 1000.0 + 1000.0 / this.ExAtkSpd;
  }

  public class BulletRateAmend
  {
    public double HitOffset;
    public double EnmLevel;
    public double HorizontalValue;

    public double GetValue() => (this.HitOffset - this.EnmLevel * 0.01) * this.HorizontalValue;
  }

  public class EnmDropRelicRate
  {
    public double DropRelicRate;
    public double LevelEnmRelicRate;
    public double RelicRateFix;

    public double GetValue() => this.DropRelicRate * this.LevelEnmRelicRate * this.RelicRateFix;
  }

  public class BossDropRelicRate
  {
    public double DropRelicRate;
    public double LevelEnmRelicRate;
    public double RelicRateFix;

    public double GetValue() => this.DropRelicRate * this.LevelEnmRelicRate * this.RelicRateFix;
  }

  public class SumAttribute
  {
    public double Val1;
    public double Val2;
    public double Val3;
    public double Val4;

    public double GetValue() => this.Val1 * this.Val2 * this.Val3 * this.Val4;
  }

  public class SurfaceScale
  {
    public double SurfaceBaseScale;
    public double Distance;

    public double GetValue()
    {
      return this.SurfaceBaseScale * (1.0 + this.Distance) / (Math.Pow(this.Distance * 0.7, 1.1) + 0.7);
    }
  }

  public class EnmShootShiftAngle
  {
    public double MidAngle;

    public double GetValue() => 20.0 + this.MidAngle * 1.3;
  }

  public class LevelPeaceRoomRate
  {
    public double PeacePoint;

    public double GetValue() => this.PeacePoint / (5.0 + this.PeacePoint);
  }

  public class EventRate
  {
    public double Max;
    public double BattleEventPoint;
    public double GatePass;

    public double GetValue()
    {
      return Math.Max(this.BattleEventPoint + 0.7 * this.GatePass - 4.0, 0.0) / 3.0;
    }
  }

  public class RoomDF
  {
    public double CurLayer;
    public double MaxLayer;
    public double RoomNodeFix;

    public double GetValue() => this.CurLayer * this.MaxLayer * this.RoomNodeFix;
  }

  public class RoomCredit_Enm
  {
    public double LevelBaseCredit;
    public FormulaUtilities.RoomDF roomdf;

    public double GetValue() => this.roomdf.GetValue() * 10.0 + this.LevelBaseCredit;
  }

  public class RoomCredit_Elite
  {
    public double LevelBaseEliteCredit;
    public FormulaUtilities.RoomDF roomdf;

    public double GetValue() => this.roomdf.GetValue() * 10.0 + this.LevelBaseEliteCredit;
  }

  public class CardValue
  {
    public double CardVal;
    public double CardLevel;
    public double LevelMult;

    public double GetValue() => this.CardVal * (1.0 + (this.CardLevel - 1.0) * this.LevelMult);
  }

  public class CardAdd
  {
    public double CardVal;
    public double LevelMult;

    public double GetValue() => this.CardVal * this.LevelMult;
  }

  public class TotalVolume
  {
    public double Max;
    public double TetherRadius;

    public double GetValue() => Utility.Round(Math.Max(1.5 * this.TetherRadius - 3.5, 0.0));
  }

  public class ModValueMult
  {
    public double ModVal;
    public double ModLevel;
    public double LevelMult;

    public double GetValue() => this.ModVal + (this.ModLevel - 1.0) * this.LevelMult;
  }

  public class ModValueAdd
  {
    public double ModVal;
    public double ModLevel;
    public double LevelMult;

    public double GetValue() => this.ModVal + (this.ModLevel - 1.0) * this.LevelMult;
  }

  public class ModValueAddMult
  {
    public double ModVal;
    public double ModLevel;
    public double LevelMult;

    public double GetValue() => this.ModVal + (this.ModLevel - 1.0) * this.LevelMult;
  }

  public class ModBseValueAdd
  {
    public double ModVal;
    public double ModLevel;
    public double LevelMult;

    public double GetValue() => this.ModVal + (this.ModLevel - 1.0) * this.LevelMult;
  }

  public class SkillValueMult
  {
    public double SkillVal;
    public double EquipmentRank;
    public double RankMult;

    public double GetValue() => this.SkillVal * (1.0 + (this.EquipmentRank - 1.0) * this.RankMult);
  }

  public class SkillValueAdd
  {
    public double SkillVal;

    public double GetValue() => this.SkillVal;
  }

  public class WeaponValueAdd
  {
    public double WeaponVal;

    public double GetValue() => this.WeaponVal;
  }

  public class APAtkDmgIn
  {
    public double SkillMult;
    public double CompMult;
    public double FinalIn;
    public double UnitElementResist;
    public double ExtraDmg;
    public double APDefSkillFix;
    public double SpellRigidity;
    public double AttachFix;
    public FormulaUtilities.FMElementDmg fmelementdmg;
    public FormulaUtilities.CritMult critmult;

    public double GetValue()
    {
      return this.SkillMult * this.CompMult * this.FinalIn * this.fmelementdmg.GetValue() * this.UnitElementResist * this.ExtraDmg * this.APDefSkillFix * (0.99 + (double) UnityEngine.Random.Range(0.0f, 1f) * 0.02) * this.SpellRigidity * this.critmult.GetValue() * this.AttachFix;
    }
  }

  public class APBaseAtkDmgIn
  {
    public double SkillMult;
    public double CompMult;
    public double FinalIn;
    public double UnitElementResist;
    public double ExtraDmg;
    public double APDefFix;
    public double AttackRigidity;
    public double SpecialAtk;
    public double WPFrontMultiplier;
    public FormulaUtilities.WPElementDmg wpelementdmg;
    public FormulaUtilities.CritMult critmult;
    public FormulaUtilities.DistanceFix distancefix;
    public FormulaUtilities.AttachDamageFix attachdamagefix;

    public double GetValue()
    {
      return this.SkillMult * this.CompMult * this.FinalIn * this.wpelementdmg.GetValue() * this.UnitElementResist * this.ExtraDmg * this.APDefFix * this.AttackRigidity * this.critmult.GetValue() * this.distancefix.GetValue() * this.attachdamagefix.GetValue() * this.SpecialAtk * (0.99 + (double) UnityEngine.Random.Range(0.0f, 1f) * 0.02) * this.WPFrontMultiplier;
    }
  }

  public class APBaseSkillNAtkDmgIn
  {
    public double SkillMult;
    public double CompMult;
    public double FinalIn;
    public double UnitElementResist;
    public double ExtraDmg;
    public double APDefFix;
    public double AttackRigidity;
    public double AttachFix;
    public double SpecialAtk;
    public double WPFrontMultiplier;
    public FormulaUtilities.WPElementDmg wpelementdmg;
    public FormulaUtilities.CritMult critmult;
    public FormulaUtilities.DistanceFix distancefix;

    public double GetValue()
    {
      return this.SkillMult * this.CompMult * this.FinalIn * this.wpelementdmg.GetValue() * this.UnitElementResist * this.ExtraDmg * this.APDefFix * this.AttackRigidity * this.critmult.GetValue() * this.distancefix.GetValue() * this.AttachFix * this.SpecialAtk * (0.99 + (double) UnityEngine.Random.Range(0.0f, 1f) * 0.02) * this.WPFrontMultiplier;
    }
  }

  public class FMElementDmg
  {
    public double ElementRate;
    public double ElementExtraRate;
    public double FMElementDmgFix;

    public double GetValue() => this.ElementRate + this.ElementExtraRate + this.FMElementDmgFix;
  }

  public class WPElementDmg
  {
    public double ElementRate;
    public double ElementExtraRate;
    public double WPElementDmgFix;

    public double GetValue() => this.ElementRate + this.ElementExtraRate + this.WPElementDmgFix;
  }

  public class AttachDamageFix
  {
    public double AttachFix;
    public double ExtraAttachFix;

    public double GetValue() => this.AttachFix + this.ExtraAttachFix;
  }

  public class FrameAttachDamageFix
  {
    public double AttachFix;

    public double GetValue() => this.AttachFix;
  }

  public class DistanceFix
  {
    public double Max;
    public double maxAttenuationFix;
    public double HitDistance;
    public double OptimalRange;
    public double maxAttenuationRange;

    public double GetValue()
    {
      return Math.Max(this.maxAttenuationFix, Math.Min(1.0, 1.0 - (this.HitDistance - this.OptimalRange) / (this.maxAttenuationRange - this.OptimalRange) * (1.0 - this.maxAttenuationFix)));
    }
  }

  public class FinalIn
  {
    public double FinalOut;
    public double ValueIn;

    public double GetValue() => this.FinalOut + this.ValueIn;
  }

  public class FinalOut
  {
    public double BaseOut;
    public double WeaponBaseOut;
    public double ShellBaseOut;
    public double ModPct;
    public double ModAddMultPct;
    public double ModValue;
    public double CharRareValue;

    public double GetValue()
    {
      return (this.BaseOut + this.WeaponBaseOut + this.ShellBaseOut) * (1.0 + this.ModPct) * this.ModAddMultPct + this.ModValue + this.CharRareValue;
    }
  }

  public class APDefFix
  {
    public double Max;
    public double DeferArmor;
    public double PierceRate;
    public double Pierce;
    public double DefFix;
    public double DmgIncrease;

    public double GetValue()
    {
      return 800.0 / (800.0 + Math.Max(0.0, this.DeferArmor * (1.0 - this.PierceRate) - this.Pierce)) * Math.Max(0.0, this.DefFix) * Math.Max(0.0, this.DmgIncrease);
    }
  }

  public class APDefSkillFix
  {
    public double Max;
    public double DeferArmor;
    public double DefFix;
    public double DmgIncrease;

    public double GetValue()
    {
      return 800.0 / (800.0 + Math.Max(0.0, this.DeferArmor)) * Math.Max(0.0, this.DefFix) * Math.Max(0.0, this.DmgIncrease);
    }
  }

  public class EnemyAPDefFix
  {
    public double Max;
    public double DeferArmor;
    public double PierceRate;
    public double Pierce;
    public double DefFix;
    public double DmgIncrease;

    public double GetValue()
    {
      return (1.0 - Math.Min(0.9, 0.9 * Math.Pow(Math.Max(0.0, this.DeferArmor * (1.0 - this.PierceRate) - this.Pierce) / 2700.0, 0.5))) * Math.Max(0.0, this.DefFix) * Math.Max(0.0, this.DmgIncrease);
    }
  }

  public class EnemyAPDefSkillFix
  {
    public double Max;
    public double DeferArmor;
    public double DefFix;
    public double DmgIncrease;

    public double GetValue()
    {
      return (1.0 - Math.Min(0.9, 0.9 * Math.Pow(Math.Max(0.0, this.DeferArmor / 2700.0), 0.5))) * Math.Max(0.0, this.DefFix) * Math.Max(0.0, this.DmgIncrease);
    }
  }

  public class APDefSkillFixELMT5
  {
    public double Max;
    public double DefFix;
    public double DmgIncrease;

    public double GetValue() => Math.Max(1.0, this.DefFix) * Math.Max(1.0, this.DmgIncrease);
  }

  public class VulnerDmg
  {
    public double ElementDmgFix;
    public double ElementDmgResist;

    public double GetValue() => this.ElementDmgFix - this.ElementDmgResist;
  }

  public class Penetration
  {
    public double Max;
    public double BaseOut;
    public double WeaponBaseOut;
    public double FrameOut;
    public double ModPct;

    public double GetValue()
    {
      return Math.Max(0.0, Math.Min(1.0, this.BaseOut + this.WeaponBaseOut + this.FrameOut + this.ModPct));
    }
  }

  public class SpeedAnimationRate
  {
    public double MoveSpd;

    public double GetValue() => (this.MoveSpd - 1.0) * 0.5 + 1.0;
  }

  public class MonsterExp
  {
    public double ExpRate;
    public double BaseExp;
    public double MonsterLv;

    public double GetValue()
    {
      return this.ExpRate * this.BaseExp + this.ExpRate * (57.0 / 400.0) * this.BaseExp * Math.Pow(this.MonsterLv - 1.0, 0.5);
    }
  }

  public class LevelGap
  {
    public double Max;
    public double MonsterLv;
    public double MonsterBaseLv;

    public double GetValue() => Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0) * 10000.0;
  }

  public class Transition
  {
    public FormulaUtilities.LevelGap levelgap;

    public double GetValue() => (this.levelgap.GetValue() / 10000.0 - 70.0) / 30.0 * 10000.0;
  }

  public class Smoothstep
  {
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Transition transition;

    public double GetValue()
    {
      if (this.levelgap.GetValue() / 10000.0 < 70.0)
        return 10000.0;
      return this.levelgap.GetValue() / 10000.0 > 100.0 ? 0.0 : (1.0 - (3.0 * Math.Pow(this.transition.GetValue() / 10000.0, 2.0) - 2.0 * Math.Pow(this.transition.GetValue() / 10000.0, 3.0))) * 10000.0;
    }
  }

  public class EpicMonsterHp
  {
    public double BaseHp;
    public double MonsterLv;
    public double FactionHpGrowthRate_1;
    public double FactionHpGrowthPower_1;
    public double FactionHpGrowthRate_2;
    public double FactionHpGrowthPower_2;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseHp * (this.MonsterLv <= 15.0 ? 1.0 + this.FactionHpGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_1) : (this.MonsterLv <= 25.0 ? (1.0 + 0.025 * (this.MonsterLv - 15.0)) * (1.0 + this.FactionHpGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_1)) : (this.MonsterLv <= 35.0 ? (1.25 + 0.125 * (this.MonsterLv - 25.0)) * (1.0 + this.FactionHpGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_1)) : (this.MonsterLv <= 50.0 ? (2.5 + 2.0 / 15.0 * (this.MonsterLv - 35.0)) * (1.0 + this.FactionHpGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_1)) : (this.MonsterLv <= 100.0 ? (4.5 + 0.03 * (this.MonsterLv - 50.0)) * ((1.0 + this.FactionHpGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_1)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + this.FactionHpGrowthRate_2 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_2)) * (1.0 - this.smoothstep.GetValue() / 10000.0)) : 6.0 * (1.0 + this.FactionHpGrowthRate_2 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_2)))))));
    }
  }

  public class EpicMonsterShield
  {
    public double BaseShield;
    public double MonsterLv;
    public double FactionShieldGrowthRate_1;
    public double FactionShieldGrowthPower_1;
    public double FactionShieldGrowthRate_2;
    public double FactionShieldGrowthPower_2;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseShield * (this.MonsterLv <= 15.0 ? 1.0 + this.FactionShieldGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_1) : (this.MonsterLv <= 25.0 ? (1.0 + 0.025 * (this.MonsterLv - 15.0)) * (1.0 + this.FactionShieldGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_1)) : (this.MonsterLv <= 35.0 ? (1.25 + 0.125 * (this.MonsterLv - 25.0)) * (1.0 + this.FactionShieldGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_1)) : (this.MonsterLv <= 50.0 ? (2.5 + 2.0 / 15.0 * (this.MonsterLv - 35.0)) * (1.0 + this.FactionShieldGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_1)) : (this.MonsterLv <= 100.0 ? (4.5 + 0.03 * (this.MonsterLv - 50.0)) * ((1.0 + this.FactionShieldGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_1)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + this.FactionShieldGrowthRate_2 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_2)) * (1.0 - this.smoothstep.GetValue() / 10000.0)) : 6.0 * (1.0 + this.FactionShieldGrowthRate_2 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_2)))))));
    }
  }

  public class EpicMonsterAtk
  {
    public double BaseAtk;
    public FormulaUtilities.LevelGap levelgap;

    public double GetValue()
    {
      return this.BaseAtk * (1.0 + 0.015 * Math.Pow(this.levelgap.GetValue() / 10000.0, 1.55));
    }
  }

  public class EpicMonsterDef
  {
    public double BaseDef;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseDef * ((1.0 + 0.005 * Math.Pow(this.levelgap.GetValue() / 10000.0, 1.25)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + 0.32 * Math.Pow(this.levelgap.GetValue() / 10000.0, 0.75)) * (1.0 - this.smoothstep.GetValue() / 10000.0));
    }
  }

  public class EliteMonsterHp
  {
    public double BaseHp;
    public double FactionHpGrowthRate_1;
    public double FactionHpGrowthPower_1;
    public double FactionHpGrowthRate_2;
    public double FactionHpGrowthPower_2;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseHp * ((1.0 + this.FactionHpGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_1)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + this.FactionHpGrowthRate_2 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_2)) * (1.0 - this.smoothstep.GetValue() / 10000.0));
    }
  }

  public class EliteMonsterShield
  {
    public double BaseShield;
    public double FactionShieldGrowthRate_1;
    public double FactionShieldGrowthPower_1;
    public double FactionShieldGrowthRate_2;
    public double FactionShieldGrowthPower_2;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseShield * ((1.0 + this.FactionShieldGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_1)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + this.FactionShieldGrowthRate_2 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_2)) * (1.0 - this.smoothstep.GetValue() / 10000.0));
    }
  }

  public class EliteMonsterAtk
  {
    public double BaseAtk;
    public FormulaUtilities.LevelGap levelgap;

    public double GetValue()
    {
      return this.BaseAtk * (1.0 + 0.015 * Math.Pow(this.levelgap.GetValue() / 10000.0, 1.55));
    }
  }

  public class EliteMonsterDef
  {
    public double BaseDef;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseDef * ((1.0 + 0.005 * Math.Pow(this.levelgap.GetValue() / 10000.0, 1.25)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + 0.32 * Math.Pow(this.levelgap.GetValue() / 10000.0, 0.75)) * (1.0 - this.smoothstep.GetValue() / 10000.0));
    }
  }

  public class OrdinaryMonsterHp
  {
    public double BaseHp;
    public double FactionHpGrowthRate_1;
    public double FactionHpGrowthPower_1;
    public double FactionHpGrowthRate_2;
    public double FactionHpGrowthPower_2;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseHp * ((1.0 + this.FactionHpGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_1)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + this.FactionHpGrowthRate_2 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_2)) * (1.0 - this.smoothstep.GetValue() / 10000.0));
    }
  }

  public class OrdinaryMonsterShield
  {
    public double BaseShield;
    public double FactionShieldGrowthRate_1;
    public double FactionShieldGrowthPower_1;
    public double FactionShieldGrowthRate_2;
    public double FactionShieldGrowthPower_2;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseShield * ((1.0 + this.FactionShieldGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_1)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + this.FactionShieldGrowthRate_2 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_2)) * (1.0 - this.smoothstep.GetValue() / 10000.0));
    }
  }

  public class OrdinaryMonsterAtk
  {
    public double BaseAtk;
    public FormulaUtilities.LevelGap levelgap;

    public double GetValue()
    {
      return this.BaseAtk * (1.0 + 0.015 * Math.Pow(this.levelgap.GetValue() / 10000.0, 1.55));
    }
  }

  public class OrdinaryMonsterDef
  {
    public double BaseDef;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseDef * ((1.0 + 0.005 * Math.Pow(this.levelgap.GetValue() / 10000.0, 1.25)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + 0.32 * Math.Pow(this.levelgap.GetValue() / 10000.0, 0.75)) * (1.0 - this.smoothstep.GetValue() / 10000.0));
    }
  }

  public class PunyMonsterHp
  {
    public double BaseHp;
    public double FactionHpGrowthRate_1;
    public double FactionHpGrowthPower_1;
    public double FactionHpGrowthRate_2;
    public double FactionHpGrowthPower_2;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseHp * ((1.0 + this.FactionHpGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_1)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + this.FactionHpGrowthRate_2 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionHpGrowthPower_2)) * (1.0 - this.smoothstep.GetValue() / 10000.0));
    }
  }

  public class PunyMonsterShield
  {
    public double BaseShield;
    public double FactionShieldGrowthRate_1;
    public double FactionShieldGrowthPower_1;
    public double FactionShieldGrowthRate_2;
    public double FactionShieldGrowthPower_2;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseShield * ((1.0 + this.FactionShieldGrowthRate_1 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_1)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + this.FactionShieldGrowthRate_2 * Math.Pow(this.levelgap.GetValue() / 10000.0, this.FactionShieldGrowthPower_2)) * (1.0 - this.smoothstep.GetValue() / 10000.0));
    }
  }

  public class PunyMonsterAtk
  {
    public double BaseAtk;
    public FormulaUtilities.LevelGap levelgap;

    public double GetValue()
    {
      return this.BaseAtk * (1.0 + 0.015 * Math.Pow(this.levelgap.GetValue() / 10000.0, 1.55));
    }
  }

  public class PunyMonsterDef
  {
    public double BaseDef;
    public FormulaUtilities.LevelGap levelgap;
    public FormulaUtilities.Smoothstep smoothstep;

    public double GetValue()
    {
      return this.BaseDef * ((1.0 + 0.005 * Math.Pow(this.levelgap.GetValue() / 10000.0, 1.25)) * this.smoothstep.GetValue() / 10000.0 + (1.0 + 0.32 * Math.Pow(this.levelgap.GetValue() / 10000.0, 0.75)) * (1.0 - this.smoothstep.GetValue() / 10000.0));
    }
  }

  public class ServantHp
  {
    public double BaseHp;
    public double ServantLv;

    public double GetValue() => this.BaseHp * (1.0 + 0.015 * Math.Pow(this.ServantLv, 1.55)) / 40.0;
  }

  public class ServantShield
  {
    public double BaseShield;
    public double ServantLv;

    public double GetValue() => this.BaseShield * (1.0 + 0.015 * Math.Pow(this.ServantLv, 1.55));
  }

  public class ServantAtk
  {
    public double BaseAtk;
    public double ServantLv;

    public double GetValue() => this.BaseAtk * (1.0 + 0.4 * Math.Pow(this.ServantLv, 1.52));
  }

  public class ServantDef
  {
    public double BaseDef;
    public double ServantLv;

    public double GetValue() => this.BaseDef * 1.0 + this.ServantLv;
  }

  public class FinalMonsterExp
  {
    public double MonsterExp;
    public double ExpBuff1;
    public double ExpBuff2;
    public double ExpBuff3;

    public double GetValue()
    {
      return this.MonsterExp * (1.0 + this.ExpBuff1 + this.ExpBuff2 + this.ExpBuff3);
    }
  }

  public class FraDistributeExp
  {
    public double FinalMonsterExp;
    public double CharNumber;

    public double GetValue() => this.FinalMonsterExp * (0.375 * this.CharNumber + 0.125);
  }

  public class WeaponDistributeExp
  {
    public double FinalMonsterExp;
    public double CharNumber;

    public double GetValue() => this.FinalMonsterExp * (0.375 * this.CharNumber + 0.125);
  }

  public class MacheDistributeExp
  {
    public double FinalMonsterExp;
    public double CharNumber;

    public double GetValue() => this.FinalMonsterExp * (0.125 * this.CharNumber + 0.125);
  }

  public class servantDistributeExp
  {
    public double FinalMonsterExp;

    public double GetValue() => this.FinalMonsterExp * 0.125;
  }

  public class TowerDistributeExp
  {
    public double FinalMonsterExp;

    public double GetValue() => this.FinalMonsterExp * 0.65;
  }

  public class SkillRCost
  {
    public double BaseSkillRCost;
    public double AttributeRCost;

    public double GetValue() => this.BaseSkillRCost * this.AttributeRCost;
  }

  public class BuildVipSpeed
  {
    public double IntialRushCost;
    public double FinishPct;

    public double GetValue() => this.IntialRushCost * (1.0 - Math.Pow(this.FinishPct, 0.5));
  }

  public class FinishPct
  {
    public double TimeLeft;
    public double Time;

    public double GetValue() => 1.0 - this.TimeLeft / this.Time;
  }

  public class UpLvCostExp
  {
    public double ModAscendExp;
    public double Rare;

    public double GetValue() => this.ModAscendExp * this.Rare;
  }

  public class ModCostGold
  {
    public double UpLvCostExp;

    public double GetValue() => this.UpLvCostExp * 50.0;
  }

  public class ModSellGold
  {
    public double SellingPrice;
    public double ModLv;

    public double GetValue() => this.SellingPrice * Math.Pow(2.0, this.ModLv - 1.0);
  }

  public class ModDestructed
  {
    public double DestructedAmount;
    public double ModLv;

    public double GetValue() => this.DestructedAmount * Math.Pow(2.0, this.ModLv - 1.0) * 0.375;
  }

  public class EnergyGainAct
  {
    public double EnergyGain;
    public double EnergyGainFix;
    public double EnergyFix;

    public double GetValue() => this.EnergyGain * 1.0 * (1.0 + this.EnergyGainFix) * this.EnergyFix;
  }

  public class Recoil
  {
    public double VertRecoil;
    public double VertRecoilFix;
    public double HoriRecoil;
    public double HoriRecoilFix;

    public double GetValue()
    {
      return 2.0 / (this.VertRecoil * this.VertRecoilFix / 20.0 + this.HoriRecoil * this.HoriRecoilFix / 5.0);
    }
  }

  public class CrosshairRangeShow
  {
    public double RealCrossHair;
    public double CrosshairRange;

    public double GetValue() => 150.0 / this.RealCrossHair / this.CrosshairRange;
  }

  public class StalkerEnemyLevel
  {
    public double BaseLevel;
    public double Spawn;

    public double GetValue() => this.BaseLevel + (this.Spawn - 1.0) * 2.0;
  }

  public class StalkerHp
  {
    public double BaseHp;
    public double Max;
    public double MonsterLv;
    public double MonsterBaseLv;

    public double GetValue()
    {
      return this.BaseHp * (1.0 + Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0) * 0.08) + 0.04 * Math.Pow(Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0), 3.0) * 160.0 / (1.0 + Math.Exp((Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0) - 200.0) / 1000.0)) + 0.005 * Math.Pow(Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0), 2.0) * 800.0 / (1.0 + Math.Exp((Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0) - 200.0) / 1500.0));
    }
  }

  public class StalkerAtk
  {
    public double BaseAtk;
    public double Max;
    public double MonsterLv;
    public double MonsterBaseLv;

    public double GetValue()
    {
      return this.BaseAtk * (1.0 + 0.015 * Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0) + 0.0004 * Math.Pow(Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0), 2.0) / (1.0 + Math.Exp((Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0) - 150.0) / 300.0)) + 5E-07 * Math.Pow(Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0), 3.0) / (1.0 + Math.Exp((Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0) - 220.0) / 800.0)));
    }
  }

  public class StalkerDef
  {
    public double BaseDef;
    public double Max;
    public double MonsterLv;
    public double MonsterBaseLv;

    public double GetValue()
    {
      return this.BaseDef + Math.Max(this.MonsterLv - this.MonsterBaseLv, 0.0) * 20.0;
    }
  }

  public class EnemyRoundLevel
  {
    public double InitialLevel;
    public double InitialLevelAdd;
    public double EndlessRd;

    public double GetValue()
    {
      return Utility.Round(Math.Pow(this.InitialLevel, this.InitialLevelAdd)) + this.EndlessRd;
    }
  }

  public class EnemyRoundLevel1
  {
    public double InitialLevel;
    public double InitialLevelAdd;
    public double EndlessRd;

    public double GetValue()
    {
      return Utility.Round(Math.Pow(this.InitialLevel, this.InitialLevelAdd)) + this.EndlessRd;
    }
  }

  public class EnemyRoundLevel2
  {
    public double InitialLevel;
    public double InitialLevelAdd;
    public double EndlessRd;

    public double GetValue()
    {
      return Utility.Round(Math.Pow(this.InitialLevel, this.InitialLevelAdd)) + this.EndlessRd;
    }
  }

  public class EnemyRoundLevel3
  {
    public double InitialLevel;
    public double InitialLevelAdd;
    public double EndlessRd;

    public double GetValue()
    {
      return Utility.Round(Math.Pow(this.InitialLevel, this.InitialLevelAdd)) + this.EndlessRd;
    }
  }

  public class EnemyRoundLevel4
  {
    public double InitialLevel;
    public double InitialLevelAdd;
    public double EndlessRd;

    public double GetValue()
    {
      return Utility.Round(Math.Pow(this.InitialLevel, this.InitialLevelAdd)) + this.EndlessRd;
    }
  }

  public class EnemyRoundLevel5
  {
    public double InitialLevel;
    public double InitialLevelAdd;
    public double EndlessRd;

    public double GetValue()
    {
      return Utility.Round(Math.Pow(this.InitialLevel, this.InitialLevelAdd)) + this.EndlessRd;
    }
  }

  public class EnemyRoundLevel6
  {
    public double InitialLevel;
    public double InitialLevelAdd;
    public double EndlessRd;

    public double GetValue()
    {
      return Utility.Round(Math.Pow(this.InitialLevel, this.InitialLevelAdd)) + this.EndlessRd;
    }
  }

  public class EnemyRoundLevel7
  {
    public double InitialLevel;
    public double InitialLevelAdd;
    public double EndlessRd;

    public double GetValue()
    {
      return Utility.Round(Math.Pow(this.InitialLevel, this.InitialLevelAdd)) + this.EndlessRd;
    }
  }

  public class EndlessRd
  {
    public double EndlessRound;

    public double GetValue() => this.EndlessRound - 1.0;
  }

  public class InitialLevelAdd
  {
    public double EndlessRd;

    public double GetValue() => 1.0 + this.EndlessRd / 66.0;
  }

  public class ModTriggerRate
  {
    public double TriggerRate;
    public double lucky;
    public double ModBaseRate;

    public double GetValue() => this.TriggerRate * (1.0 + this.lucky) * this.ModBaseRate;
  }

  public class RerollCost
  {
    public double RerollNumber;

    public double GetValue() => Math.Min(this.RerollNumber, 10.0) * 1000.0 + 1000.0;
  }

  public class RerollMRLimit
  {
    public double RerollNumber;

    public double GetValue() => Math.Min(this.RerollNumber, 10.0) + 5.0;
  }

  public class CRCurrentRate
  {
    public double CRCurrentLevel;
    public double Max;

    public double GetValue()
    {
      return Utility.Round(Math.Log(Math.Min(100.0, this.CRCurrentLevel)) + 1.0, 2) + Math.Max(0.0, 0.01 * (this.CRCurrentLevel - 100.0) * Math.Min(1.0, Utility.Round(this.CRCurrentLevel / 100.0)));
    }
  }

  public class CRCurrentLevel
  {
    public double Max;
    public double PlayerDone;

    public double GetValue() => Utility.Round(Math.Max(this.PlayerDone, 5.0) / 10.0);
  }

  public class CRQuestleft
  {
    public double Max;
    public double PlayerDone;

    public double GetValue()
    {
      return Math.Max(0.0, Math.Min(15.0 - this.PlayerDone, 1.0)) * (15.0 - this.PlayerDone) + (10.0 - Math.IEEERemainder(this.PlayerDone - 15.0, 10.0)) * Math.Min(1.0, Math.Max(this.PlayerDone - 14.0, 0.0));
    }
  }

  public class EnemyFallDmg
  {
    public double EnemyMaxHp;
    public double FallDistance;

    public double GetValue() => this.EnemyMaxHp * (this.FallDistance - 3.0) * 0.1;
  }

  public class ImpactDmg
  {
    public double FullImpactDmg;
    public double ImpactTime;

    public double GetValue() => this.FullImpactDmg * Math.Pow(this.ImpactTime, 0.5);
  }

  public class ImpactTime
  {
    public double TheoryTime;
    public double RealTime;

    public double GetValue() => (this.TheoryTime - this.RealTime) / this.TheoryTime;
  }

  public class WellingPoint1
  {
    public double KillPoint;
    public double LiveTime;

    public double GetValue() => this.KillPoint * Math.Log(1.5 + this.LiveTime);
  }

  public class WellingPoint2
  {
    public double KillPoint;
    public double wellinground;

    public double GetValue() => this.KillPoint + this.wellinground * 50.0;
  }

  public class ShieldHpFix
  {
    public double ShieldOrHp;
    public FormulaUtilities.HpAttackFix hpattackfix;
    public FormulaUtilities.ShieldAttackFix shieldattackfix;

    public double GetValue()
    {
      return (1.0 - this.ShieldOrHp) * this.hpattackfix.GetValue() + this.ShieldOrHp * this.shieldattackfix.GetValue();
    }
  }

  public class HpAttackFix
  {
    public double HpDamageAttackFix;
    public double HpDamageDefFix;

    public double GetValue() => this.HpDamageAttackFix - this.HpDamageDefFix;
  }

  public class ShieldAttackFix
  {
    public double ShieldDamageAttackFix;
    public double ShieldDamageDefFix;

    public double GetValue() => this.ShieldDamageAttackFix - this.ShieldDamageDefFix;
  }

  public class ElementWeaponDmgShow
  {
    public double WpElement0;
    public double WpElement1;
    public double WpElement2;
    public double WpElement3;
    public double WpElement4;
    public double WpElement5;
    public double WpElement6;
    public double WpElement7;
    public double WpElement8;
    public double WpElement9;
    public double WpElement10;

    public double GetValue()
    {
      return this.WpElement0 + this.WpElement1 + this.WpElement2 + this.WpElement3 + this.WpElement4 + this.WpElement5 + this.WpElement6 + this.WpElement7 + this.WpElement8 + this.WpElement9 + this.WpElement10;
    }
  }

  public class ElementWeaponDotFormula
  {
    public double DotFix;
    public double WeaponElementSum;
    public double UnitElementResist;
    public double APDefFix;
    public double CritMultValue;
    public double SpecialAtk;
    public double WpDotFix;
    public FormulaUtilities.AttachDamageFix attachdamagefix;

    public double GetValue()
    {
      return this.DotFix * this.WeaponElementSum * this.UnitElementResist * this.APDefFix * this.CritMultValue * this.SpecialAtk * this.attachdamagefix.GetValue() * (1.0 + this.WpDotFix);
    }
  }

  public class ElementFrameDotFormula
  {
    public double DotFix;
    public double FrameElementDmg;
    public double UnitElementResist;
    public double APDefFix;
    public double SpecialAtk;
    public double CritMultValue;
    public FormulaUtilities.FMElementDmg fmelementdmg;

    public double GetValue()
    {
      return this.DotFix * this.fmelementdmg.GetValue() * this.FrameElementDmg * this.UnitElementResist * this.APDefFix * this.SpecialAtk * this.CritMultValue;
    }
  }

  public class ElementEnemyDotFormula
  {
    public double DotFix;
    public double EnemyElementSum;
    public double UnitElementResist;

    public double GetValue() => this.DotFix * this.EnemyElementSum * this.UnitElementResist;
  }

  public class ElementDotDuration
  {
    public double Duration;
    public double DotDuration;

    public double GetValue() => this.Duration * this.DotDuration;
  }

  public class CritMult
  {
    public double CritMultDmg;
    public double CritMultFix;
    public double WPBackCirtMultiplier;
    public double CritLevel;

    public double GetValue()
    {
      return (this.CritMultDmg + this.CritMultFix + this.WPBackCirtMultiplier) * this.CritLevel;
    }
  }

  public class CritRate
  {
    public double Crit;
    public double CritRateFix;
    public double CritFix;

    public double GetValue() => this.Crit + this.CritRateFix + this.CritFix;
  }

  public class ModPoint
  {
    public double BasePoint;
    public double ModLevel;

    public double GetValue() => this.BasePoint * this.ModLevel;
  }

  public class EnemyExtraDmg
  {
    public double EachElmtMult;
    public double EnemyAttackFix;

    public double GetValue() => this.EachElmtMult + this.EnemyAttackFix;
  }

  public class Element7DotRangFormula
  {
    public double DotMaxRangFixElement7;
    public double BaseRang;
    public double BuffLayers;

    public double GetValue()
    {
      return Math.Min(6.0 * (1.0 + this.DotMaxRangFixElement7), this.BaseRang + (this.BuffLayers - 1.0) * 0.3);
    }
  }

  public class RougueShopPrice
  {
    public double Max;
    public double Discount;
    public double BasePrice;
    public double Wave;

    public double GetValue()
    {
      return Math.Max(0.0, this.Discount) * (this.BasePrice + this.Wave + this.BasePrice * this.Wave * 0.1);
    }
  }

  public class TimeAddFormula
  {
    public double Attribute;
    public double Val1;
    public double Val2;

    public double GetValue() => this.Attribute * this.Val1 + this.Val2;
  }

  public class ChargeWeaponElementFlagDmg
  {
    public double ChargeWpE0;
    public double ChargeWpE1;
    public double ChargeWpE2;
    public double ChargeWpE3;
    public double ChargeWpE4;
    public double ChargeWpE5;
    public double ChargeWpE6;
    public double ChargeWpE7;
    public double ChargeWpE8;
    public double ChargeWpE9;
    public double ChargeWpE10;

    public double GetValue()
    {
      return this.ChargeWpE0 + this.ChargeWpE1 + this.ChargeWpE2 + this.ChargeWpE3 + this.ChargeWpE4 + this.ChargeWpE5 + this.ChargeWpE6 + this.ChargeWpE7 + this.ChargeWpE8 + this.ChargeWpE9 + this.ChargeWpE10;
    }
  }

  public class ActivityRewardsFormula
  {
    public double RewardsBaseValue;
    public double RewardsGrowthValue;
    public double MRRank;
    public double RewardStageIndex;

    public double GetValue()
    {
      return (this.RewardsBaseValue + this.RewardsGrowthValue * this.MRRank) * this.RewardStageIndex / 10.0;
    }
  }

  public class InteractionHealth
  {
    public double BaseHp;
    public double InteractionHealthFix;
    public double EndlessRound;

    public double GetValue()
    {
      return this.BaseHp * this.InteractionHealthFix * (1.0 + this.EndlessRound * 0.1);
    }
  }

  public class InteractionAttack
  {
    public double BaseDmg;
    public double InteractionAttackFix;
    public double EndlessRound;

    public double GetValue()
    {
      return this.BaseDmg * this.InteractionAttackFix * (1.0 + this.EndlessRound * 0.25);
    }
  }

  public class DroneAPBaseAtkDmgIn
  {
    public double CompMult;
    public double SkillMult;
    public double Attack;
    public double APDefFix;
    public FormulaUtilities.CritMult critmult;

    public double GetValue()
    {
      return this.CompMult * this.SkillMult * this.Attack * this.APDefFix * this.critmult.GetValue() * (0.99 + (double) UnityEngine.Random.Range(0.0f, 1f) * 0.02);
    }
  }

  public class ShieldDelayTime
  {
    public double CurShd;
    public double MaxShd;
    public double ShieldChargingDelay;

    public double GetValue()
    {
      return 4.0 / Math.Pow(4.0, this.CurShd / this.MaxShd) * this.ShieldChargingDelay;
    }
  }

  public class ShdRegValue
  {
    public double MaxShd;
    public double ShdReg;

    public double GetValue() => 5.0 + 0.03 * this.MaxShd * this.ShdReg;
  }

  public class ConvertReputationEXP
  {
    public double ConvertFinalMonsterExp;

    public double GetValue() => this.ConvertFinalMonsterExp * 0.01;
  }

  public class ShdDefTime
  {
    public double LastShd;
    public double Max;

    public double GetValue()
    {
      return (this.LastShd / 180.0 + 0.0) * Math.Max(0.0, Math.Min(1.0, 54.0 - Math.Max(0.0, this.LastShd))) + (Math.Pow(this.LastShd / 350.0, 0.65) + 0.0) * (Math.Min(1.0, Math.Max(0.0, Math.Max(0.0, this.LastShd) - 53.0)) + Math.Max(0.0, Math.Min(1151.0 - Math.Max(0.0, this.LastShd), 1.0)) - 1.0) + 2.5 * Math.Min(1.0, Math.Max(0.0, Math.Max(0.0, this.LastShd) - 1150.0));
    }
  }

  public class InteractionShd
  {
    public double MaxShd;
    public double InteractionShieldFix;
    public double EndlessRound;

    public double GetValue()
    {
      return this.MaxShd * this.InteractionShieldFix * (1.0 + this.EndlessRound * 0.1);
    }
  }

  public class InteractionShdRegValue
  {
    public double MaxShd;
    public double ShdReg;
    public double InteractionShieldFix;

    public double GetValue() => 5.0 + 0.05 * this.MaxShd * this.ShdReg * this.InteractionShieldFix;
  }

  public class HADmgFixShow
  {
    public double HADmgFix;
    public double RealWeaponDmg;

    public double GetValue() => this.HADmgFix * this.RealWeaponDmg;
  }

  public class SlamDmgFixShow
  {
    public double SlamDmgFix;
    public double RealWeaponDmg;

    public double GetValue() => this.SlamDmgFix * this.RealWeaponDmg;
  }

  public class HeavySlamDmgFixShow
  {
    public double HeavySlamDmgFix;
    public double RealWeaponDmg;

    public double GetValue() => this.HeavySlamDmgFix * this.RealWeaponDmg;
  }

  public class SwordWaveDmgFixShow
  {
    public double SwordWaveDmgFixS;
    public double RealWeaponDmg;

    public double GetValue() => this.SwordWaveDmgFixS * this.RealWeaponDmg;
  }

  public class FinalBattleSupStartTime
  {
    public double BattleSupStartTime;
    public double StartTimeLevelFix;

    public double GetValue() => this.BattleSupStartTime * this.StartTimeLevelFix;
  }
}
