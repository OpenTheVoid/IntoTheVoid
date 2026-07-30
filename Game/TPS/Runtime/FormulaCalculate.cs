// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FormulaCalculate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class FormulaCalculate
{
  public static FormulaUtilities.EnmFinalDmg enmFinalDmg = new FormulaUtilities.EnmFinalDmg();
  public static FormulaUtilities.EnmTotalAttribute enmTotalAttribute = new FormulaUtilities.EnmTotalAttribute();
  public static FormulaUtilities.CritRate critRate = new FormulaUtilities.CritRate();
  public static FormulaUtilities.CritMult critMult = new FormulaUtilities.CritMult();
  public static FormulaUtilities.AttackSpd attackSpd = new FormulaUtilities.AttackSpd();
  public static FormulaUtilities.ExAtkSpd exAtkSpd = new FormulaUtilities.ExAtkSpd();
  public static FormulaUtilities.DFF dffFor = new FormulaUtilities.DFF();
  public static FormulaUtilities.ChestCost chestCost = new FormulaUtilities.ChestCost();
  public static FormulaUtilities.GoldGain_Run goldGain_Run = new FormulaUtilities.GoldGain_Run();
  public static FormulaUtilities.CreditEarn creditEarn = new FormulaUtilities.CreditEarn();
  public static FormulaUtilities.EnemySeek enemySeek = new FormulaUtilities.EnemySeek();
  public static FormulaUtilities.BuffVal cal = new FormulaUtilities.BuffVal();
  public static FormulaUtilities.FallDmg fallDmg = new FormulaUtilities.FallDmg();
  public static FormulaUtilities.CoolDownFix coolDown = new FormulaUtilities.CoolDownFix();
  public static FormulaUtilities.FinalEnergy energyRecovery = new FormulaUtilities.FinalEnergy();
  public static FormulaUtilities.FinalProperty finalProperty = new FormulaUtilities.FinalProperty();
  public static FormulaUtilities.FinalShldRegDelay finalShldRegDelay = new FormulaUtilities.FinalShldRegDelay();
  public static FormulaUtilities.EnemyThreat EnemyThreat = new FormulaUtilities.EnemyThreat();
  public static FormulaUtilities.SumAttribute SumAttribute = new FormulaUtilities.SumAttribute();
  public static FormulaUtilities.SurfaceScale SurfaceScale = new FormulaUtilities.SurfaceScale();
  public static FormulaUtilities.BulletRateAmend BulletRateAmend = new FormulaUtilities.BulletRateAmend();
  public static FormulaUtilities.TotalVolume TotalVolume = new FormulaUtilities.TotalVolume();
  public static FormulaUtilities.FinalOut FinalOut = new FormulaUtilities.FinalOut();
  public static FormulaUtilities.APAtkDmgIn APAtkDmgIn = new FormulaUtilities.APAtkDmgIn();
  public static FormulaUtilities.APBaseAtkDmgIn APBaseAtkDmgIn = new FormulaUtilities.APBaseAtkDmgIn();
  public static FormulaUtilities.APBaseSkillNAtkDmgIn APBaseSkillNAtkDmgIn = new FormulaUtilities.APBaseSkillNAtkDmgIn();
  public static FormulaUtilities.WPElementDmg WPElementDmg = new FormulaUtilities.WPElementDmg();
  public static FormulaUtilities.FMElementDmg FMElementDmg = new FormulaUtilities.FMElementDmg();
  public static FormulaUtilities.x_FinalCDReduce x_FinalCDReduce = new FormulaUtilities.x_FinalCDReduce();
  public static FormulaUtilities.AttachDamageFix AttachDamageFix = new FormulaUtilities.AttachDamageFix();
  public static FormulaUtilities.FrameAttachDamageFix FrameAttachDamageFix = new FormulaUtilities.FrameAttachDamageFix();
  public static FormulaUtilities.DistanceFix DistanceFix = new FormulaUtilities.DistanceFix();
  public static FormulaUtilities.APDefFix APDefFix = new FormulaUtilities.APDefFix();
  public static FormulaUtilities.APDefSkillFix APDefSkillFix = new FormulaUtilities.APDefSkillFix();
  public static FormulaUtilities.EnemyAPDefFix EnemyAPDefFix = new FormulaUtilities.EnemyAPDefFix();
  public static FormulaUtilities.EnemyAPDefSkillFix EnemyAPDefSkillFix = new FormulaUtilities.EnemyAPDefSkillFix();
  public static FormulaUtilities.APDefSkillFixELMT5 APDefSkillFixELMT5 = new FormulaUtilities.APDefSkillFixELMT5();
  public static FormulaUtilities.Penetration pentration = new FormulaUtilities.Penetration();
  public static FormulaUtilities.SpeedAnimationRate SpeedAnimationRate = new FormulaUtilities.SpeedAnimationRate();
  public static FormulaUtilities.MonsterExp MonsterExp = new FormulaUtilities.MonsterExp();
  public static FormulaUtilities.FraDistributeExp fraDistributeExp = new FormulaUtilities.FraDistributeExp();
  public static FormulaUtilities.WeaponDistributeExp WeaponDistributeExp = new FormulaUtilities.WeaponDistributeExp();
  public static FormulaUtilities.FinalMonsterExp FinalMonsterExp = new FormulaUtilities.FinalMonsterExp();
  public static FormulaUtilities.MacheDistributeExp MechaDistributeExp = new FormulaUtilities.MacheDistributeExp();
  public static FormulaUtilities.servantDistributeExp ServantDistributeExp = new FormulaUtilities.servantDistributeExp();
  public static FormulaUtilities.TowerDistributeExp TowerDistributeExp = new FormulaUtilities.TowerDistributeExp();
  public static FormulaUtilities.EpicMonsterHp EpicMonsterHp = new FormulaUtilities.EpicMonsterHp();
  public static FormulaUtilities.EpicMonsterShield EpicMonsterShield = new FormulaUtilities.EpicMonsterShield();
  public static FormulaUtilities.EpicMonsterAtk EpicMonsterAtk = new FormulaUtilities.EpicMonsterAtk();
  public static FormulaUtilities.EpicMonsterDef EpicMonsterDef = new FormulaUtilities.EpicMonsterDef();
  public static FormulaUtilities.EliteMonsterHp EliteMonsterHp = new FormulaUtilities.EliteMonsterHp();
  public static FormulaUtilities.EliteMonsterShield EliteMonsterShield = new FormulaUtilities.EliteMonsterShield();
  public static FormulaUtilities.EliteMonsterAtk EliteMonsterAtk = new FormulaUtilities.EliteMonsterAtk();
  public static FormulaUtilities.EliteMonsterDef EliteMonsterDef = new FormulaUtilities.EliteMonsterDef();
  public static FormulaUtilities.OrdinaryMonsterHp OrdinaryMonsterHp = new FormulaUtilities.OrdinaryMonsterHp();
  public static FormulaUtilities.OrdinaryMonsterShield OrdinaryMonsterShield = new FormulaUtilities.OrdinaryMonsterShield();
  public static FormulaUtilities.OrdinaryMonsterAtk OrdinaryMonsterAtk = new FormulaUtilities.OrdinaryMonsterAtk();
  public static FormulaUtilities.OrdinaryMonsterDef OrdinaryMonsterDef = new FormulaUtilities.OrdinaryMonsterDef();
  public static FormulaUtilities.PunyMonsterHp PunyMonsterHp = new FormulaUtilities.PunyMonsterHp();
  public static FormulaUtilities.PunyMonsterShield PunyMonsterShield = new FormulaUtilities.PunyMonsterShield();
  public static FormulaUtilities.PunyMonsterAtk PunyMonsterAtk = new FormulaUtilities.PunyMonsterAtk();
  public static FormulaUtilities.PunyMonsterDef PunyMonsterDef = new FormulaUtilities.PunyMonsterDef();
  public static FormulaUtilities.LevelGap LevelGap = new FormulaUtilities.LevelGap();
  public static FormulaUtilities.Transition Transition = new FormulaUtilities.Transition();
  public static FormulaUtilities.Smoothstep Smoothstep = new FormulaUtilities.Smoothstep();
  public static FormulaUtilities.StalkerHp StalkerHp = new FormulaUtilities.StalkerHp();
  public static FormulaUtilities.StalkerAtk StalkerAtk = new FormulaUtilities.StalkerAtk();
  public static FormulaUtilities.StalkerDef StalkerDef = new FormulaUtilities.StalkerDef();
  public static FormulaUtilities.UpLvCostExp UpLvCostExp = new FormulaUtilities.UpLvCostExp();
  public static FormulaUtilities.ModCostGold ModCostGold = new FormulaUtilities.ModCostGold();
  public static FormulaUtilities.ModSellGold ItemSellGold = new FormulaUtilities.ModSellGold();
  public static FormulaUtilities.ModDestructed ModDestructed = new FormulaUtilities.ModDestructed();
  public static FormulaUtilities.SkillRCost SkillRCost = new FormulaUtilities.SkillRCost();
  public static FormulaUtilities.EnergyGainAct EnergyGainAct = new FormulaUtilities.EnergyGainAct();
  public static FormulaUtilities.BuildVipSpeed BuildVipSpeed = new FormulaUtilities.BuildVipSpeed();
  public static FormulaUtilities.Recoil Recoil = new FormulaUtilities.Recoil();
  public static FormulaUtilities.CrosshairRangeShow CrosshairRangeShow = new FormulaUtilities.CrosshairRangeShow();
  public static FormulaUtilities.EnemyRoundLevel EnemyRoundLevel = new FormulaUtilities.EnemyRoundLevel();
  public static FormulaUtilities.EnemyRoundLevel1 EnemyRoundLevel1 = new FormulaUtilities.EnemyRoundLevel1();
  public static FormulaUtilities.EnemyRoundLevel2 EnemyRoundLevel2 = new FormulaUtilities.EnemyRoundLevel2();
  public static FormulaUtilities.EnemyRoundLevel3 EnemyRoundLevel3 = new FormulaUtilities.EnemyRoundLevel3();
  public static FormulaUtilities.EnemyRoundLevel4 EnemyRoundLevel4 = new FormulaUtilities.EnemyRoundLevel4();
  public static FormulaUtilities.EnemyRoundLevel5 EnemyRoundLevel5 = new FormulaUtilities.EnemyRoundLevel5();
  public static FormulaUtilities.EnemyRoundLevel6 EnemyRoundLevel6 = new FormulaUtilities.EnemyRoundLevel6();
  public static FormulaUtilities.EnemyRoundLevel7 EnemyRoundLevel7 = new FormulaUtilities.EnemyRoundLevel7();
  public static FormulaUtilities.InitialLevelAdd InitialLevelAdd = new FormulaUtilities.InitialLevelAdd();
  public static FormulaUtilities.EndlessRd EndlessRd = new FormulaUtilities.EndlessRd();
  public static FormulaUtilities.EnemyFallDmg EnemyFallDmg = new FormulaUtilities.EnemyFallDmg();
  public static FormulaUtilities.ImpactDmg ImpactDmg = new FormulaUtilities.ImpactDmg();
  public static FormulaUtilities.ImpactTime ImpactTime = new FormulaUtilities.ImpactTime();
  public static FormulaUtilities.WellingPoint1 WellingPoint1 = new FormulaUtilities.WellingPoint1();
  public static FormulaUtilities.WellingPoint2 WellingPoint2 = new FormulaUtilities.WellingPoint2();
  public static FormulaUtilities.HpAttackFix HpAttackFix = new FormulaUtilities.HpAttackFix();
  public static FormulaUtilities.ShieldAttackFix ShieldAttackFix = new FormulaUtilities.ShieldAttackFix();
  public static FormulaUtilities.ElementWeaponDmgShow ElementWeaponDmgShow = new FormulaUtilities.ElementWeaponDmgShow();
  public static FormulaUtilities.ElementWeaponDotFormula ElementWeaponDotFormula = new FormulaUtilities.ElementWeaponDotFormula();
  public static FormulaUtilities.ElementFrameDotFormula ElementFrameDotFormula = new FormulaUtilities.ElementFrameDotFormula();
  public static FormulaUtilities.ElementEnemyDotFormula ElementEnemyDotFormula = new FormulaUtilities.ElementEnemyDotFormula();
  public static FormulaUtilities.ElementDotDuration ElementDotDuration = new FormulaUtilities.ElementDotDuration();
  public static FormulaUtilities.EnemyExtraDmg EnemyExtraDmg = new FormulaUtilities.EnemyExtraDmg();
  public static FormulaUtilities.Element7DotRangFormula Element7DotRangFormula = new FormulaUtilities.Element7DotRangFormula();
  public static FormulaUtilities.RougueShopPrice RougueShopPrice = new FormulaUtilities.RougueShopPrice();
  public static FormulaUtilities.ModPoint ModPoint = new FormulaUtilities.ModPoint();
  public static FormulaUtilities.TimeAddFormula TimeAddFormula = new FormulaUtilities.TimeAddFormula();
  public static FormulaUtilities.ChargeWeaponElementFlagDmg ChargeWeaponElementFlagDmg = new FormulaUtilities.ChargeWeaponElementFlagDmg();
  public static FormulaUtilities.ServantHp ServantHp = new FormulaUtilities.ServantHp();
  public static FormulaUtilities.ServantAtk ServantAtk = new FormulaUtilities.ServantAtk();
  public static FormulaUtilities.ServantDef ServantDef = new FormulaUtilities.ServantDef();
  public static FormulaUtilities.ServantShield ServantShield = new FormulaUtilities.ServantShield();
  public static FormulaUtilities.ActivityRewardsFormula ActivityRewardsFormula = new FormulaUtilities.ActivityRewardsFormula();
  public static FormulaUtilities.InteractionAttack InteractionAttack = new FormulaUtilities.InteractionAttack();
  public static FormulaUtilities.InteractionHealth InteractionHealth = new FormulaUtilities.InteractionHealth();
  public static FormulaUtilities.DroneAPBaseAtkDmgIn DroneAPBaseAtkDmgIn = new FormulaUtilities.DroneAPBaseAtkDmgIn();
  public static FormulaUtilities.ShieldDelayTime ShieldDelayTime = new FormulaUtilities.ShieldDelayTime();
  public static FormulaUtilities.ShdRegValue ShdRegValue = new FormulaUtilities.ShdRegValue();
  public static FormulaUtilities.ShdDefTime ShdDefTime = new FormulaUtilities.ShdDefTime();
  public static FormulaUtilities.StalkerEnemyLevel StalkerEnemyLevel = new FormulaUtilities.StalkerEnemyLevel();
  public static FormulaUtilities.InteractionShd InteractionShd = new FormulaUtilities.InteractionShd();
  public static FormulaUtilities.InteractionShdRegValue InteractionShdRegValue = new FormulaUtilities.InteractionShdRegValue();
  public static FormulaUtilities.HADmgFixShow HADmgFixShow = new FormulaUtilities.HADmgFixShow();
  public static FormulaUtilities.SlamDmgFixShow SlamDmgFixShow = new FormulaUtilities.SlamDmgFixShow();
  public static FormulaUtilities.HeavySlamDmgFixShow HeavySlamDmgFixShow = new FormulaUtilities.HeavySlamDmgFixShow();
  public static FormulaUtilities.SwordWaveDmgFixShow SwordWaveDmgFixShow = new FormulaUtilities.SwordWaveDmgFixShow();
  public static FormulaUtilities.FinalBattleSupStartTime FinalBattleSupStartTime = new FormulaUtilities.FinalBattleSupStartTime();
  private static System.Random _random = new System.Random();

  public static float GetEnemySeek(double threat, double distance, double uiDistance)
  {
    FormulaCalculate.enemySeek.Distance = distance;
    FormulaCalculate.enemySeek.Threat = threat;
    FormulaCalculate.enemySeek.UIDistance = uiDistance;
    return (float) FormulaCalculate.enemySeek.GetValue();
  }

  public static int GetTetherPointVolume(float rider)
  {
    FormulaCalculate.TotalVolume.TetherRadius = (double) rider;
    return (int) FormulaCalculate.TotalVolume.GetValue();
  }

  public static int GetShrapnelValue(float pelletCount)
  {
    int num1 = (int) pelletCount;
    float num2 = pelletCount - (float) num1;
    return (double) num2 == 0.0 || FormulaCalculate._random.NextDouble() >= (double) num2 ? num1 : num1 + 1;
  }

  public static float GetFinalOut(
    float baseOut,
    float weaponBase,
    float shellBase,
    float modPct,
    float modValue,
    float modAddMultPct,
    float charRareValue)
  {
    if ((double) modAddMultPct == 0.0)
      modAddMultPct = 1f;
    FormulaCalculate.FinalOut.BaseOut = (double) baseOut;
    FormulaCalculate.FinalOut.WeaponBaseOut = (double) weaponBase;
    FormulaCalculate.FinalOut.ShellBaseOut = (double) shellBase;
    FormulaCalculate.FinalOut.ModPct = (double) modPct;
    FormulaCalculate.FinalOut.ModValue = (double) modValue;
    FormulaCalculate.FinalOut.ModAddMultPct = (double) modAddMultPct;
    FormulaCalculate.FinalOut.CharRareValue = (double) charRareValue;
    return (float) FormulaCalculate.FinalOut.GetValue();
  }

  public static float GetSpdMult(float spdMult)
  {
    FormulaCalculate.SpeedAnimationRate.MoveSpd = (double) spdMult;
    return (float) FormulaCalculate.SpeedAnimationRate.GetValue();
  }

  public static float GetPenetration(
    float baseOut,
    float weaponBaseOut,
    float frameOut,
    float modPct)
  {
    FormulaCalculate.pentration.BaseOut = (double) baseOut;
    FormulaCalculate.pentration.WeaponBaseOut = (double) weaponBaseOut;
    FormulaCalculate.pentration.FrameOut = (double) frameOut;
    FormulaCalculate.pentration.ModPct = (double) modPct;
    return (float) FormulaCalculate.pentration.GetValue();
  }

  public static float GetMonsterAtk(
    EnmType enmType,
    float baseAttr,
    int monsterLv,
    int monsterBaseLv)
  {
    FormulaUtilities.LevelGap levelGap = FormulaCalculate.LevelGap;
    levelGap.MonsterLv = (double) monsterLv;
    levelGap.MonsterBaseLv = (double) monsterBaseLv;
    switch (enmType)
    {
      case EnmType.Ordinary:
        FormulaCalculate.OrdinaryMonsterAtk.BaseAtk = (double) baseAttr;
        FormulaCalculate.OrdinaryMonsterAtk.levelgap = levelGap;
        return (float) FormulaCalculate.OrdinaryMonsterAtk.GetValue();
      case EnmType.Elite:
        FormulaCalculate.EliteMonsterAtk.BaseAtk = (double) baseAttr;
        FormulaCalculate.EliteMonsterAtk.levelgap = levelGap;
        return (float) FormulaCalculate.EliteMonsterAtk.GetValue();
      case EnmType.Epic:
        FormulaCalculate.EpicMonsterAtk.BaseAtk = (double) baseAttr;
        FormulaCalculate.EpicMonsterAtk.levelgap = levelGap;
        return (float) FormulaCalculate.EpicMonsterAtk.GetValue();
      case EnmType.Puny:
        FormulaCalculate.PunyMonsterAtk.BaseAtk = (double) baseAttr;
        FormulaCalculate.PunyMonsterAtk.levelgap = levelGap;
        return (float) FormulaCalculate.PunyMonsterAtk.GetValue();
      default:
        LogManager.LogError($"Dont Find EnmType={enmType}");
        return 0.0f;
    }
  }

  public static float GetMonsterDef(
    EnmType enmType,
    float baseAttr,
    int monsterLv,
    int monsterBaseLv)
  {
    FormulaUtilities.LevelGap levelGap = FormulaCalculate.LevelGap;
    levelGap.MonsterLv = (double) monsterLv;
    levelGap.MonsterBaseLv = (double) monsterBaseLv;
    FormulaUtilities.Smoothstep smoothstep = FormulaCalculate.Smoothstep;
    smoothstep.levelgap = levelGap;
    FormulaUtilities.Transition transition = FormulaCalculate.Transition;
    transition.levelgap = levelGap;
    smoothstep.transition = transition;
    switch (enmType)
    {
      case EnmType.Ordinary:
        FormulaCalculate.OrdinaryMonsterDef.BaseDef = (double) baseAttr;
        FormulaCalculate.OrdinaryMonsterDef.levelgap = levelGap;
        FormulaCalculate.OrdinaryMonsterDef.smoothstep = smoothstep;
        return (float) FormulaCalculate.OrdinaryMonsterDef.GetValue();
      case EnmType.Elite:
        FormulaCalculate.EliteMonsterDef.BaseDef = (double) baseAttr;
        FormulaCalculate.EliteMonsterDef.levelgap = levelGap;
        FormulaCalculate.EliteMonsterDef.smoothstep = smoothstep;
        return (float) FormulaCalculate.EliteMonsterDef.GetValue();
      case EnmType.Epic:
        FormulaCalculate.EpicMonsterDef.BaseDef = (double) baseAttr;
        FormulaCalculate.EpicMonsterDef.levelgap = levelGap;
        FormulaCalculate.EpicMonsterDef.smoothstep = smoothstep;
        return (float) FormulaCalculate.EpicMonsterDef.GetValue();
      case EnmType.Puny:
        FormulaCalculate.PunyMonsterDef.BaseDef = (double) baseAttr;
        FormulaCalculate.PunyMonsterDef.levelgap = levelGap;
        FormulaCalculate.PunyMonsterDef.smoothstep = smoothstep;
        return (float) FormulaCalculate.PunyMonsterDef.GetValue();
      default:
        LogManager.LogError($"Dont Find EnmType={enmType}");
        return 0.0f;
    }
  }

  public static float GetMonsterHp(
    EnmType enmType,
    FactionType factionType,
    float baseAttr,
    int monsterLv,
    int monsterBaseLv)
  {
    float[] numArray;
    if (!GameConfigUtilities.FactionHp.TryGetValue(factionType, out numArray))
    {
      LogManager.LogError($"@策划 初始化血量失败：GameConfigUtilities.FactionHp 里未填入{factionType}类型的数据");
      return 0.0f;
    }
    if (numArray.Length < 4)
    {
      LogManager.LogError($"@策划 初始化血量失败：GameConfigUtilities.FactionHp 里{factionType}类型的数据长度为{numArray.Length}，不足");
      return 0.0f;
    }
    FormulaUtilities.LevelGap levelGap = FormulaCalculate.LevelGap;
    levelGap.MonsterLv = (double) monsterLv;
    levelGap.MonsterBaseLv = (double) monsterBaseLv;
    FormulaUtilities.Smoothstep smoothstep = FormulaCalculate.Smoothstep;
    smoothstep.levelgap = levelGap;
    FormulaUtilities.Transition transition = FormulaCalculate.Transition;
    transition.levelgap = levelGap;
    smoothstep.transition = transition;
    switch (enmType)
    {
      case EnmType.Ordinary:
        FormulaCalculate.OrdinaryMonsterHp.BaseHp = (double) baseAttr;
        FormulaCalculate.OrdinaryMonsterHp.levelgap = levelGap;
        FormulaCalculate.OrdinaryMonsterHp.smoothstep = smoothstep;
        FormulaCalculate.OrdinaryMonsterHp.FactionHpGrowthRate_1 = (double) numArray[0];
        FormulaCalculate.OrdinaryMonsterHp.FactionHpGrowthRate_2 = (double) numArray[1];
        FormulaCalculate.OrdinaryMonsterHp.FactionHpGrowthPower_1 = (double) numArray[2];
        FormulaCalculate.OrdinaryMonsterHp.FactionHpGrowthPower_2 = (double) numArray[3];
        return (float) FormulaCalculate.OrdinaryMonsterHp.GetValue();
      case EnmType.Elite:
        FormulaCalculate.EliteMonsterHp.BaseHp = (double) baseAttr;
        FormulaCalculate.EliteMonsterHp.levelgap = levelGap;
        FormulaCalculate.EliteMonsterHp.smoothstep = smoothstep;
        FormulaCalculate.EliteMonsterHp.FactionHpGrowthRate_1 = (double) numArray[0];
        FormulaCalculate.EliteMonsterHp.FactionHpGrowthRate_2 = (double) numArray[1];
        FormulaCalculate.EliteMonsterHp.FactionHpGrowthPower_1 = (double) numArray[2];
        FormulaCalculate.EliteMonsterHp.FactionHpGrowthPower_2 = (double) numArray[3];
        return (float) FormulaCalculate.EliteMonsterHp.GetValue();
      case EnmType.Epic:
        FormulaCalculate.EpicMonsterHp.BaseHp = (double) baseAttr;
        FormulaCalculate.EpicMonsterHp.MonsterLv = (double) monsterLv;
        FormulaCalculate.EpicMonsterHp.levelgap = levelGap;
        FormulaCalculate.EpicMonsterHp.smoothstep = smoothstep;
        FormulaCalculate.EpicMonsterHp.FactionHpGrowthRate_1 = (double) numArray[0];
        FormulaCalculate.EpicMonsterHp.FactionHpGrowthRate_2 = (double) numArray[1];
        FormulaCalculate.EpicMonsterHp.FactionHpGrowthPower_1 = (double) numArray[2];
        FormulaCalculate.EpicMonsterHp.FactionHpGrowthPower_2 = (double) numArray[3];
        return (float) FormulaCalculate.EpicMonsterHp.GetValue();
      case EnmType.Puny:
        FormulaCalculate.PunyMonsterHp.BaseHp = (double) baseAttr;
        FormulaCalculate.PunyMonsterHp.levelgap = levelGap;
        FormulaCalculate.PunyMonsterHp.smoothstep = smoothstep;
        FormulaCalculate.PunyMonsterHp.FactionHpGrowthRate_1 = (double) numArray[0];
        FormulaCalculate.PunyMonsterHp.FactionHpGrowthRate_2 = (double) numArray[1];
        FormulaCalculate.PunyMonsterHp.FactionHpGrowthPower_1 = (double) numArray[2];
        FormulaCalculate.PunyMonsterHp.FactionHpGrowthPower_2 = (double) numArray[3];
        return (float) FormulaCalculate.PunyMonsterHp.GetValue();
      default:
        return 0.0f;
    }
  }

  public static float GetMonsterShield(
    EnmType enmType,
    FactionType factionType,
    float baseAttr,
    int monsterLv,
    int monsterBaseLv)
  {
    float[] numArray;
    if (!GameConfigUtilities.FactionShield.TryGetValue(factionType, out numArray))
    {
      LogManager.LogError($"@策划 初始化护盾失败：GameConfigUtilities.FactionShield 里未填入{factionType}类型的数据");
      return 0.0f;
    }
    if (numArray.Length < 4)
    {
      LogManager.LogError($"@策划 初始化护盾失败：GameConfigUtilities.FactionShield 里{factionType}类型的数据长度为{numArray.Length}，不足");
      return 0.0f;
    }
    FormulaUtilities.LevelGap levelGap = FormulaCalculate.LevelGap;
    levelGap.MonsterLv = (double) monsterLv;
    levelGap.MonsterBaseLv = (double) monsterBaseLv;
    FormulaUtilities.Smoothstep smoothstep = FormulaCalculate.Smoothstep;
    smoothstep.levelgap = levelGap;
    FormulaUtilities.Transition transition = FormulaCalculate.Transition;
    transition.levelgap = levelGap;
    smoothstep.transition = transition;
    switch (enmType)
    {
      case EnmType.Ordinary:
        FormulaCalculate.OrdinaryMonsterShield.BaseShield = (double) baseAttr;
        FormulaCalculate.OrdinaryMonsterShield.levelgap = levelGap;
        FormulaCalculate.OrdinaryMonsterShield.smoothstep = smoothstep;
        FormulaCalculate.OrdinaryMonsterShield.FactionShieldGrowthRate_1 = (double) numArray[0];
        FormulaCalculate.OrdinaryMonsterShield.FactionShieldGrowthRate_2 = (double) numArray[1];
        FormulaCalculate.OrdinaryMonsterShield.FactionShieldGrowthPower_1 = (double) numArray[2];
        FormulaCalculate.OrdinaryMonsterShield.FactionShieldGrowthPower_2 = (double) numArray[3];
        return (float) FormulaCalculate.OrdinaryMonsterShield.GetValue();
      case EnmType.Elite:
        FormulaCalculate.EliteMonsterShield.BaseShield = (double) baseAttr;
        FormulaCalculate.EliteMonsterShield.levelgap = levelGap;
        FormulaCalculate.EliteMonsterShield.smoothstep = smoothstep;
        FormulaCalculate.EliteMonsterShield.FactionShieldGrowthRate_1 = (double) numArray[0];
        FormulaCalculate.EliteMonsterShield.FactionShieldGrowthRate_2 = (double) numArray[1];
        FormulaCalculate.EliteMonsterShield.FactionShieldGrowthPower_1 = (double) numArray[2];
        FormulaCalculate.EliteMonsterShield.FactionShieldGrowthPower_2 = (double) numArray[3];
        return (float) FormulaCalculate.EliteMonsterShield.GetValue();
      case EnmType.Epic:
        FormulaCalculate.EpicMonsterShield.BaseShield = (double) baseAttr;
        FormulaCalculate.EpicMonsterShield.MonsterLv = (double) monsterLv;
        FormulaCalculate.EpicMonsterShield.levelgap = levelGap;
        FormulaCalculate.EpicMonsterShield.smoothstep = smoothstep;
        FormulaCalculate.EpicMonsterShield.FactionShieldGrowthRate_1 = (double) numArray[0];
        FormulaCalculate.EpicMonsterShield.FactionShieldGrowthRate_2 = (double) numArray[1];
        FormulaCalculate.EpicMonsterShield.FactionShieldGrowthPower_1 = (double) numArray[2];
        FormulaCalculate.EpicMonsterShield.FactionShieldGrowthPower_2 = (double) numArray[3];
        return (float) FormulaCalculate.EpicMonsterShield.GetValue();
      case EnmType.Puny:
        FormulaCalculate.PunyMonsterShield.BaseShield = (double) baseAttr;
        FormulaCalculate.PunyMonsterShield.levelgap = levelGap;
        FormulaCalculate.PunyMonsterShield.smoothstep = smoothstep;
        FormulaCalculate.PunyMonsterShield.FactionShieldGrowthRate_1 = (double) numArray[0];
        FormulaCalculate.PunyMonsterShield.FactionShieldGrowthRate_2 = (double) numArray[1];
        FormulaCalculate.PunyMonsterShield.FactionShieldGrowthPower_1 = (double) numArray[2];
        FormulaCalculate.PunyMonsterShield.FactionShieldGrowthPower_2 = (double) numArray[3];
        return (float) FormulaCalculate.PunyMonsterShield.GetValue();
      default:
        return 0.0f;
    }
  }

  public static float GetStalkerAtk(float baseAttr, int monsterLv, int monsterBaseLv)
  {
    FormulaCalculate.StalkerAtk.BaseAtk = (double) baseAttr;
    FormulaCalculate.StalkerAtk.MonsterLv = (double) monsterLv;
    FormulaCalculate.StalkerAtk.MonsterBaseLv = (double) monsterBaseLv;
    return (float) FormulaCalculate.StalkerAtk.GetValue();
  }

  public static float GetStalkerDef(float baseAttr, int monsterLv, int monsterBaseLv)
  {
    FormulaCalculate.StalkerDef.BaseDef = (double) baseAttr;
    FormulaCalculate.StalkerDef.MonsterLv = (double) monsterLv;
    FormulaCalculate.StalkerDef.MonsterBaseLv = (double) monsterBaseLv;
    return (float) FormulaCalculate.StalkerDef.GetValue();
  }

  public static float GetStalkerHP(float baseAttr, int monsterLv, int monsterBaseLv)
  {
    FormulaCalculate.StalkerHp.BaseHp = (double) baseAttr;
    FormulaCalculate.StalkerHp.MonsterLv = (double) monsterLv;
    FormulaCalculate.StalkerHp.MonsterBaseLv = (double) monsterBaseLv;
    return (float) FormulaCalculate.StalkerHp.GetValue();
  }

  public static float GetBeAttachPointHp(AttachPointType pointType, float hpRatio, float monsterHp)
  {
    switch (pointType)
    {
      case AttachPointType.Independent:
      case AttachPointType.Limb:
      case AttachPointType.Fragile:
        return monsterHp * hpRatio;
      case AttachPointType.TriesLimit:
        return hpRatio;
      default:
        return 0.0f;
    }
  }

  public static float GetUpLvCostExp(int modExp, int modRare)
  {
    FormulaCalculate.UpLvCostExp.ModAscendExp = (double) modExp;
    FormulaCalculate.UpLvCostExp.Rare = (double) modRare;
    return (float) FormulaCalculate.UpLvCostExp.GetValue();
  }

  public static float GetModCostGold(int exp)
  {
    FormulaCalculate.ModCostGold.UpLvCostExp = (double) exp;
    return (float) FormulaCalculate.ModCostGold.GetValue();
  }

  public static float GetModSellGold(int modLv, int price)
  {
    FormulaCalculate.ItemSellGold.ModLv = (double) modLv;
    FormulaCalculate.ItemSellGold.SellingPrice = (double) price;
    return (float) FormulaCalculate.ItemSellGold.GetValue();
  }

  public static float GetModDestructed(int amount, int modLv)
  {
    FormulaCalculate.ModDestructed.DestructedAmount = (double) amount;
    FormulaCalculate.ModDestructed.ModLv = (double) modLv;
    return (float) FormulaCalculate.ModDestructed.GetValue();
  }

  public static float GetSkillRCost(float baseCost, float attrCost)
  {
    FormulaCalculate.SkillRCost.BaseSkillRCost = (double) baseCost;
    FormulaCalculate.SkillRCost.AttributeRCost = (double) Mathf.Max(attrCost, 0.25f);
    return (float) FormulaCalculate.SkillRCost.GetValue();
  }

  public static float GetEnergyGainAct(float EnergyGain, float EnergyGainFix, float EnergyFix)
  {
    FormulaCalculate.EnergyGainAct.EnergyGain = (double) EnergyGain;
    FormulaCalculate.EnergyGainAct.EnergyGainFix = (double) EnergyGainFix;
    FormulaCalculate.EnergyGainAct.EnergyFix = (double) EnergyFix;
    return (float) FormulaCalculate.EnergyGainAct.GetValue();
  }

  public static int GetBuildVipSpeed(float intialRushCost, float finishPct)
  {
    FormulaCalculate.BuildVipSpeed.IntialRushCost = (double) intialRushCost;
    FormulaCalculate.BuildVipSpeed.FinishPct = (double) finishPct;
    return (int) Mathf.Ceil((float) FormulaCalculate.BuildVipSpeed.GetValue());
  }

  public static float GetRecoil(
    float vertRecoil,
    float vertRecoilFix,
    float horiRecoil,
    float horiRecoilFix)
  {
    FormulaCalculate.Recoil.VertRecoil = (double) vertRecoil;
    FormulaCalculate.Recoil.VertRecoilFix = (double) vertRecoilFix;
    FormulaCalculate.Recoil.HoriRecoil = (double) horiRecoil;
    FormulaCalculate.Recoil.HoriRecoilFix = (double) horiRecoilFix;
    return (float) FormulaCalculate.Recoil.GetValue();
  }

  public static float GetCrosshairRangeShow(float crosshairRange, float realCrossHair)
  {
    FormulaCalculate.CrosshairRangeShow.CrosshairRange = (double) crosshairRange;
    FormulaCalculate.CrosshairRangeShow.RealCrossHair = (double) realCrossHair;
    return (float) FormulaCalculate.CrosshairRangeShow.GetValue();
  }

  public static int GetEnemyRoundLevel(int val, int endlessRd, int initialLevel, out bool isGet)
  {
    isGet = true;
    FormulaCalculate.EndlessRd.EndlessRound = (double) endlessRd;
    endlessRd = (int) FormulaCalculate.EndlessRd.GetValue();
    FormulaCalculate.InitialLevelAdd.EndlessRd = (double) endlessRd;
    double num = FormulaCalculate.InitialLevelAdd.GetValue();
    switch (val)
    {
      case -8:
        FormulaCalculate.EnemyRoundLevel7.EndlessRd = (double) endlessRd;
        FormulaCalculate.EnemyRoundLevel7.InitialLevel = (double) initialLevel;
        FormulaCalculate.EnemyRoundLevel7.InitialLevelAdd = num;
        return (int) FormulaCalculate.EnemyRoundLevel7.GetValue();
      case -7:
        FormulaCalculate.EnemyRoundLevel6.EndlessRd = (double) endlessRd;
        FormulaCalculate.EnemyRoundLevel6.InitialLevel = (double) initialLevel;
        FormulaCalculate.EnemyRoundLevel6.InitialLevelAdd = num;
        return (int) FormulaCalculate.EnemyRoundLevel6.GetValue();
      case -6:
        FormulaCalculate.EnemyRoundLevel5.EndlessRd = (double) endlessRd;
        FormulaCalculate.EnemyRoundLevel5.InitialLevel = (double) initialLevel;
        FormulaCalculate.EnemyRoundLevel5.InitialLevelAdd = num;
        return (int) FormulaCalculate.EnemyRoundLevel5.GetValue();
      case -5:
        FormulaCalculate.EnemyRoundLevel4.EndlessRd = (double) endlessRd;
        FormulaCalculate.EnemyRoundLevel4.InitialLevel = (double) initialLevel;
        FormulaCalculate.EnemyRoundLevel4.InitialLevelAdd = num;
        return (int) FormulaCalculate.EnemyRoundLevel4.GetValue();
      case -4:
        FormulaCalculate.EnemyRoundLevel3.EndlessRd = (double) endlessRd;
        FormulaCalculate.EnemyRoundLevel3.InitialLevel = (double) initialLevel;
        FormulaCalculate.EnemyRoundLevel3.InitialLevelAdd = num;
        return (int) FormulaCalculate.EnemyRoundLevel3.GetValue();
      case -3:
        FormulaCalculate.EnemyRoundLevel2.EndlessRd = (double) endlessRd;
        FormulaCalculate.EnemyRoundLevel2.InitialLevel = (double) initialLevel;
        FormulaCalculate.EnemyRoundLevel2.InitialLevelAdd = num;
        return (int) FormulaCalculate.EnemyRoundLevel2.GetValue();
      case -2:
        FormulaCalculate.EnemyRoundLevel1.EndlessRd = (double) endlessRd;
        FormulaCalculate.EnemyRoundLevel1.InitialLevel = (double) initialLevel;
        FormulaCalculate.EnemyRoundLevel1.InitialLevelAdd = num;
        return (int) FormulaCalculate.EnemyRoundLevel1.GetValue();
      case -1:
        FormulaCalculate.EnemyRoundLevel.EndlessRd = (double) endlessRd;
        FormulaCalculate.EnemyRoundLevel.InitialLevel = (double) initialLevel;
        FormulaCalculate.EnemyRoundLevel.InitialLevelAdd = num;
        return (int) FormulaCalculate.EnemyRoundLevel.GetValue();
      default:
        isGet = false;
        LogManager.LogError($"Dont Find EnemyRoundLevel val={val}");
        return 1;
    }
  }

  public static int GetWellingPoint1(int killPoint, float liveTime)
  {
    FormulaCalculate.WellingPoint1.KillPoint = (double) killPoint;
    FormulaCalculate.WellingPoint1.LiveTime = (double) liveTime;
    return (int) FormulaCalculate.WellingPoint1.GetValue();
  }

  public static int GetWellingPoint2(int killPoint, int wellingRound)
  {
    FormulaCalculate.WellingPoint2.KillPoint = (double) killPoint;
    FormulaCalculate.WellingPoint2.wellinground = (double) wellingRound;
    return (int) FormulaCalculate.WellingPoint2.GetValue();
  }

  public static float GetElementWeaponDmgShow(
    float element0Val,
    float element1Val,
    float element2Val,
    float element3Val,
    float element4Val,
    float element5Val,
    float element6Val,
    float element7Val,
    float element8Val,
    float element9Val,
    float element10Val)
  {
    FormulaCalculate.ElementWeaponDmgShow.WpElement0 = (double) element0Val;
    FormulaCalculate.ElementWeaponDmgShow.WpElement1 = (double) element1Val;
    FormulaCalculate.ElementWeaponDmgShow.WpElement2 = (double) element2Val;
    FormulaCalculate.ElementWeaponDmgShow.WpElement3 = (double) element3Val;
    FormulaCalculate.ElementWeaponDmgShow.WpElement4 = (double) element4Val;
    FormulaCalculate.ElementWeaponDmgShow.WpElement5 = (double) element5Val;
    FormulaCalculate.ElementWeaponDmgShow.WpElement6 = (double) element6Val;
    FormulaCalculate.ElementWeaponDmgShow.WpElement7 = (double) element7Val;
    FormulaCalculate.ElementWeaponDmgShow.WpElement8 = (double) element8Val;
    FormulaCalculate.ElementWeaponDmgShow.WpElement9 = (double) element9Val;
    FormulaCalculate.ElementWeaponDmgShow.WpElement10 = (double) element10Val;
    return (float) FormulaCalculate.ElementWeaponDmgShow.GetValue();
  }

  public static float GetRogueShopPrice(float discount, float basePrice, int wave)
  {
    FormulaCalculate.RougueShopPrice.Discount = (double) discount;
    FormulaCalculate.RougueShopPrice.BasePrice = (double) basePrice;
    FormulaCalculate.RougueShopPrice.Wave = (double) wave;
    return (float) FormulaCalculate.RougueShopPrice.GetValue();
  }

  public static float GetModPoint(int basePoint, int modLevel)
  {
    FormulaCalculate.ModPoint.BasePoint = (double) basePoint;
    FormulaCalculate.ModPoint.ModLevel = (double) modLevel;
    return (float) FormulaCalculate.ModPoint.GetValue();
  }

  public static float GetTimeAddFormula(float attrVal, float val1, float val2)
  {
    FormulaCalculate.TimeAddFormula.Attribute = (double) attrVal;
    FormulaCalculate.TimeAddFormula.Val1 = (double) val1;
    FormulaCalculate.TimeAddFormula.Val2 = (double) val2;
    return (float) FormulaCalculate.TimeAddFormula.GetValue();
  }

  public static float GetChargeWeaponElementFlagDmg(float[] elementValues)
  {
    if (elementValues.Length >= 11)
    {
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE0 = (double) elementValues[0];
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE1 = (double) elementValues[1];
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE2 = (double) elementValues[2];
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE3 = (double) elementValues[3];
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE4 = (double) elementValues[4];
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE5 = (double) elementValues[5];
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE6 = (double) elementValues[6];
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE7 = (double) elementValues[7];
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE8 = (double) elementValues[8];
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE9 = (double) elementValues[9];
      FormulaCalculate.ChargeWeaponElementFlagDmg.ChargeWpE10 = (double) elementValues[10];
      return (float) FormulaCalculate.ChargeWeaponElementFlagDmg.GetValue();
    }
    LogManager.LogError("GetChargeWeaponElementFlagDmg Expected exactly 11 element values");
    return 0.0f;
  }

  public static float GetServantAtk(float baseAtk, float servantLv)
  {
    FormulaCalculate.ServantAtk.BaseAtk = (double) baseAtk;
    FormulaCalculate.ServantAtk.ServantLv = (double) servantLv;
    return (float) FormulaCalculate.ServantAtk.GetValue();
  }

  public static float GetServantHp(float baseHp, float servantLv)
  {
    FormulaCalculate.ServantHp.BaseHp = (double) baseHp;
    FormulaCalculate.ServantHp.ServantLv = (double) servantLv;
    return (float) FormulaCalculate.ServantHp.GetValue();
  }

  public static float GetServantDef(float baseDef, float servantLv)
  {
    FormulaCalculate.ServantDef.BaseDef = (double) baseDef;
    FormulaCalculate.ServantDef.ServantLv = (double) servantLv;
    return (float) FormulaCalculate.ServantDef.GetValue();
  }

  public static int GetActivityRewardsFormula(
    int baseVal,
    int growthVal,
    int playerLevel,
    int stageIndex)
  {
    FormulaCalculate.ActivityRewardsFormula.MRRank = (double) playerLevel;
    FormulaCalculate.ActivityRewardsFormula.RewardsBaseValue = (double) baseVal;
    FormulaCalculate.ActivityRewardsFormula.RewardStageIndex = (double) stageIndex;
    FormulaCalculate.ActivityRewardsFormula.RewardsGrowthValue = (double) growthVal;
    return Mathf.FloorToInt((float) FormulaCalculate.ActivityRewardsFormula.GetValue());
  }

  public static float GetInteractionHealth(float baseHp, float healthFix, int endlessRound)
  {
    FormulaCalculate.InteractionHealth.BaseHp = (double) baseHp;
    FormulaCalculate.InteractionHealth.InteractionHealthFix = (double) healthFix;
    FormulaCalculate.InteractionHealth.EndlessRound = (double) endlessRound;
    return (float) FormulaCalculate.InteractionHealth.GetValue();
  }

  public static float GetInteractionAttack(float baseDmg, float attackFix, int endlessRound)
  {
    FormulaCalculate.InteractionAttack.BaseDmg = (double) baseDmg;
    FormulaCalculate.InteractionAttack.InteractionAttackFix = (double) attackFix;
    FormulaCalculate.InteractionAttack.EndlessRound = (double) endlessRound;
    return (float) FormulaCalculate.InteractionAttack.GetValue();
  }

  public static int GetStalkerEnemyLevel(int spawner, int baseLv)
  {
    FormulaCalculate.StalkerEnemyLevel.Spawn = (double) spawner;
    FormulaCalculate.StalkerEnemyLevel.BaseLevel = (double) baseLv;
    return (int) FormulaCalculate.StalkerEnemyLevel.GetValue();
  }

  public static int GetHADmgFixShow(float hADmgFix, float realWeaponDmg)
  {
    FormulaCalculate.HADmgFixShow.HADmgFix = (double) hADmgFix;
    FormulaCalculate.HADmgFixShow.RealWeaponDmg = (double) realWeaponDmg;
    return (int) FormulaCalculate.HADmgFixShow.GetValue();
  }

  public static int GetSlamDmgFixShow(float heavySlamDmgFixShow, float realWeaponDmg)
  {
    FormulaCalculate.SlamDmgFixShow.SlamDmgFix = (double) heavySlamDmgFixShow;
    FormulaCalculate.SlamDmgFixShow.RealWeaponDmg = (double) realWeaponDmg;
    return (int) FormulaCalculate.SlamDmgFixShow.GetValue();
  }

  public static int GetHeavySlamDmgFixShow(float heavySlamDmgFixShow, float realWeaponDmg)
  {
    FormulaCalculate.HeavySlamDmgFixShow.HeavySlamDmgFix = (double) heavySlamDmgFixShow;
    FormulaCalculate.HeavySlamDmgFixShow.RealWeaponDmg = (double) realWeaponDmg;
    return (int) FormulaCalculate.HeavySlamDmgFixShow.GetValue();
  }

  public static int GetSwordWaveDmgFixShow(float swordWaveDmgFixS, float realWeaponDmg)
  {
    FormulaCalculate.SwordWaveDmgFixShow.RealWeaponDmg = (double) realWeaponDmg;
    FormulaCalculate.SwordWaveDmgFixShow.SwordWaveDmgFixS = (double) swordWaveDmgFixS;
    return (int) FormulaCalculate.SwordWaveDmgFixShow.GetValue();
  }

  public static float GetFinalBattleSupStartTime(float battleSupStartTime, float startTimeLevelFix)
  {
    FormulaCalculate.FinalBattleSupStartTime.BattleSupStartTime = (double) battleSupStartTime;
    FormulaCalculate.FinalBattleSupStartTime.StartTimeLevelFix = (double) startTimeLevelFix;
    return (float) FormulaCalculate.FinalBattleSupStartTime.GetValue();
  }
}
