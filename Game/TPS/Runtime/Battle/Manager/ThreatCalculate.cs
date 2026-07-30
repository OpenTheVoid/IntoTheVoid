// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.Manager.ThreatCalculate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using TPS.Spawner;
using TPSData;
using UnityEngine;



#nullable disable
namespace TPS.RunTime.Battle.Manager;

public class ThreatCalculate
{
  private static HatredBeHitData teamHitData;
  private static Dictionary<BeUnit, HatredBeHitData> beHitDict;
  private static Dictionary<BeUnit, ViewAngleData> viewAngleRecordDict;
  private static RaycastHit[] raycastHit = new RaycastHit[1];
  private Dictionary<IThreatFilterSpawner, List<BeUnit>> spawnerThreatFilterDic;
  private const float SpawnerMaxDistance = 100f;
  private readonly Dictionary<ThreatType, ThreatCalculate.ICalculateType> threatTypeCalDic = new Dictionary<ThreatType, ThreatCalculate.ICalculateType>()
  {
    {
      ThreatType.Allied1,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.AlliedCalculate()
    },
    {
      ThreatType.Allied2,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.Allied2Calculate()
    },
    {
      ThreatType.Allied4,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.Allied4Calculate()
    },
    {
      ThreatType.Enemy1,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.EnemyCalculate()
    },
    {
      ThreatType.CharacterBuild1,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.CharacterBuild1Calculate()
    },
    {
      ThreatType.CharacterBuild2,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.CharacterBuild2Calculate()
    },
    {
      ThreatType.Confusion1,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.Confusion1Calculate()
    },
    {
      ThreatType.TowerDefNormal,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.TowerDefNormal()
    },
    {
      ThreatType.TowerDefIce,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.TowerDefIce()
    },
    {
      ThreatType.TowerDefPoison,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.TowerDefPoison()
    },
    {
      ThreatType.AimBuff13149367,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.AimBuff13149367()
    },
    {
      ThreatType.AimBuff13149389,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.AimBuff13149389()
    },
    {
      ThreatType.AimBuff13149390,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.AimBuff13149390()
    },
    {
      ThreatType.Global1,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.Global1()
    },
    {
      ThreatType.Taunted1,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.Taunted1()
    },
    {
      ThreatType.Erosion1,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.Erosion1()
    },
    {
      ThreatType.AimAlliedBuild1,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.AimAlliedBuild1()
    },
    {
      ThreatType.ZCTestThreat,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.ZCTestThreat()
    },
    {
      ThreatType.AfkTower,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.AfkTower()
    },
    {
      ThreatType.Pet1,
      (ThreatCalculate.ICalculateType) new ThreatCalculate.Pet1()
    }
  };

  public void OnEnter()
  {
    ThreatCalculate.teamHitData = ReferencePool.Acquire<HatredBeHitData>();
    ThreatCalculate.beHitDict = new Dictionary<BeUnit, HatredBeHitData>(23);
    ThreatCalculate.viewAngleRecordDict = new Dictionary<BeUnit, ViewAngleData>(7);
    this.spawnerThreatFilterDic = new Dictionary<IThreatFilterSpawner, List<BeUnit>>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>("OnHitAfter", new Action<DamageProcessInfo>(this.BeDmgEvent));
  }

  public void OnExit()
  {
    ThreatCalculate.teamHitData.OnDispose();
    foreach (KeyValuePair<BeUnit, HatredBeHitData> keyValuePair in ThreatCalculate.beHitDict)
      keyValuePair.Value?.OnDispose();
    ThreatCalculate.beHitDict?.Clear();
    if (ThreatCalculate.viewAngleRecordDict != null)
    {
      foreach (KeyValuePair<BeUnit, ViewAngleData> keyValuePair in ThreatCalculate.viewAngleRecordDict)
        ReferencePool.Release((IReference) keyValuePair.Value);
    }
    ThreatCalculate.viewAngleRecordDict?.Clear();
    if (this.spawnerThreatFilterDic != null)
    {
      foreach (KeyValuePair<IThreatFilterSpawner, List<BeUnit>> keyValuePair in this.spawnerThreatFilterDic)
        keyValuePair.Value?.Clear();
      this.spawnerThreatFilterDic.Clear();
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>("OnHitAfter", new Action<DamageProcessInfo>(this.BeDmgEvent));
  }

  public bool CalculateThreatFactory(BeUnit selfUnit, BeUnit targetUnit, out float num)
  {
    num = 0.0f;
    ThreatCalculate.ICalculateType calculateType;
    if (!this.IfShouldBeThreated(selfUnit, targetUnit) || !this.threatTypeCalDic.TryGetValue(selfUnit.threatType, out calculateType))
      return false;
    num = calculateType.CalculateThreatNum(targetUnit, selfUnit);
    return true;
  }

  public bool IfShouldBeThreated(BeUnit selfUnit, BeUnit targetUnit)
  {
    return selfUnit != null && !selfUnit.Invalid() && targetUnit != null && !targetUnit.Invalid() && selfUnit != targetUnit && Singleton<ThreatManager>.instance.CanBeThreatTarget(targetUnit) && BeUnitCampUtility.IsEnemy(selfUnit.BeUnitCamp, targetUnit.BeUnitCamp) && this.DistanceIsEnough(selfUnit, targetUnit) && this.CheckSpawnerThreatCondition(selfUnit, targetUnit) && this.CheckResurgenceCondition(selfUnit, targetUnit) && this.CheckBuff13182027Condition(selfUnit, targetUnit);
  }

  private bool DistanceIsEnough(BeUnit selfUnit, BeUnit targetUnit)
  {
    float num1 = (double) selfUnit.Attr.GetValue(278) <= 0.0 ? selfUnit.Attr.GetValue(99) : selfUnit.Attr.GetValue(278);
    if ((double) num1 <= 0.0)
      return true;
    float num2 = Vector3.Distance(targetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position);
    return (!(targetUnit is InteractiveUnit interactiveUnit) || (double) interactiveUnit.GetAttrValue(AttributeType.BeThreatedRange, AttributeStateType.Final, false) >= (double) num2) && (double) num2 <= (double) num1;
  }

  private bool CheckSpawnerThreatCondition(BeUnit selfUnit, BeUnit targetUnit)
  {
    if (!(selfUnit is ISpawnableTarget spawnableTarget) || !(spawnableTarget.SpawnerObjCounter is IThreatFilterSpawner spawnerObjCounter))
      return true;
    List<BeUnit> beUnitList1;
    if (this.spawnerThreatFilterDic.TryGetValue(spawnerObjCounter, out beUnitList1))
    {
      if (beUnitList1.Contains(targetUnit))
        return true;
    }
    else
    {
      List<BeUnit> beUnitList2 = new List<BeUnit>();
      this.spawnerThreatFilterDic[spawnerObjCounter] = beUnitList2;
    }
    if ((double) (selfUnit.beObject.transform.position - targetUnit.beObject.transform.position).sqrMagnitude <= 100.0)
    {
      this.spawnerThreatFilterDic[spawnerObjCounter].Add(targetUnit);
      return true;
    }
    if ((double) ThreatCalculate.GetTimerDmgNum(selfUnit, targetUnit) > 0.0)
    {
      this.spawnerThreatFilterDic[spawnerObjCounter].Add(targetUnit);
      return true;
    }
    if (!spawnerObjCounter.IsPositionInBox(targetUnit.beObject.transform.position))
      return false;
    this.spawnerThreatFilterDic[spawnerObjCounter].Add(targetUnit);
    return true;
  }

  private bool CheckResurgenceCondition(BeUnit selfUnit, BeUnit targetUnit)
  {
    if (targetUnit is AlliedUnit)
    {
      Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) targetUnit);
      if (buffs != null && buffs.ContainsKey(13140420))
        return false;
    }
    return true;
  }

  private bool CheckBuff13182027Condition(BeUnit selfUnit, BeUnit targetUnit)
  {
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) targetUnit);
    return buffs == null || !buffs.ContainsKey(13182027);
  }

  public void OnEnemyDeadEvent(EnemyUnit selfUnit, BeUnit attacker)
  {
    if (selfUnit == null || !(selfUnit.SpawnerObjCounter is IThreatFilterSpawner spawnerObjCounter))
      return;
    List<BeUnit> beUnitList;
    if (this.spawnerThreatFilterDic.TryGetValue(spawnerObjCounter, out beUnitList))
    {
      if (beUnitList.Contains(attacker))
        return;
      beUnitList.Add(attacker);
    }
    else
      this.spawnerThreatFilterDic[spawnerObjCounter] = new List<BeUnit>()
      {
        attacker
      };
  }

  private static float GetTimerDmgNum(BeUnit selfUnit, BeUnit targetUnit, float bTimer = 0.0f)
  {
    bTimer = (double) bTimer <= 0.0 ? 5f : bTimer;
    if (selfUnit is CharacterUnit)
      return ThreatCalculate.teamHitData.GetTgNum(targetUnit, bTimer);
    HatredBeHitData hatredBeHitData;
    return ThreatCalculate.beHitDict.TryGetValue(selfUnit, out hatredBeHitData) ? hatredBeHitData.GetTgNum(targetUnit, bTimer) : 0.0f;
  }

  private static float GetViewWithCrossAngleParam(BeUnit targetUnit, BeUnit selfUnit, int calType)
  {
    float angle;
    if (!ThreatCalculate.GetCrossAngleWithTarget(targetUnit, selfUnit, out angle))
    {
      ThreatCalculate.RmvInvalidUnitFromViewAngleDict();
      return 0.0f;
    }
    ViewAngleData viewAngleData;
    if (!ThreatCalculate.viewAngleRecordDict.TryGetValue(targetUnit, out viewAngleData))
    {
      viewAngleData = ReferencePool.Acquire<ViewAngleData>();
      ThreatCalculate.viewAngleRecordDict[targetUnit] = viewAngleData;
      ThreatCalculate.RmvInvalidUnitFromViewAngleDict();
    }
    float maxAngleNum = viewAngleData.GetMaxAngleNum();
    float targetParam = ThreatCalculate.ViewAngleToTargetParam(Mathf.Abs(angle), calType);
    bool clearAllCache = (double) targetParam > (double) maxAngleNum;
    viewAngleData.AddViewData(targetParam, Time.time, clearAllCache);
    return (double) targetParam < (double) maxAngleNum ? maxAngleNum : targetParam;
  }

  private static void RmvInvalidUnitFromViewAngleDict()
  {
    if (ThreatCalculate.viewAngleRecordDict == null)
      return;
    List<BeUnit> list = IPool<BeUnit>.Get();
    foreach (KeyValuePair<BeUnit, ViewAngleData> keyValuePair in ThreatCalculate.viewAngleRecordDict)
    {
      if (keyValuePair.Key == null || keyValuePair.Key.Invalid())
        list.Add(keyValuePair.Key);
    }
    for (int index = 0; index < list.Count; ++index)
    {
      BeUnit key = list[index];
      ViewAngleData viewAngleData = ThreatCalculate.viewAngleRecordDict[key];
      ThreatCalculate.viewAngleRecordDict.Remove(key);
      if (viewAngleData != null)
        ReferencePool.Release((IReference) viewAngleData);
    }
    IPool<BeUnit>.Release(list);
  }

  private static bool GetCrossAngleWithTarget(BeUnit targetUnit, BeUnit selfUnit, out float angle)
  {
    angle = 0.0f;
    if (targetUnit == null || targetUnit.Invalid() || selfUnit == null || selfUnit.Invalid())
      return false;
    ILookSource lookSource = (ILookSource) null;
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      switch (selfUnit)
      {
        case CharacterUnit characterUnit:
          lookSource = characterUnit.beObject.CharacterLocomotion.LookSource;
          break;
        case AlliedUnit _:
          if (selfUnit.OriginalCreator is CharacterUnit originalCreator && (UnityEngine.Object) originalCreator.beObject != (UnityEngine.Object) null)
          {
            lookSource = originalCreator.beObject.CharacterLocomotion.LookSource;
            break;
          }
          break;
        default:
          lookSource = Singleton<CameraManager>.instance.LookSource;
          break;
      }
    }
    else
      lookSource = Singleton<CameraManager>.instance.LookSource;
    if (lookSource == null || !(bool) (UnityEngine.Object) lookSource.Transform || Singleton<CharacterManager>.instance.Character.Invalid())
      return false;
    Vector3 from = lookSource.LookDirection(true);
    Vector3 to = targetUnit.beObject.CachedTransform.position - lookSource.Transform.position;
    angle = Vector3.Angle(from, to);
    return true;
  }

  private static float ViewAngleToTargetParam(float angel, int calculateType)
  {
    float targetParam = calculateType == 1 ? 1f : 30f;
    float num1 = calculateType == 1 ? 0.4f : 15f;
    float num2 = calculateType == 1 ? 0.15f : 1f;
    if ((double) angel < 25.0)
      return targetParam;
    return (double) angel >= 75.0 ? num2 : num1;
  }

  private void BeDmgEvent(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo == null)
      return;
    BeUnit attacker = damageProcessInfo.Attacker;
    BeUnit receiver = damageProcessInfo.Receiver;
    float damage = damageProcessInfo.damage;
    if (attacker == null || attacker.Invalid())
      this.RmvInvalidFormBeHitCache();
    else if (receiver == null || receiver.Invalid())
      this.RmvInvalidFormBeHitCache();
    else if (receiver is CharacterUnit)
    {
      ThreatCalculate.teamHitData.AddDmgData(attacker, damage);
    }
    else
    {
      HatredBeHitData hatredBeHitData;
      if (!ThreatCalculate.beHitDict.TryGetValue(receiver, out hatredBeHitData))
      {
        hatredBeHitData = ReferencePool.Acquire<HatredBeHitData>();
        ThreatCalculate.beHitDict[receiver] = hatredBeHitData;
      }
      hatredBeHitData.AddDmgData(attacker, damage);
      this.RmvInvalidFormBeHitCache();
    }
  }

  private void RmvInvalidFormBeHitCache()
  {
    if (ThreatCalculate.beHitDict == null)
      return;
    List<BeUnit> list = IPool<BeUnit>.Get();
    foreach (KeyValuePair<BeUnit, HatredBeHitData> keyValuePair in ThreatCalculate.beHitDict)
    {
      if (keyValuePair.Key == null || keyValuePair.Key.Invalid())
        list.Add(keyValuePair.Key);
    }
    for (int index = 0; index < list.Count; ++index)
    {
      BeUnit key = list[index];
      HatredBeHitData hatredBeHitData = ThreatCalculate.beHitDict[key];
      ThreatCalculate.beHitDict.Remove(key);
      hatredBeHitData?.OnDispose();
    }
    IPool<BeUnit>.Release(list);
  }

  private interface ICalculateType
  {
    float CalculateThreatNum(BeUnit threatTargetNum, BeUnit selfNum);
  }

  private class EnemyCalculate : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      float num1 = 0.0f;
      if (threatTargetUnit is CharacterUnit characterUnit && characterUnit.beObject.CharacterLocomotion.Moving)
        num1 = 0.1f;
      float num2 = Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position);
      float timerDmgNum = ThreatCalculate.GetTimerDmgNum(selfUnit, threatTargetUnit);
      float num3 = Singleton<ThreatManager>.instance.GetUnitBaseHatred(selfUnit);
      if ((double) num3 > 0.0)
        num3 = 1f;
      float unitBaseHatred = Singleton<ThreatManager>.instance.GetUnitBaseHatred(threatTargetUnit);
      return (float) ((double) num3 + (double) unitBaseHatred + (double) num1 + (double) timerDmgNum + 10.0 / (double) num2);
    }
  }

  private class CharacterBuild1Calculate : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      return Mathf.Max(200f - Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position), 0.0f);
    }
  }

  private class CharacterBuild2Calculate : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      float num = Mathf.Max(100f - Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position), 0.0f);
      float timerDmgNum1 = ThreatCalculate.GetTimerDmgNum(selfUnit, threatTargetUnit);
      float timerDmgNum2 = ThreatCalculate.GetTimerDmgNum((BeUnit) Singleton<CharacterManager>.instance.Character, threatTargetUnit);
      return (float) ((double) Singleton<ThreatManager>.instance.GetUnitBaseHatred(selfUnit) + (double) Singleton<ThreatManager>.instance.GetUnitBaseHatred(threatTargetUnit) + (double) num + (double) timerDmgNum1 * 0.5) + timerDmgNum2;
    }
  }

  private class AlliedCalculate : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      float num1 = Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position);
      float num2 = 0.0f;
      double timerDmgNum = (double) ThreatCalculate.GetTimerDmgNum(selfUnit, threatTargetUnit);
      if (!(selfUnit is TeamUnit))
        num2 = ThreatCalculate.GetTimerDmgNum((BeUnit) Singleton<CharacterManager>.instance.Character, threatTargetUnit);
      double num3 = (double) num2 * 0.5;
      float threatNum = (float) ((timerDmgNum + num3) * (1.0 + 10.0 / ((double) num1 + 1.0)));
      if (threatTargetUnit is EnemyUnit && (double) threatNum <= 0.0)
        threatNum += 2f;
      return threatNum;
    }
  }

  private class Allied2Calculate : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      float num = Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position);
      float timerDmgNum1 = ThreatCalculate.GetTimerDmgNum(selfUnit, threatTargetUnit);
      float timerDmgNum2 = ThreatCalculate.GetTimerDmgNum((BeUnit) Singleton<CharacterManager>.instance.Character, threatTargetUnit);
      float unitBaseHatred1 = Singleton<ThreatManager>.instance.GetUnitBaseHatred(selfUnit);
      float unitBaseHatred2 = Singleton<ThreatManager>.instance.GetUnitBaseHatred(threatTargetUnit);
      float withCrossAngleParam = ThreatCalculate.GetViewWithCrossAngleParam(threatTargetUnit, selfUnit, 1);
      return (float) (20.0 * (1.0 + (double) unitBaseHatred1 + (double) unitBaseHatred2 + ((double) timerDmgNum1 * 1.0 + (double) timerDmgNum2)) * (double) withCrossAngleParam / ((double) num + 20.0));
    }
  }

  private class Allied3Calculate : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      double unitBaseHatred1 = (double) Singleton<ThreatManager>.instance.GetUnitBaseHatred(selfUnit);
      float unitBaseHatred2 = Singleton<ThreatManager>.instance.GetUnitBaseHatred(threatTargetUnit);
      float disNumber = this.GetDisNumber(Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position));
      float withCrossAngleParam = ThreatCalculate.GetViewWithCrossAngleParam(threatTargetUnit, selfUnit, 2);
      double num = (double) unitBaseHatred2;
      return (float) (unitBaseHatred1 + num) + disNumber + withCrossAngleParam;
    }

    private float GetDisNumber(float dis)
    {
      return (double) dis <= 30.0 ? 20f : ((double) dis <= 50.0 ? 8f : 2f);
    }
  }

  private class Allied4Calculate : ThreatCalculate.ICalculateType
  {
    private static LayerMask CheckLayer = (LayerMask) (1 << LayerManager.MovingPlatform | 1 << LayerManager.Wall);

    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      float angle;
      if (!ThreatCalculate.GetCrossAngleWithTarget(threatTargetUnit, selfUnit, out angle))
        return 0.0f;
      int num1 = (double) angle <= 5.0 ? 100 : 1;
      Vector3 pointPos = selfUnit.beObject.GetPointPos(TPSData.PointType.chest);
      Vector3 vector3 = threatTargetUnit.beObject.GetPointPos(TPSData.PointType.chest) - pointPos;
      int num2 = Physics.RaycastNonAlloc(pointPos, vector3.normalized, ThreatCalculate.raycastHit, vector3.magnitude, (int) ThreatCalculate.Allied4Calculate.CheckLayer) > 0 ? 0 : 1;
      return (100f - Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, Singleton<CharacterManager>.instance.CharacterObj.CachedTransform.position)) * (float) num1 * (float) num2;
    }
  }

  private class Confusion1Calculate : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      return Mathf.Max(60f - Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position), 1f);
    }
  }

  private class TowerDefNormal : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      return (float) (150.0 - (double) Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position) * 0.10000000149011612);
    }
  }

  private class TowerDefIce : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      return (float) (150.0 - (double) Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position) * 0.10000000149011612) * ((double) ThreatCalculate.GetTimerDmgNum(threatTargetUnit, selfUnit) > 1.0 / 1000.0 ? 0.1f : 1f);
    }
  }

  private class TowerDefPoison : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      return (float) (150.0 - (double) Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position) * 0.10000000149011612) * ((double) ThreatCalculate.GetTimerDmgNum(threatTargetUnit, selfUnit, 1f) > 1.0 / 1000.0 ? 0.1f : 1f);
    }
  }

  private class AimBuff13149367 : ThreatCalculate.ICalculateType
  {
    private static readonly int CheckBuffID = 13149367;

    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) threatTargetUnit);
      return buffs != null && buffs.ContainsKey(ThreatCalculate.AimBuff13149367.CheckBuffID) ? 100f : 0.0f;
    }
  }

  private class AimBuff13149389 : ThreatCalculate.ICalculateType
  {
    private static readonly int CheckBuffID = 13149389;

    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) threatTargetUnit);
      return buffs != null && buffs.ContainsKey(ThreatCalculate.AimBuff13149389.CheckBuffID) ? 100f : 0.0f;
    }
  }

  private class AimBuff13149390 : ThreatCalculate.ICalculateType
  {
    private static readonly int CheckBuffID = 13149390;

    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) threatTargetUnit);
      return buffs != null && buffs.ContainsKey(ThreatCalculate.AimBuff13149390.CheckBuffID) ? 100f : 0.0f;
    }
  }

  private class Global1 : ThreatCalculate.ICalculateType
  {
    private static int CheckBuffID = 13149380;

    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) threatTargetUnit);
      if (buffs != null && buffs.ContainsKey(ThreatCalculate.Global1.CheckBuffID))
        return 0.0f;
      int num1 = (double) Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position) >= 60.0 ? 0 : 5;
      float timerDmgNum = ThreatCalculate.GetTimerDmgNum(selfUnit, threatTargetUnit);
      int num2 = (double) timerDmgNum > 0.0 ? 5 : 0;
      return (float) num1 + timerDmgNum + (float) num2;
    }
  }

  private class Taunted1 : ThreatCalculate.ICalculateType
  {
    private static int CheckBuffID = 13149380;

    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      float num1 = Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position);
      float num2 = 0.0f;
      if (threatTargetUnit is AlliedUnit alliedUnit)
      {
        AlliedLevelSht alliedLevelSht = alliedUnit.AlliedLevelSht;
        num2 = alliedLevelSht != null ? alliedLevelSht.TauntedLevel : 0.0f;
      }
      return num2 + 50f - num1;
    }
  }

  private class Erosion1 : ThreatCalculate.ICalculateType
  {
    private static int CheckBuffID = 13182010;

    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) threatTargetUnit);
      return buffs != null && buffs.ContainsKey(ThreatCalculate.Erosion1.CheckBuffID) ? 0.0f : Mathf.Max(200f - Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position), 0.0f);
    }
  }

  private class AimAlliedBuild1 : ThreatCalculate.ICalculateType
  {
    private static int CheckBuffID = 13182009;

    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) threatTargetUnit);
      float num = 0.0f;
      if (buffs != null && buffs.ContainsKey(ThreatCalculate.AimAlliedBuild1.CheckBuffID))
        num += 100f;
      return Mathf.Max(200f - Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position), 0.0f) + num;
    }
  }

  private class ZCTestThreat : ThreatCalculate.ICalculateType
  {
    private static int CheckBuffID = 13182010;

    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) threatTargetUnit);
      return buffs != null && buffs.ContainsKey(ThreatCalculate.ZCTestThreat.CheckBuffID) ? 0.0f : 100f / Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position);
    }
  }

  private class AfkTower : ThreatCalculate.ICalculateType
  {
    private static int CheckBuffID1 = 13182023;
    private static int CheckBuffID2 = 13182024;
    private static int CheckBuffID3 = 13182025;
    private static int CheckBuffID4 = 13182026;

    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) selfUnit);
      Vector3 position = threatTargetUnit.beObject.CachedTransform.position;
      float num1 = 0.0f;
      if (buffs != null && buffs.ContainsKey(ThreatCalculate.AfkTower.CheckBuffID1) && (double) position.z <= -40.0 && (double) position.x >= 30.0 && (double) position.x <= 90.0)
        num1 = 1f;
      if (buffs != null && buffs.ContainsKey(ThreatCalculate.AfkTower.CheckBuffID2) && (double) position.x <= 30.0 && (double) position.z >= -40.0 && (double) position.z <= 40.0)
        num1 = 1f;
      if (buffs != null && buffs.ContainsKey(ThreatCalculate.AfkTower.CheckBuffID3) && (double) position.z >= 40.0 && (double) position.x >= 30.0 && (double) position.z <= 90.0)
        num1 = 1f;
      float num2 = Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position);
      return num1 * 200f / num2;
    }
  }

  private class Pet1 : ThreatCalculate.ICalculateType
  {
    public float CalculateThreatNum(BeUnit threatTargetUnit, BeUnit selfUnit)
    {
      float timerDmgNum = ThreatCalculate.GetTimerDmgNum(selfUnit, threatTargetUnit);
      float num1 = 0.0f;
      if (selfUnit is AlliedUnit)
        num1 = ThreatCalculate.GetTimerDmgNum(threatTargetUnit, (BeUnit) Singleton<CharacterManager>.instance.Character);
      float num2 = 0.0f;
      if (!(selfUnit is TeamUnit))
        num2 = ThreatCalculate.GetTimerDmgNum((BeUnit) Singleton<CharacterManager>.instance.Character, threatTargetUnit);
      float num3 = Vector3.Distance(threatTargetUnit.beObject.CachedTransform.position, selfUnit.beObject.CachedTransform.position);
      float withCrossAngleParam = ThreatCalculate.GetViewWithCrossAngleParam(threatTargetUnit, selfUnit, 1);
      float threatNum = (float) ((1000.0 + (double) num1 + (double) timerDmgNum + (double) num2 * 0.5) * (1.0 + 10.0 / ((double) num3 + 1.0))) * withCrossAngleParam;
      if (threatTargetUnit is EnemyUnit && (double) threatNum <= 0.0)
        threatNum += 2f;
      return threatNum;
    }
  }
}
