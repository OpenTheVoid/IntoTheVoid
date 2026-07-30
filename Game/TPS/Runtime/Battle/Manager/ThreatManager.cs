// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.Manager.ThreatManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework.Event;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityGameFramework.Runtime;



#nullable disable
namespace TPS.RunTime.Battle.Manager;

public class ThreatManager : BattleSingletonBase<ThreatManager>
{
  public Dictionary<HatredFilterType, HatredFilterBase> hatredFilterTypeDic;
  public const float BTimer = 5f;
  public const float PerNum = 1.1f;
  public const float ThreatCoe = 1f;
  public Dictionary<BeUnitCamp, List<BeUnit>> campUnitsDict;
  public Dictionary<BeUnit, float> unitThreatBaseDict;
  public Dictionary<BeUnit, int> unitThreatSwitchBaseDict;
  private Dictionary<BeUnit, BeUnit> unitThreatRecordDict;
  private ThreatCalculate threatCalculate;

  public override void OnEnter()
  {
    this.unitThreatRecordDict = new Dictionary<BeUnit, BeUnit>(23);
    this.campUnitsDict = new Dictionary<BeUnitCamp, List<BeUnit>>(3);
    this.unitThreatBaseDict = new Dictionary<BeUnit, float>(5);
    this.unitThreatSwitchBaseDict = new Dictionary<BeUnit, int>(5);
    if (!GameEntry.Event.Check(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.ShowEntitySuccess)))
      GameEntry.Event.Subscribe(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.ShowEntitySuccess));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>("RegisterUnitToHatredMgr", new Action<BeUnit>(this.RegisterUnit));
    Opsive.Shared.Events.EventHandler.RegisterEvent<EnemyUnit>("EnemyDead", new Action<EnemyUnit>(this.OnEmyDeadEvent));
    this.threatCalculate = new ThreatCalculate();
    this.threatCalculate.OnEnter();
    this.hatredFilterTypeDic = IDictionaryPool<HatredFilterType, HatredFilterBase>.Get();
    HatredFilterNotRepeat hatredFilterNotRepeat = new HatredFilterNotRepeat();
    hatredFilterNotRepeat.Init();
    this.hatredFilterTypeDic.Add(HatredFilterType.NotRepeat, (HatredFilterBase) hatredFilterNotRepeat);
    base.OnEnter();
  }

  protected override void OnExit()
  {
    base.OnExit();
    if (GameEntry.Event.Check(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.ShowEntitySuccess)))
      GameEntry.Event.Unsubscribe(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.ShowEntitySuccess));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>("RegisterUnitToHatredMgr", new Action<BeUnit>(this.RegisterUnit));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EnemyUnit>("EnemyDead", new Action<EnemyUnit>(this.OnEmyDeadEvent));
    this.campUnitsDict?.Clear();
    this.unitThreatBaseDict?.Clear();
    this.unitThreatSwitchBaseDict?.Clear();
    this.threatCalculate?.OnExit();
    this.unitThreatRecordDict?.Clear();
    if (this.hatredFilterTypeDic == null)
      return;
    foreach (KeyValuePair<HatredFilterType, HatredFilterBase> keyValuePair in this.hatredFilterTypeDic)
      keyValuePair.Value.UnInit();
    this.hatredFilterTypeDic.Clear();
  }

  public BeUnit GetHatredUnit(BeUnit beUnit, out float hatredNum, HatredFilterType hatredFilter = HatredFilterType.Null)
  {
    hatredNum = 0.0f;
    if (!(beUnit is BeAIUnit aiUnit))
      return (BeUnit) null;
    BeUnit beUnit1 = this.GetAIUnitCampHatred(aiUnit, ref hatredNum, hatredFilter);
    if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting() && beUnit1 is CharacterUnit)
      beUnit1 = (BeUnit) Singleton<CharacterManager>.instance.Character;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting() && beUnit is EnemyUnit)
    {
      if (RoomManagerDemo.IsAiOnThisMachine(beUnit))
      {
        aiUnit.aiData?.aiConfig?.SetAttackTarget(beUnit1);
      }
      else
      {
        AIConfigData aiConfig = aiUnit.aiData?.aiConfig;
        if (aiConfig != null)
          beUnit1 = aiConfig.GetAttackTarget();
      }
    }
    HatredFilterBase hatredFilterBase;
    if (this.hatredFilterTypeDic != null && this.hatredFilterTypeDic.TryGetValue(hatredFilter, out hatredFilterBase) && hatredFilterBase is HatredFilterNotRepeat hatredFilterNotRepeat)
      hatredFilterNotRepeat.Add(beUnit1);
    return beUnit1;
  }

  public IEnumerable<(BeObject, float)> GetHatredCampUnits(BeAIUnit beAIUnit)
  {
    if (beAIUnit != null)
    {
      foreach (BeUnit enemyCampUnit in this.GetEnemyCampUnits(beAIUnit.BeUnitCamp))
      {
        float num;
        if (this.threatCalculate.CalculateThreatFactory((BeUnit) beAIUnit, enemyCampUnit, out num))
          yield return (enemyCampUnit.beObject, num);
      }
    }
  }

  public float GetUnitBaseHatred(BeUnit beUnit)
  {
    if (beUnit == null || beUnit.Invalid())
      return 0.0f;
    float unitBaseHatred;
    if (this.unitThreatBaseDict.TryGetValue(beUnit, out unitBaseHatred))
      return unitBaseHatred;
    switch (beUnit)
    {
      case EnemyUnit enemyUnit:
        return (float) enemyUnit.EnemyLevelSht.BaseThreat;
      case InteractiveUnit interactiveUnit:
        return (float) interactiveUnit.InteractionSht.BaseThreat;
      case AlliedUnit alliedUnit:
        return alliedUnit.AlliedSht.BaseThreat + alliedUnit.AlliedLevelSht.ExtraThreat;
      default:
        return 0.0f;
    }
  }

  public void ChangeUnitThreatBase(BeUnit unit, float threatNum)
  {
    if (unit == null || unit.BeUnitCamp == BeUnitCamp.None || this.unitThreatRecordDict == null)
      return;
    this.unitThreatBaseDict[unit] = threatNum;
  }

  public void ChangeTargetThreatSwitch(BeUnit threatUnit, int num)
  {
    if (threatUnit == null || this.unitThreatSwitchBaseDict == null)
      return;
    this.unitThreatSwitchBaseDict[threatUnit] = num;
  }

  public bool ShouldCalculateThreat(BeAIUnit beAIUnit)
  {
    if (beAIUnit == null)
      return false;
    foreach (BeUnit enemyCampUnit in this.GetEnemyCampUnits(beAIUnit.BeUnitCamp))
    {
      if (this.threatCalculate.IfShouldBeThreated((BeUnit) beAIUnit, enemyCampUnit))
        return true;
    }
    return false;
  }

  public bool CanBeThreatTarget(BeUnit threatUnit)
  {
    int num;
    if (this.unitThreatSwitchBaseDict != null && this.unitThreatSwitchBaseDict.TryGetValue(threatUnit, out num))
      return num != 0;
    return threatUnit.beObject.Visible && (double) threatUnit.GetThreatSwitch() != 0.0;
  }

  private BeUnit GetAIUnitCampHatred(
    BeAIUnit aiUnit,
    ref float hatredNum,
    HatredFilterType hatredFilter)
  {
    if (this.unitThreatRecordDict == null)
      return (BeUnit) null;
    BeUnit beUnit1;
    bool flag = this.unitThreatRecordDict.TryGetValue((BeUnit) aiUnit, out beUnit1);
    float num = 0.0f;
    BeUnit aiUnitCampHatred = (BeUnit) null;
    if (beUnit1 == null || beUnit1.Invalid())
      flag = false;
    if (flag && this.Filter(hatredFilter, beUnit1))
    {
      ThreatCalculate threatCalculate = this.threatCalculate;
      if ((threatCalculate != null ? (threatCalculate.CalculateThreatFactory((BeUnit) aiUnit, beUnit1, out hatredNum) ? 1 : 0) : 0) != 0)
      {
        num = hatredNum * 1.1f;
        aiUnitCampHatred = beUnit1;
      }
    }
    if (this.campUnitsDict == null)
      return (BeUnit) null;
    foreach (KeyValuePair<BeUnitCamp, List<BeUnit>> keyValuePair in this.campUnitsDict)
    {
      if (BeUnitCampUtility.IsEnemy(aiUnit.BeUnitCamp, keyValuePair.Key) && !LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) keyValuePair.Value))
      {
        for (int index = keyValuePair.Value.Count - 1; index >= 0; --index)
        {
          BeUnit beUnit2 = keyValuePair.Value[index];
          if (beUnit2 == null || beUnit2.Invalid())
          {
            if (!(beUnit2 is CharacterUnit))
              keyValuePair.Value.RemoveAt(index);
          }
          else if (this.Filter(hatredFilter, beUnit2))
          {
            ThreatCalculate threatCalculate = this.threatCalculate;
            if ((threatCalculate != null ? (threatCalculate.CalculateThreatFactory((BeUnit) aiUnit, beUnit2, out hatredNum) ? 1 : 0) : 0) != 0 && (double) hatredNum > (double) num)
            {
              if (this.unitThreatRecordDict == null)
                this.unitThreatRecordDict = new Dictionary<BeUnit, BeUnit>();
              this.unitThreatRecordDict[(BeUnit) aiUnit] = beUnit2;
              aiUnitCampHatred = beUnit2;
              num = hatredNum;
            }
          }
        }
      }
    }
    return aiUnitCampHatred;
  }

  private bool Filter(HatredFilterType hatredFilter, BeUnit beUnit)
  {
    HatredFilterBase hatredFilterBase;
    return this.hatredFilterTypeDic == null || !this.hatredFilterTypeDic.TryGetValue(hatredFilter, out hatredFilterBase) || hatredFilterBase == null || hatredFilterBase.Filter(beUnit);
  }

  private IEnumerable<BeUnit> GetEnemyCampUnits(BeUnitCamp selfCamp)
  {
    if (this.campUnitsDict != null)
    {
      foreach (KeyValuePair<BeUnitCamp, List<BeUnit>> keyValuePair in this.campUnitsDict)
      {
        if (BeUnitCampUtility.IsEnemy(selfCamp, keyValuePair.Key) && !LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) keyValuePair.Value))
        {
          foreach (BeUnit enemyCampUnit in keyValuePair.Value)
          {
            if (enemyCampUnit != null && !enemyCampUnit.Invalid())
              yield return enemyCampUnit;
          }
        }
      }
    }
  }

  private void ShowEntitySuccess(object sender, GameEventArgs e)
  {
    if (!(e is ShowEntitySuccessEventArgs successEventArgs) || !(successEventArgs.UserData is BeUnit userData))
      return;
    this.RegisterUnit(userData);
  }

  private void OnEmyDeadEvent(EnemyUnit emyUnit)
  {
    this.RegisterUnit((BeUnit) emyUnit);
    DamageProcessInfo lastDamageInfo = emyUnit.LastDamageInfo;
    if (lastDamageInfo == null || lastDamageInfo.Attacker == null)
      return;
    this.threatCalculate?.OnEnemyDeadEvent(emyUnit, lastDamageInfo.Attacker);
  }

  private void RegisterUnit(BeUnit beUnit)
  {
    if (beUnit is EnemyUnit enemyUnit && enemyUnit.EnemyLevelID == EnvironmentManager.EnvironmentLevelID)
      return;
    BeUnitCamp beUnitCamp = beUnit.BeUnitCamp;
    if (beUnitCamp == BeUnitCamp.None)
      return;
    List<BeUnit> beUnitList;
    if (!this.campUnitsDict.TryGetValue(beUnitCamp, out beUnitList))
      beUnitList = new List<BeUnit>(20);
    if (beUnitList.Contains(beUnit))
      return;
    beUnitList.Add(beUnit);
    this.campUnitsDict[beUnitCamp] = beUnitList;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, BeUnitCamp>("ShowHatredUtilSuccess", beUnit, beUnitCamp);
  }

  public void ClearUnitThreatTarget(BeUnit beUnit)
  {
    if (beUnit == null || beUnit.Invalid() || !this.unitThreatRecordDict.TryGetValue(beUnit, out BeUnit _))
      return;
    this.unitThreatRecordDict.Remove(beUnit);
  }

  public void ClearUnitThreatRecord(BeUnit beUnit)
  {
    List<BeUnit> list = IPool<BeUnit>.Get();
    foreach (KeyValuePair<BeUnit, BeUnit> keyValuePair in this.unitThreatRecordDict)
    {
      if (keyValuePair.Value == beUnit)
        list.Add(keyValuePair.Key);
    }
    for (int index = 0; index < list.Count; ++index)
      this.unitThreatRecordDict.Remove(list[index]);
    IPool<BeUnit>.Release(list);
  }
}
