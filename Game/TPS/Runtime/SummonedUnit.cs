// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SummonedUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.GameEvent;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SummonedUnit : BeAIUnit
{
  private static readonly string NORMALCAMP = "Normal";
  public Vector3 BornSize;

  public SummonedObject beObject
  {
    get => (SummonedObject) base.beObject;
    set => base.beObject = (BeAIObject) value;
  }

  public SummonedSht SummonedSht { get; private set; }

  public SharedParams[] LinkEntityDestParamsArray { get; set; }

  public override void OnInit()
  {
    this.SummonedSht = Singleton<ExcelDataLoader>.GetInstance().Get<SummonedSht>(this.ExcelID);
    this.CheckBeUnitCamp();
    base.OnInit();
  }

  public override void InitAttr() => this.InitAttr<SummonedAttr>();

  private void CheckBeUnitCamp()
  {
    object obj;
    if (this.SummonedSht == null || this.SummonedSht.Camp == SummonedUnit.NORMALCAMP || !Enum.TryParse(typeof (BeUnitCamp), this.SummonedSht.Camp, out obj))
      return;
    this.SetBeUnitCamp((BeUnitCamp) obj);
  }

  protected override void AddGameEventIfNeed()
  {
    this.AddSkillBuff(this.SummonedSht.SkillPs);
    if (this.SummonedSht.DmgShowBool)
      GameEventManager.AddGameEvent<GameEventSummonedHpSliderHUD>((BaseUnit) this);
    GameEventManager.AddGameEvent<GameEventSummonedDropAward>((BaseUnit) this);
  }

  public override void OnDestroy()
  {
    this.SummonedSht = (SummonedSht) null;
    base.OnDestroy();
  }

  protected override void CalculateDamage(DamageProcessInfo damageProcessInfo)
  {
    damageProcessInfo = this.FixedDamage(damageProcessInfo);
    if (!this.SummonedSht.AttachType)
      return;
    float num1 = 0.0f;
    float num2 = 0.0f;
    foreach (OneElement element in (IEnumerable<OneElement>) damageProcessInfo.elementInfo.Elements)
    {
      double num3 = (double) num1;
      ElementRateInfo rate = element.Rate;
      double baseRate = (double) rate.BaseRate;
      rate = element.Rate;
      double extraRate = (double) rate.ExtraRate;
      double num4 = (baseRate + extraRate) * (double) element.Damage.OriginDamage;
      num1 = (float) (num3 + num4);
      num2 += element.Damage.OriginDamage;
    }
    float num5 = num1 / num2;
    float fixedDamage = (double) num5 >= 1.5 ? Utility.Round(num5) : 1f;
    damageProcessInfo.ReCalculateByFixedDamage(fixedDamage);
    damageProcessInfo.AddFlag(DamageFlag.FixedDmg);
  }

  protected override bool TakeDamage(DamageProcessInfo damageProcessInfo)
  {
    int num = base.TakeDamage(damageProcessInfo) ? 1 : 0;
    if (!damageProcessInfo.Attacker.IsLocalPlayer())
      return num != 0;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>("OnEnemyHitByCharacter", damageProcessInfo);
    return num != 0;
  }

  protected override bool CanShowDamageText() => this.SummonedSht.DmgShowBool;

  protected override StateFlag SetBuffStateToObjectState(StateType type)
  {
    StateFlag objectState = StateFlag.NUll;
    switch (type)
    {
      case StateType.Stun:
        objectState = StateFlag.BlockSkill | StateFlag.StopAITree | StateFlag.InterruptSkills | StateFlag.Stun;
        break;
      case StateType.Root:
        objectState = StateFlag.StopAITree | StateFlag.InterruptSkills | StateFlag.FalterFall;
        break;
      case StateType.Silence:
        objectState = StateFlag.BlockSkill | StateFlag.InterruptSkills;
        break;
      case StateType.Invincible:
        objectState = StateFlag.Invincible;
        break;
      case StateType.Invisible:
        objectState = StateFlag.BInvisible;
        break;
      case StateType.UnArm:
        objectState = StateFlag.UnArm;
        break;
      case StateType.Ghost:
        objectState = StateFlag.Ghost;
        break;
    }
    return objectState;
  }

  public override float GetDestroyTimer() => 0.0f;

  protected override void InitCamp() => this.Camp = this.SummonedSht.CampType;

  public override float GetRunSpd(int index)
  {
    return this.GetAttrValue(AttributeType.EnmRunSpd, AttributeStateType.Final, false);
  }

  public float GetElementRate(int eleNum, MaterialType materialType)
  {
    float[] numArray;
    return !DamageCalculator.MatToRate.TryGetValue(materialType, out numArray) ? 1f : numArray[eleNum];
  }

  public float GetElementRate(int eleNum)
  {
    MaterialType materialType = this.GetMaterialType();
    float[] numArray;
    return !DamageCalculator.MatToRate.TryGetValue(materialType, out numArray) ? 1f : numArray[eleNum];
  }

  public MaterialType GetMaterialType()
  {
    SummonedSht summonedSht = this.SummonedSht;
    return summonedSht == null ? MaterialType.Null : summonedSht.MaterialType;
  }

  public float GetElementRate(ElementFlag elementType)
  {
    SummonedSht summonedSht = this.SummonedSht;
    MaterialType key = summonedSht != null ? summonedSht.MaterialType : MaterialType.Null;
    float[] numArray;
    if (!DamageCalculator.MatToRate.TryGetValue(key, out numArray))
      return 1f;
    int index = Util.EnumIntToIndex((int) elementType);
    return index < 0 || index >= numArray.Length ? 1f : numArray[index];
  }

  public float GetElementExtraRate(int eleNum)
  {
    return this.SummonedSht?.ElementExtraRate == null || eleNum < 0 || eleNum >= this.SummonedSht.ElementExtraRate.Length ? 0.0f : this.SummonedSht.ElementExtraRate[eleNum];
  }

  public float GetElementExtraRate(ElementFlag elementType)
  {
    int index = Util.EnumIntToIndex((int) elementType);
    return this.SummonedSht?.ElementExtraRate == null || index < 0 || index >= this.SummonedSht.ElementExtraRate.Length ? 0.0f : this.SummonedSht.ElementExtraRate[index];
  }

  public float GetElementDmgFix(DamageProcessInfo damageProcessInfo, ElementFlag elementFlag)
  {
    return 0.0f;
  }

  public override float GetThreatSwitch() => this.SummonedSht.BeThreat ? 1f : 0.0f;
}
