// Decompiled with JetBrains decompiler
// Type: CommonGetUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSData;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonGetUnitComponent : CommonComponentBase
{
  public TargetType m_TargetType;
  public SharedPBeUnit R_BeUnit;
  public SharedPBeUnitList R_BeUnitList;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonGetUnitComponent));

  public override void EditorInit() => this.R_BeUnit = SharedPBeUnit.Acquire();

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
    using (CommonGetUnitComponent.s_PreparePerfMarker.Auto())
      this.Invoke(casterFromContext, context);
  }

  private void Invoke(BeUnit caster, BaseUnit self)
  {
    bool multiplayerBattle = Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle;
    int uid = self.UID;
    switch (this.m_TargetType)
    {
      case TargetType.当前攻击目标:
        if (caster == null || caster.EntityReleased)
        {
          this.R_BeUnit?.SetValue(uid, (BeUnit) null);
          break;
        }
        if (self is EntityUnit entityUnit1)
        {
          GameObject targetGameObject = entityUnit1.targetGameObject;
          this.R_BeUnit?.SetValue(uid, targetGameObject.TryGetBeUnit());
          break;
        }
        BeUnit attackTarget1 = caster.beObject.GetAttackTarget();
        if (attackTarget1 == null)
        {
          this.R_BeUnit?.SetValue(uid, (BeUnit) null);
          break;
        }
        this.R_BeUnit?.SetValue(uid, attackTarget1);
        break;
      case TargetType.当前攻击我的目标:
        LogManager.UnitLogError(self, $"尚未实现 {this.m_TargetType}");
        break;
      case TargetType.施法者:
        if (caster == null || caster.EntityReleased)
        {
          this.R_BeUnit?.SetValue(uid, (BeUnit) null);
          break;
        }
        this.R_BeUnit?.SetValue(uid, caster);
        break;
      case TargetType.当前上场角色:
        if (multiplayerBattle)
        {
          switch (self)
          {
            case EntityUnit entityUnit2:
              if (entityUnit2.EntitySht.EntityType == EntityType.Interactive)
              {
                SharedPBeUnit rBeUnit = this.R_BeUnit;
                if (rBeUnit != null)
                {
                  rBeUnit.SetValue(uid, (BeUnit) Singleton<CharacterManager>.instance.Character);
                  break;
                }
                break;
              }
              if (entityUnit2.EntitySht.EntityType != EntityType.Skill)
                goto default;
              goto label_23;
            case SkillUnitBase _:
label_23:
              if (caster == null || caster.EntityReleased)
              {
                SharedPBeUnit rBeUnit = this.R_BeUnit;
                if (rBeUnit != null)
                {
                  rBeUnit.SetValue(uid, (BeUnit) null);
                  break;
                }
                break;
              }
              switch (caster)
              {
                case EnemyUnit _:
                  if ((Object) caster.beObject != (Object) null)
                  {
                    IReadOnlyList<CharacterUnit> allCharacter = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetAllCharacter();
                    float num = 9999f;
                    CharacterUnit characterUnit1 = new CharacterUnit();
                    foreach (CharacterUnit characterUnit2 in (IEnumerable<CharacterUnit>) allCharacter)
                    {
                      if (!characterUnit2.Invalid() && !((Object) characterUnit2.beObject == (Object) null))
                      {
                        float magnitude = (caster.beObject.gameObject.transform.position - characterUnit2.beObject.gameObject.transform.position).magnitude;
                        if ((double) magnitude < (double) num)
                        {
                          num = magnitude;
                          characterUnit1 = characterUnit2;
                        }
                      }
                    }
                    SharedPBeUnit rBeUnit = this.R_BeUnit;
                    if (rBeUnit != null)
                    {
                      rBeUnit.SetValue(uid, (BeUnit) characterUnit1);
                      break;
                    }
                    break;
                  }
                  break;
                case CharacterUnit _:
                  SharedPBeUnit rBeUnit1 = this.R_BeUnit;
                  if (rBeUnit1 != null)
                  {
                    rBeUnit1.SetValue(uid, caster);
                    break;
                  }
                  break;
                case AlliedUnit _:
                  SharedPBeUnit rBeUnit2 = this.R_BeUnit;
                  if (rBeUnit2 != null)
                  {
                    rBeUnit2.SetValue(uid, caster.OriginalCreator);
                    break;
                  }
                  break;
                case SummonedUnit _:
                  if (this.R_BeUnit != null)
                  {
                    IReadOnlyList<CharacterUnit> allCharacter = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetAllCharacter();
                    int num1 = allCharacter == null ? 0 : (((IReadOnlyCollection<CharacterUnit>) allCharacter).Count > 0 ? 1 : 0);
                    BeUnit beUnit = (BeUnit) null;
                    if (num1 != 0)
                    {
                      Vector3 position = caster.beObject.transform.position;
                      float num2 = float.MaxValue;
                      for (int index = 0; index < ((IReadOnlyCollection<CharacterUnit>) allCharacter).Count; ++index)
                      {
                        CharacterUnit characterUnit = allCharacter[index];
                        if (!((Object) characterUnit.beObject == (Object) null))
                        {
                          float sqrMagnitude = (characterUnit.beObject.transform.position - position).sqrMagnitude;
                          if ((double) sqrMagnitude < (double) num2)
                          {
                            beUnit = (BeUnit) characterUnit;
                            num2 = sqrMagnitude;
                          }
                        }
                      }
                      this.R_BeUnit.SetValue(uid, beUnit);
                      break;
                    }
                    break;
                  }
                  break;
                default:
                  LogManager.LogError($"@策划 {self.ExcelID} [获取指定类型单位]组件需要重配以支持联机");
                  break;
              }
              break;
            case BuffUnit buffUnit:
              switch (buffUnit.Target)
              {
                case CharacterUnit characterUnit3:
                  SharedPBeUnit rBeUnit3 = this.R_BeUnit;
                  if (rBeUnit3 != null)
                  {
                    rBeUnit3.SetValue(uid, (BeUnit) characterUnit3);
                    break;
                  }
                  break;
                case AlliedUnit alliedUnit:
                  SharedPBeUnit rBeUnit4 = this.R_BeUnit;
                  if (rBeUnit4 != null)
                  {
                    rBeUnit4.SetValue(uid, alliedUnit.OriginalCreator);
                    break;
                  }
                  break;
                default:
                  SharedPBeUnit rBeUnit5 = this.R_BeUnit;
                  if (rBeUnit5 != null)
                  {
                    rBeUnit5.SetValue(uid, (BeUnit) Singleton<CharacterManager>.instance.Character);
                    break;
                  }
                  break;
              }
              break;
            default:
              LogManager.LogError($"@策划 {self.ExcelID} [获取指定类型单位]组件需要重配以支持联机");
              break;
          }
          List<BeUnit> beUnitList = new List<BeUnit>();
          foreach (CharacterUnit characterUnit4 in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
            beUnitList.Add((BeUnit) characterUnit4);
          this.R_BeUnitList?.SetValue(uid, beUnitList);
          break;
        }
        this.R_BeUnit?.SetValue(uid, (BeUnit) Singleton<CharacterManager>.instance.Character);
        break;
      case TargetType.Drone:
        this.R_BeUnit?.SetValue(uid, (BeUnit) ((IEnumerable<AlliedUnit>) Singleton<AlliedManager>.GetInstance().GetAllUnit()).FirstOrDefault<AlliedUnit>());
        break;
      case TargetType.当前Entity自身:
        if (self is EntityUnit entityUnit3)
        {
          this.R_BeUnit?.SetValue(uid, (BeUnit) entityUnit3);
          break;
        }
        LogManager.UnitLogError(self, $"配置了{this.m_TargetType}， 但当前不是一个实体");
        break;
      case TargetType.当前Buff目标:
        if (self is BuffUnit buffUnit1)
        {
          this.R_BeUnit?.SetValue(uid, buffUnit1.Target.GetBeUnit());
          break;
        }
        LogManager.UnitLogError(self, $"配置了{this.m_TargetType}， 但当前不是一个Buff");
        break;
      case TargetType.获取当前玩家攻击目标:
        this.R_BeUnit?.SetValue(uid, Singleton<CharacterManager>.instance.Character.beObject.GetAttackTarget());
        if (!multiplayerBattle)
          break;
        if (caster is CharacterUnit)
        {
          if (!caster.IsLocalPlayer())
            break;
          this.R_BeUnit?.SetValue(uid, caster.beObject.GetAttackTarget());
          break;
        }
        LogManager.UnitLogError(self, $"【联机状态】 配置了{this.m_TargetType}， 但caster不是角色");
        break;
      case TargetType.获取实体攻击目标:
        if (self is EntityUnit entityUnit4)
        {
          BeUnit attackTarget2 = entityUnit4.beObject.GetAttackTarget();
          this.R_BeUnit?.SetValue(uid, attackTarget2);
          break;
        }
        if (caster == null || caster.EntityReleased)
        {
          LogManager.UnitLogError(self, "@策划：[获取实体攻击目标] caster == null !!! ");
          this.R_BeUnit?.SetValue(uid, (BeUnit) null);
          break;
        }
        BeUnit attackTarget3 = caster.beObject.GetAttackTarget();
        if (attackTarget3 == null)
        {
          this.R_BeUnit?.SetValue(uid, (BeUnit) null);
          break;
        }
        this.R_BeUnit?.SetValue(uid, attackTarget3);
        break;
      case TargetType.TeamUnit:
        this.R_BeUnit?.SetValue(uid, (BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit);
        if (!multiplayerBattle)
          break;
        List<BeUnit> beUnitList1 = new List<BeUnit>();
        foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
          beUnitList1.Add((BeUnit) characterUnit);
        this.R_BeUnitList?.SetValue(uid, beUnitList1);
        break;
      case TargetType.无目标:
        this.R_BeUnit?.SetValue(uid, (BeUnit) null);
        break;
      case TargetType.机甲单位:
        this.R_BeUnit?.SetValue(uid, (BeUnit) Singleton<TeamManager>.GetInstance().GetMechaUnit());
        break;
      case TargetType.替补角色:
        if (multiplayerBattle)
          break;
        this.R_BeUnit?.SetValue(uid, (BeUnit) this.GetFirstSupportChara());
        break;
      case TargetType.全部角色:
        List<BeUnit> beUnitList2 = new List<BeUnit>();
        if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
        {
          foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetAllCharacter())
            beUnitList2.Add((BeUnit) characterUnit);
        }
        else
        {
          foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
            beUnitList2.Add((BeUnit) characterUnit);
        }
        this.R_BeUnitList?.SetValue(uid, beUnitList2);
        break;
      case TargetType.目标创造者:
        BeUnit originalCreator1 = caster.OriginalCreator;
        if (originalCreator1 == null)
        {
          this.R_BeUnit?.SetValue(uid, (BeUnit) null);
          break;
        }
        this.R_BeUnit?.SetValue(uid, originalCreator1);
        break;
      case TargetType.当前场下角色:
        CharacterUnit standbyCharacter = Singleton<TeamManager>.GetInstance().GetStandbyCharacter();
        this.R_BeUnit?.SetValue(uid, (BeUnit) standbyCharacter);
        break;
      case TargetType.实体Entity创建者:
        if (self is EntityUnit entityUnit5)
        {
          BeUnit originalCreator2 = entityUnit5.OriginalCreator;
          this.R_BeUnit?.SetValue(uid, originalCreator2);
          break;
        }
        LogManager.UnitLogError(self, $"获取指定类型单位 配置了{this.m_TargetType}， 但不是在实体中，@ID:[{self.ExcelID}]");
        break;
      case TargetType.宠物:
        IReadOnlyList<AlliedUnit> allUnit = Singleton<AlliedManager>.GetInstance().GetAllUnit();
        if (allUnit == null)
          break;
        using (IEnumerator<AlliedUnit> enumerator = ((IEnumerable<AlliedUnit>) allUnit).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            AlliedUnit current = enumerator.Current;
            if (current is PetUnit && caster == current.OriginalCreator)
            {
              this.R_BeUnit?.SetValue(uid, (BeUnit) current);
              break;
            }
          }
          break;
        }
    }
  }

  private CharacterUnit GetFirstSupportChara()
  {
    IReadOnlyList<CharacterUnit> allUnit = Singleton<CharacterManager>.GetInstance().GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<CharacterUnit>) allUnit).Count; ++index)
    {
      CharacterUnit firstSupportChara = allUnit[index];
      if (firstSupportChara != Singleton<CharacterManager>.GetInstance().Character)
        return firstSupportChara;
    }
    return (CharacterUnit) Singleton<CharacterManager>.GetInstance().Character;
  }

  public static BeUnit GetUnitByType(BeUnit caster, BaseUnit self, TargetType targetType)
  {
    switch (targetType)
    {
      case TargetType.当前攻击目标:
        if (caster == null || caster.EntityReleased)
          return (BeUnit) null;
        return self is EntityUnit entityUnit1 ? entityUnit1.targetGameObject.TryGetBeUnit() : caster.beObject.GetAttackTarget() ?? (BeUnit) null;
      case TargetType.当前攻击我的目标:
        LogManager.UnitLogError(self, $"尚未实现 {targetType}");
        break;
      case TargetType.施法者:
        return caster == null || caster.EntityReleased ? (BeUnit) null : caster;
      case TargetType.当前上场角色:
        if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
          return (BeUnit) Singleton<CharacterManager>.instance.Character;
        switch (self)
        {
          case EntityUnit entityUnit2:
            if (entityUnit2.EntitySht.EntityType == EntityType.Interactive)
              return (BeUnit) Singleton<CharacterManager>.instance.Character;
            if (entityUnit2.EntitySht.EntityType != EntityType.Skill)
              goto default;
            goto label_11;
          case SkillUnitBase _:
label_11:
            if (caster == null || caster.EntityReleased)
              return (BeUnit) null;
            switch (caster)
            {
              case EnemyUnit _:
                return (Object) caster.beObject == (Object) null ? (BeUnit) null : caster.beObject.GetAttackTarget();
              case CharacterUnit _:
                return caster;
              case AlliedUnit _:
                return caster.OriginalCreator;
              case SummonedUnit _:
                IReadOnlyList<CharacterUnit> allCharacter = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetAllCharacter();
                int num1 = allCharacter == null ? 0 : (((IReadOnlyCollection<CharacterUnit>) allCharacter).Count > 0 ? 1 : 0);
                BeUnit unitByType1 = (BeUnit) null;
                if (num1 != 0)
                {
                  Vector3 position = caster.beObject.transform.position;
                  float num2 = float.MaxValue;
                  for (int index = 0; index < ((IReadOnlyCollection<CharacterUnit>) allCharacter).Count; ++index)
                  {
                    CharacterUnit characterUnit = allCharacter[index];
                    if (!((Object) characterUnit.beObject == (Object) null))
                    {
                      float sqrMagnitude = (characterUnit.beObject.transform.position - position).sqrMagnitude;
                      if ((double) sqrMagnitude < (double) num2)
                      {
                        unitByType1 = (BeUnit) characterUnit;
                        num2 = sqrMagnitude;
                      }
                    }
                  }
                  return unitByType1;
                }
                break;
              default:
                LogManager.LogError($"@策划 {self.ExcelID} [获取指定类型单位]组件需要重配以支持联机");
                break;
            }
            break;
          case BuffUnit buffUnit1:
            switch (buffUnit1.Target)
            {
              case CharacterUnit unitByType2:
                return (BeUnit) unitByType2;
              case AlliedUnit alliedUnit:
                return alliedUnit.OriginalCreator;
              default:
                LogManager.LogError($"@策划 {self.ExcelID} [获取指定类型单位]组件需要重配以支持联机");
                break;
            }
            break;
          default:
            LogManager.LogError($"@策划 {self.ExcelID} [获取指定类型单位]组件需要重配以支持联机");
            break;
        }
        return (BeUnit) null;
      case TargetType.Drone:
        return (BeUnit) ((IEnumerable<AlliedUnit>) Singleton<AlliedManager>.GetInstance().GetAllUnit()).FirstOrDefault<AlliedUnit>();
      case TargetType.当前Entity自身:
        if (self is EntityUnit unitByType3)
          return (BeUnit) unitByType3;
        LogManager.UnitLogError(self, "配置了当前Entity自身， 但当前不是一个实体");
        break;
      case TargetType.当前Buff目标:
        if (self is BuffUnit buffUnit2)
          return buffUnit2.Target.GetBeUnit();
        LogManager.UnitLogError(self, "配置了当前Buff目标， 但当前不是一个Buff");
        break;
      case TargetType.获取当前玩家攻击目标:
        return Singleton<CharacterManager>.instance.Character.beObject.GetAttackTarget();
      case TargetType.获取实体攻击目标:
        if (self is EntityUnit entityUnit3)
          return entityUnit3.beObject.GetAttackTarget();
        if (caster != null && !caster.EntityReleased)
          return caster.beObject.GetAttackTarget() ?? (BeUnit) null;
        LogManager.UnitLogError(self, "@策划：[获取实体攻击目标] caster == null !!! ");
        return (BeUnit) null;
      case TargetType.TeamUnit:
        return (BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit;
      case TargetType.无目标:
        return (BeUnit) null;
      case TargetType.机甲单位:
        return (BeUnit) Singleton<TeamManager>.GetInstance().GetMechaUnit();
      case TargetType.替补角色:
        IReadOnlyList<CharacterUnit> allUnit1 = Singleton<CharacterManager>.GetInstance().GetAllUnit();
        for (int index = 0; index < ((IReadOnlyCollection<CharacterUnit>) allUnit1).Count; ++index)
        {
          CharacterUnit unitByType4 = allUnit1[index];
          if (unitByType4 != Singleton<CharacterManager>.GetInstance().Character)
            return (BeUnit) unitByType4;
        }
        return (BeUnit) Singleton<CharacterManager>.GetInstance().Character;
      case TargetType.当前场下角色:
        return (BeUnit) Singleton<TeamManager>.GetInstance().GetStandbyCharacter();
      case TargetType.宠物:
        IReadOnlyList<AlliedUnit> allUnit2 = Singleton<AlliedManager>.GetInstance().GetAllUnit();
        if (allUnit2 != null)
        {
          using (IEnumerator<AlliedUnit> enumerator = ((IEnumerable<AlliedUnit>) allUnit2).GetEnumerator())
          {
            while (enumerator.MoveNext())
            {
              AlliedUnit current = enumerator.Current;
              if (current is PetUnit && caster == current.OriginalCreator)
                return (BeUnit) current;
            }
            break;
          }
        }
        break;
    }
    return (BeUnit) null;
  }
}
