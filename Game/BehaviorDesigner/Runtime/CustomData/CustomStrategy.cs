// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.CustomData.CustomStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Tasks;
using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.Spawner;
using TPSData;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.CustomData;

public class CustomStrategy : IEvaluationStrategy
{
  private Dictionary<EvaluatorType, CustomStrategy.IConsideration> typeConsiderMap = new Dictionary<EvaluatorType, CustomStrategy.IConsideration>()
  {
    {
      EvaluatorType.DistanceCon,
      (CustomStrategy.IConsideration) new CustomStrategy.DistanceConsideration()
    },
    {
      EvaluatorType.CharaHpCon,
      (CustomStrategy.IConsideration) new CustomStrategy.CharaHpConsideration()
    },
    {
      EvaluatorType.SelfHpCon,
      (CustomStrategy.IConsideration) new CustomStrategy.AgentConsideration()
    },
    {
      EvaluatorType.VisibilityDif,
      (CustomStrategy.IConsideration) new CustomStrategy.TehterConsideration()
    },
    {
      EvaluatorType.FaceDiffAngle,
      (CustomStrategy.IConsideration) new CustomStrategy.FaceDiffAngleConsideration()
    },
    {
      EvaluatorType.EmyHeightAngle,
      (CustomStrategy.IConsideration) new CustomStrategy.HeightDiffAngleConsideration()
    },
    {
      EvaluatorType.PlayerAimAngle,
      (CustomStrategy.IConsideration) new CustomStrategy.PlayerAimAngleConsideration()
    },
    {
      EvaluatorType.TimeSinceDone,
      (CustomStrategy.IConsideration) new CustomStrategy.TimeSinceDoneConsideration()
    },
    {
      EvaluatorType.DifferenceHeight,
      (CustomStrategy.IConsideration) new CustomStrategy.DifferenceHeight()
    },
    {
      EvaluatorType.BuffLayer,
      (CustomStrategy.IConsideration) new CustomStrategy.BuffLayerEva()
    },
    {
      EvaluatorType.CurveSampling,
      (CustomStrategy.IConsideration) new CustomStrategy.CurveSampling()
    },
    {
      EvaluatorType.DistanceWithCharaCon,
      (CustomStrategy.IConsideration) new CustomStrategy.DistanceWithCharaConsideration()
    },
    {
      EvaluatorType.TaskRunningTime,
      (CustomStrategy.IConsideration) new CustomStrategy.TaskRunningTimeConsideration()
    },
    {
      EvaluatorType.CharacterFireTime,
      (CustomStrategy.IConsideration) new CustomStrategy.CharacterFireTime()
    }
  };

  public float GetValue(EvaluatorType evaType, Task task, ConsiderationData consideration)
  {
    CustomStrategy.IConsideration consideration1;
    float num;
    if (this.typeConsiderMap.TryGetValue(evaType, out consideration1))
    {
      num = consideration1.GetValue(task, consideration);
    }
    else
    {
      LogManager.LogError($"dont find ConsiderType={evaType} value");
      num = float.NaN;
    }
    return num;
  }

  public interface IConsideration
  {
    float GetValue(Task task, ConsiderationData consideration);
  }

  public class FaceDiffAngleConsideration : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      BeAIObject aiBeObject = task.AIBeObject;
      if (!(bool) (UnityEngine.Object) aiBeObject || aiBeObject.beUnit.Invalid())
        return 0.0f;
      BeUnit attackTarget = aiBeObject.GetAttackTarget();
      return attackTarget == null || attackTarget.Invalid() ? 0.0f : Vector3.Angle(task.Owner.transform.forward.WithY(0.0f), (attackTarget.beObject.transform.position - task.Owner.transform.position).WithY(0.0f));
    }
  }

  public class HeightDiffAngleConsideration : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      BeAIObject cachedComponent = GameObjectExtensions.GetCachedComponent<BeAIObject>(task.Owner.gameObject);
      if (!(bool) (UnityEngine.Object) cachedComponent || cachedComponent.beUnit.Invalid())
        return 0.0f;
      BeUnit beUnit = consideration.charaOrAtkTarget == 1 ? (BeUnit) Singleton<CharacterManager>.instance.Character : cachedComponent.GetAttackTarget();
      if (beUnit == null || beUnit.Invalid())
        return 0.0f;
      Vector3 pointPos = beUnit.beObject.GetPointPos(TPSData.PointType.chest);
      Vector3 position = cachedComponent.CachedTransform.position;
      if ((bool) (UnityEngine.Object) cachedComponent.AI)
        position.y += cachedComponent.AI.height / 2f;
      return (double) pointPos.y <= (double) position.y ? 0.0f : Vector3.Angle((pointPos - position).WithY(0.0f), pointPos - position);
    }
  }

  public class PlayerAimAngleConsideration : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      BeAIObject cachedComponent = GameObjectExtensions.GetCachedComponent<BeAIObject>(task.Owner.gameObject);
      if (!(bool) (UnityEngine.Object) cachedComponent || cachedComponent.beUnit.Invalid() || Singleton<CharacterManager>.instance.Character.Invalid())
        return 0.0f;
      ILookSource lookSource = Singleton<CameraManager>.GetInstance().LookSource;
      return lookSource == null || !(bool) (UnityEngine.Object) lookSource.Transform ? 0.0f : Vector3.Angle(Utility.CrossDirection(), cachedComponent.GetPointPos(TPSData.PointType.chest) - lookSource.Transform.position);
    }
  }

  public class DistanceConsideration : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      return task.Owner.GetDistanceConsiderationResult(this, task, consideration);
    }

    public float CalValue(Task task, ConsiderationData considertion)
    {
      BeAIObject cachedComponent = GameObjectExtensions.GetCachedComponent<BeAIObject>(task.Owner.gameObject);
      if (!(bool) (UnityEngine.Object) cachedComponent || cachedComponent.beUnit.Invalid())
        return 0.0f;
      BeUnit attackTarget = cachedComponent.GetAttackTarget();
      if (attackTarget == null || attackTarget.Invalid())
        return 0.0f;
      Vector3 position1 = attackTarget.beObject.transform.position;
      Vector3 position2 = task.Owner.transform.position;
      float beObjectDisOffset = attackTarget.beObject.GetBeObjectDisOffset();
      Vector3 v = position1;
      return Vector3.Distance(considertion.ignoreY ? v.WithY(0.0f) : v, considertion.ignoreY ? position2.WithY(0.0f) : position2) - beObjectDisOffset;
    }
  }

  public class DistanceWithCharaConsideration : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      BeAIObject aiBeObject = task.AIBeObject;
      if (!(bool) (UnityEngine.Object) aiBeObject || aiBeObject.beUnit.Invalid())
        return 0.0f;
      BeUnit beUnit1 = (BeUnit) Singleton<CharacterManager>.instance.Character;
      if (beUnit1.Invalid())
        return float.NaN;
      if (RoomManagerDemo.IsInRoom)
      {
        if (aiBeObject is EnemyObject)
        {
          float num1 = 99999f;
          BeUnit beUnit2 = (BeUnit) null;
          foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetAllCharacter())
          {
            if (!characterUnit.Invalid())
            {
              float num2 = Vector3.Distance(aiBeObject.transform.position, characterUnit.beObject.transform.position);
              if ((double) num2 < (double) num1)
              {
                num1 = num2;
                beUnit2 = (BeUnit) characterUnit;
              }
            }
            else
              break;
          }
          beUnit1 = beUnit2;
        }
        else
          beUnit1 = aiBeObject.beUnit.OriginalCreator;
      }
      if (beUnit1 == null || beUnit1.Invalid())
        return float.NaN;
      Vector3 position1 = beUnit1.beObject.transform.position;
      Vector3 position2 = task.Owner.transform.position;
      return Vector3.Distance(consideration.ignoreY ? position1.WithY(0.0f) : position1, consideration.ignoreY ? position2.WithY(0.0f) : position2);
    }
  }

  public class CharaHpConsideration : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      SelfUnit character = Singleton<CharacterManager>.instance.Character;
      if (character.Invalid())
        return 0.0f;
      float attrValue = character.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
      return character.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false) / attrValue;
    }
  }

  public class AgentConsideration : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      BeAIObject aiBeObject = task.AIBeObject;
      float attrValue = aiBeObject.beUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
      return aiBeObject.beUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false) / attrValue;
    }
  }

  public class TehterConsideration : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      EnemyObject cachedComponent = GameObjectExtensions.GetCachedComponent<EnemyObject>(task.Owner.gameObject);
      BeUnit attackTarget = cachedComponent.GetAttackTarget();
      if (attackTarget == null || attackTarget.Invalid())
        return 0.0f;
      EnemySeekPointGroup pointGroup1 = Singleton<MapManager>.instance.activeRoom?.areaCtrl.pointGroup;
      EnemySeekPointGroup pointGroup2 = (bool) (UnityEngine.Object) pointGroup1 ? pointGroup1 : Singleton<GameGlobalManager>.instance.areaCtrl.pointGroup;
      if (!(bool) (UnityEngine.Object) pointGroup2)
        return 0.0f;
      Vector3 position = attackTarget.beObject.transform.position;
      float minDisSqr = 0.0f;
      float maxDisSqr = 0.0f;
      List<TetherPoint> enmIdealCover = this.GetEnmIdealCover(position, pointGroup2, cachedComponent.beUnit, ref minDisSqr, ref maxDisSqr);
      if (LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) enmIdealCover))
        return 0.0f;
      List<TetherPoint> areaCover = this.GetAreaCover(enmIdealCover, cachedComponent.beUnit);
      if (LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) areaCover))
        return 0.0f;
      float num1 = float.MaxValue;
      int index1 = 0;
      for (int index2 = 0; index2 < areaCover.Count; ++index2)
      {
        float sqrMagnitude = (cachedComponent.transform.position - areaCover[index2].transform.position).sqrMagnitude;
        if ((double) sqrMagnitude < (double) num1)
        {
          num1 = sqrMagnitude;
          index1 = index2;
        }
      }
      TetherPoint tetherPoint = areaCover[index1];
      AIConfigData aiConfig = cachedComponent.beUnit.aiData?.aiConfig;
      if (aiConfig == null)
        return 0.0f;
      aiConfig.targetTether = tetherPoint;
      if (!(attackTarget is CharacterUnit))
        return 0.0f;
      if (!(bool) (UnityEngine.Object) aiConfig.curentTether)
        return tetherPoint.visibility;
      float sqrMagnitude1 = (aiConfig.curentTether.transform.position - position).sqrMagnitude;
      float num2 = (double) sqrMagnitude1 < (double) minDisSqr || (double) sqrMagnitude1 > (double) maxDisSqr ? 0.0f : aiConfig.curentTether.visibility;
      return tetherPoint.visibility - num2;
    }

    private List<TetherPoint> GetEnmIdealCover(
      Vector3 targetPos,
      EnemySeekPointGroup pointGroup,
      EnemyUnit emyUnit,
      ref float minDisSqr,
      ref float maxDisSqr)
    {
      if (emyUnit.aiData?.aiConfig == null)
      {
        LogManager.LogError("Enemy AIData Is Null");
        return (List<TetherPoint>) null;
      }
      float idealRangeMin = emyUnit.aiData.aiConfig.idealRangeMin;
      double idealRangeMax = (double) emyUnit.aiData.aiConfig.idealRangeMax;
      float num1 = idealRangeMin * idealRangeMin;
      float num2 = (float) (idealRangeMax * idealRangeMax);
      minDisSqr = num1;
      maxDisSqr = num2;
      List<TetherPoint> validRateTps = pointGroup.GetValidRateTPs(emyUnit.EnemySht.Volume, emyUnit.UID);
      if (LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) validRateTps))
        return (List<TetherPoint>) null;
      for (int index = validRateTps.Count - 1; index >= 0; --index)
      {
        float sqrMagnitude = (validRateTps[index].transform.position - targetPos).sqrMagnitude;
        if (((double) sqrMagnitude < (double) num1 ? 0 : ((double) sqrMagnitude <= (double) num2 ? 1 : 0)) == 0)
          validRateTps.RemoveAt(index);
      }
      return validRateTps;
    }

    private List<TetherPoint> GetAreaCover(List<TetherPoint> cover, EnemyUnit emyUnit)
    {
      float curentArea = 1f;
      float num = Mathf.Min(emyUnit.EnemyLevelSht.MoveSection, 1f);
      List<TetherPoint> areaCover = (List<TetherPoint>) null;
      while ((double) curentArea > 0.0)
      {
        curentArea -= num;
        areaCover = cover.FindAll((Predicate<TetherPoint>) (x => (double) x.visibility >= (double) curentArea));
        if (!LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) areaCover))
          break;
      }
      return areaCover;
    }
  }

  public class TimeSinceDoneConsideration : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      HMUtilitySelector hmUtilitySelector = !(task is HMUtilitySelector) ? task.Owner.GetHmUtilitySelectorParentTask(task) : task as HMUtilitySelector;
      return hmUtilitySelector == null ? 0.0f : Time.time - hmUtilitySelector.GetEndTime(task);
    }
  }

  public class TaskRunningTimeConsideration : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      HMUtilitySelector hmUtilitySelector = !(task is HMUtilitySelector) ? task.Owner.GetHmUtilitySelectorParentTask(task) : task as HMUtilitySelector;
      return hmUtilitySelector == null ? 0.0f : hmUtilitySelector.GetTaskRunningTime(task);
    }
  }

  public class DifferenceHeight : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      if (task == null || (UnityEngine.Object) task.Owner == (UnityEngine.Object) null)
        return 0.0f;
      BeAIObject aiBeObject = task.AIBeObject;
      if (!(bool) (UnityEngine.Object) aiBeObject || aiBeObject.beUnit.Invalid())
        return 0.0f;
      BeUnit beUnit = consideration.charaOrAtkTarget == 1 ? (BeUnit) Singleton<CharacterManager>.instance.Character : aiBeObject.GetAttackTarget();
      return beUnit == null || beUnit.Invalid() ? 0.0f : beUnit.beObject.CachedTransform.position.y - task.Owner.transform.position.y;
    }
  }

  public class BuffLayerEva : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      if (task == null || !(bool) (UnityEngine.Object) task.Owner)
        return 0.0f;
      BeAIObject aiBeObject = task.AIBeObject;
      if (!(bool) (UnityEngine.Object) aiBeObject || aiBeObject.beUnit.Invalid())
        return 0.0f;
      BuffUnit buff = Singleton<BuffManager>.GetInstance().GetBuff((IBuffTarget) aiBeObject.beUnit, consideration.buffID);
      return buff != null ? (float) buff.buffLayer : 0.0f;
    }
  }

  private class CurveSampling : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      if (consideration == null || task == null || !(bool) (UnityEngine.Object) task.Owner)
        return 0.0f;
      BeAIObject cachedComponent = GameObjectExtensions.GetCachedComponent<BeAIObject>(task.Owner.gameObject);
      int curveIndex = consideration.curveIndex;
      if (!(bool) (UnityEngine.Object) cachedComponent || cachedComponent.beUnit == null || cachedComponent.beUnit.Invalid())
        return 0.0f;
      List<int> evaCurveKeyList = cachedComponent.beUnit.aiData?.aiConfig?.evaCurveKeyList;
      return LinqExtensions.IsNullOrEmpty<int>((IList<int>) evaCurveKeyList) || evaCurveKeyList.Count <= curveIndex ? 0.0f : (float) evaCurveKeyList[curveIndex];
    }
  }

  public class CharacterFireTime : CustomStrategy.IConsideration
  {
    public float GetValue(Task task, ConsiderationData consideration)
    {
      SkillAbility skillAbility = Singleton<CharacterManager>.instance.Character?.GetSkillAbility(consideration.SkillIndex);
      return skillAbility != null ? Time.time - skillAbility.SkillStartTime : 0.0f;
    }
  }
}
