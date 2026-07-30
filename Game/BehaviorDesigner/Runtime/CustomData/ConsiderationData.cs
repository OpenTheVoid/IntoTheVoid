// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.CustomData.ConsiderationData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime.Util;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Game;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Battle.Manager;
using TPS.RunTime.Map;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.CustomData;

[Serializable]
public class ConsiderationData
{
  public ConsiderationType considerationType;
  public EvaluatorType evaluatorType;
  public int refreshRate = 1;
  private int curentRate;
  public bool boolEvaTarget = true;
  public float boolEvaNum;
  public AnimationCurve curvature;
  private ConsiderationData.ConsiderationCalBase m_calculateData;
  [HideInInspector]
  public bool notCal;
  public int skillIndex;
  public int buffID;
  public int curveIndex;
  public int charaOrAtkTarget;
  public bool ignoreY;
  public float checkEntityRange;
  public int entityID;
  public SkillIndex SkillIndex;
  public float distance;
  public static IEvaluationStrategy evaStrategy;
  private int currentRefreshRate;

  public float value { get; private set; }

  private ConsiderationData.ConsiderationCalBase calculateData
  {
    get
    {
      if (this.m_calculateData == null || !this.m_calculateData.SatisfyEvaType())
        this.m_calculateData = this.ConsiderationCalFac();
      return this.m_calculateData;
    }
  }

  public float GetValue(Task task, ref bool inRefreshRate)
  {
    --this.curentRate;
    if (this.curentRate > this.currentRefreshRate)
      this.curentRate = 0;
    if (this.curentRate > 0)
    {
      inRefreshRate = true;
      return this.value;
    }
    inRefreshRate = false;
    return this.GetValueDirect(task);
  }

  public float GetValueDirect(Task task)
  {
    this.currentRefreshRate = Mathf.CeilToInt((float) this.refreshRate * Singleton<EnemyManager>.instance.GetEnemyConsiderationRate((Behaviour) task.Owner));
    if (this.curentRate <= 0)
      this.curentRate = this.currentRefreshRate;
    if (ConsiderationData.evaStrategy == null)
    {
      Debug.LogError((object) "EvaluationStrategy 数据没有初始化");
      return 0.0f;
    }
    if (!(bool) (UnityEngine.Object) task.Owner)
    {
      Debug.LogError((object) "Task Or Owner == Null");
      return 0.0f;
    }
    this.value = this.calculateData.GetValue(task);
    return this.value;
  }

  public bool SatisfyCalCondition(Task task)
  {
    bool flag = this.calculateData.SatisfyCalCondition(task);
    this.notCal = !flag;
    return flag;
  }

  private ConsiderationData.ConsiderationCalBase ConsiderationCalFac()
  {
    switch (this.evaluatorType)
    {
      case EvaluatorType.DistanceCon:
      case EvaluatorType.CharaHpCon:
      case EvaluatorType.SelfHpCon:
      case EvaluatorType.VisibilityDif:
      case EvaluatorType.TimeSinceDone:
      case EvaluatorType.BuffLayer:
      case EvaluatorType.CurveSampling:
      case EvaluatorType.DistanceWithCharaCon:
      case EvaluatorType.TaskRunningTime:
      case EvaluatorType.CharacterFireTime:
        return new ConsiderationData.ConsiderationCalBase(this);
      case EvaluatorType.TaskIsDone:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolTaskEnd(this);
      case EvaluatorType.TaskIsExecuting:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolExecuting(this);
      case EvaluatorType.SkillIsExecuting:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolSkillExecuting(this);
      case EvaluatorType.SkillNotInCd:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolSkillNotInCD(this);
      case EvaluatorType.TokenIsExist:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolHaveToken(this);
      case EvaluatorType.InJump:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolInJump(this);
      case EvaluatorType.WeakTokenIsExist:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolWeakTokenIsExist(this);
      case EvaluatorType.TargetIsInAir:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConTargetIsInAir(this);
      case EvaluatorType.ObstacleDetection:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConObstacleDetection(this);
      case EvaluatorType.NpcMove:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolNpcMove(this);
      case EvaluatorType.NpcFollow:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolNpcFollow(this);
      case EvaluatorType.NpcTalk:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolNpcTalk(this);
      case EvaluatorType.ExistEntityInRange:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConExistEntityInRange(this);
      case EvaluatorType.BoolCompare:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConBoolCompare(this);
      case EvaluatorType.ObstacleDetectionByCollider:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConObstacleDetectionCollider(this);
      case EvaluatorType.IfShouldHaveThreat:
        return (ConsiderationData.ConsiderationCalBase) new ConsiderationData.ConIfShouldHaveThreat(this);
      default:
        return new ConsiderationData.ConsiderationCalBase(this);
    }
  }

  public class ConsiderationCalBase
  {
    protected ConsiderationData consideration;

    public ConsiderationCalBase(ConsiderationData data) => this.consideration = data;

    public virtual bool SatisfyEvaType() => true;

    public virtual bool SatisfyCalCondition(Task task) => true;

    public virtual float GetValue(Task task)
    {
      if (this.consideration.curvature == null)
      {
        LogManager.LogError(task.Owner.gameObject.name + "  曲线 curvature == null");
        return 0.0f;
      }
      float num = ConsiderationData.evaStrategy.GetValue(this.consideration.evaluatorType, task, this.consideration);
      return float.IsNaN(num) ? 0.0f : this.consideration.curvature.Evaluate(num);
    }

    protected float GetUnSatisfyNum()
    {
      return this.consideration.considerationType != ConsiderationType.WeightMultiplier ? 0.0f : 1f;
    }
  }

  private class ConBoolTaskEnd : ConsiderationData.ConsiderationCalBase
  {
    private TaskStatus lastTaskStatus;

    public ConBoolTaskEnd(ConsiderationData data)
      : base(data)
    {
      this.lastTaskStatus = TaskStatus.Inactive;
    }

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.TaskIsDone;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      int num = this.TaskIsRunning(task) ? 1 : 0;
      if (num != 0)
        this.lastTaskStatus = TaskStatus.Running;
      return (num != 0 ? 0 : (this.lastTaskStatus == TaskStatus.Running ? 1 : 0)) == (this.consideration.boolEvaTarget ? 1 : 0);
    }

    public override float GetValue(Task task)
    {
      float num1 = this.GetUnSatisfyNum();
      bool flag = this.TaskIsRunning(task);
      int num2 = flag ? 0 : (this.lastTaskStatus == TaskStatus.Running ? 1 : 0);
      this.lastTaskStatus = flag ? TaskStatus.Running : TaskStatus.Inactive;
      int num3 = this.consideration.boolEvaTarget ? 1 : 0;
      if (num2 == num3)
        num1 = this.consideration.boolEvaNum;
      return num1;
    }

    private bool TaskIsRunning(Task task)
    {
      List<Task> activeTask = task.Owner.GetActiveTask();
      if (LinqExtensions.IsNullOrEmpty<Task>((IList<Task>) activeTask))
        return false;
      int count = activeTask.Count;
      bool flag = false;
      for (int index = 0; index < count; ++index)
      {
        if (activeTask[index] == task)
        {
          flag = true;
          break;
        }
      }
      if (flag)
        return true;
      for (int index = 0; index < count; ++index)
      {
        Task childTask = activeTask[index];
        if (task.Owner.CheckIsChild(task, childTask))
          return true;
      }
      return false;
    }
  }

  public class ConBoolExecuting(ConsiderationData data) : ConsiderationData.ConsiderationCalBase(data)
  {
    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.TaskIsExecuting;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      List<Task> activeTask = task.Owner.GetActiveTask();
      if (LinqExtensions.IsNullOrEmpty<Task>((IList<Task>) activeTask))
        return false;
      int count = activeTask.Count;
      bool flag1 = false;
      for (int index = 0; index < count; ++index)
      {
        if (activeTask[index] == task)
        {
          flag1 = true;
          break;
        }
      }
      bool flag2 = false;
      bool flag3 = false;
      if (flag1)
        return this.consideration.boolEvaTarget;
      for (int index = 0; index < count; ++index)
      {
        Task childTask = activeTask[index];
        if (task.Owner.CheckIsChild(task, childTask))
        {
          flag2 = true;
          flag3 = this.consideration.boolEvaTarget;
          break;
        }
      }
      if (!flag2)
        flag3 = !this.consideration.boolEvaTarget;
      return flag3;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConBoolWeakTokenIsExist(ConsiderationData data) : 
    ConsiderationData.ConsiderationCalBase(data)
  {
    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.WeakTokenIsExist;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      return Singleton<WeakTokenManager>.instance.TokenIsEnough(1) == this.consideration.boolEvaTarget;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConBoolSkillExecuting(ConsiderationData data) : 
    ConsiderationData.ConsiderationCalBase(data)
  {
    private BeUnit beUnit;

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.SkillIsExecuting;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      BeUnit beUnit = this.beUnit;
      if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
        this.beUnit = task.Owner.gameObject.TryGetBeUnit();
      bool flag;
      switch (this.beUnit)
      {
        case EnemyUnit emy:
          flag = emy.EmyInSkill();
          break;
        case AlliedUnit allied:
          flag = allied.AlliedInSkill();
          break;
        default:
          Debug.Log((object) (this.beUnit.beObject.gameObject?.ToString() + "评估组件：是否在技能中，不支持的单位类型"));
          return false;
      }
      return flag == this.consideration.boolEvaTarget;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConBoolHaveToken(ConsiderationData data) : ConsiderationData.ConsiderationCalBase(data)
  {
    private EnemyUnit emyUnit;

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.TokenIsExist;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      EnemyUnit emyUnit1 = this.emyUnit;
      if ((emyUnit1 != null ? (emyUnit1.Invalid() ? 1 : 0) : 1) != 0)
        this.emyUnit = GameObjectExtensions.GetCachedComponent<EnemyObject>(task.Owner.gameObject)?.beUnit;
      EnemyUnit emyUnit2 = this.emyUnit;
      return (emyUnit2 != null ? (emyUnit2.Invalid() ? 1 : 0) : 1) == 0 && Singleton<NormalTokenManager>.instance.EmyOwnerToken(this.emyUnit) == this.consideration.boolEvaTarget;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConBoolInJump(ConsiderationData data) : ConsiderationData.ConsiderationCalBase(data)
  {
    private EnemyUnit emyUnit;

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.InJump;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      EnemyUnit emyUnit1 = this.emyUnit;
      if ((emyUnit1 != null ? (emyUnit1.Invalid() ? 1 : 0) : 1) != 0)
        this.emyUnit = GameObjectExtensions.GetCachedComponent<EnemyObject>(task.Owner.gameObject)?.beUnit;
      EnemyUnit emyUnit2 = this.emyUnit;
      return (emyUnit2 != null ? (emyUnit2.Invalid() ? 1 : 0) : 1) == 0 && (bool) (UnityEngine.Object) this.emyUnit.beObject.AI && this.emyUnit.beObject.AI.traversingOffMeshLink == this.consideration.boolEvaTarget;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConBoolSkillNotInCD(ConsiderationData data) : ConsiderationData.ConsiderationCalBase(data)
  {
    private BeAIUnit aiUnit;

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.SkillNotInCd;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      BeAIUnit aiUnit1 = this.aiUnit;
      if ((aiUnit1 != null ? (aiUnit1.Invalid() ? 1 : 0) : 1) != 0)
        this.aiUnit = task.AIBeObject?.beUnit;
      BeAIUnit aiUnit2 = this.aiUnit;
      if ((aiUnit2 != null ? (aiUnit2.Invalid() ? 1 : 0) : 1) != 0)
        return false;
      SkillUnitBase skillUnit = this.aiUnit.GetSkillUnit(this.consideration.skillIndex);
      return skillUnit != null && !skillUnit.HasStatus(SkillStatus.InCooling) == this.consideration.boolEvaTarget;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConBoolNpcMove(ConsiderationData data) : ConsiderationData.ConsiderationCalBase(data)
  {
    private InteractiveUnit interactiveUnit;

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.NpcMove;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      InteractiveUnit interactiveUnit = this.interactiveUnit;
      if ((interactiveUnit != null ? (interactiveUnit.Invalid() ? 1 : 0) : 1) != 0)
        this.interactiveUnit = GameObjectExtensions.GetCachedComponent<InteractiveObject>(task.Owner.gameObject)?.beUnit;
      if (this.interactiveUnit == null)
      {
        LogManager.LogError("NPC Move评估组件只支持NPC单位配置");
        return false;
      }
      bool? nullable = Singleton<MapManager>.instance.currentNpcData?.HasNpcEvent(this.interactiveUnit.LevelID, NPCEventType.NpcMove);
      bool boolEvaTarget = this.consideration.boolEvaTarget;
      return nullable ?? default == boolEvaTarget & nullable.HasValue;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConBoolNpcFollow(ConsiderationData data) : ConsiderationData.ConsiderationCalBase(data)
  {
    private InteractiveUnit interactiveUnit;

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.NpcFollow;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      InteractiveUnit interactiveUnit = this.interactiveUnit;
      if ((interactiveUnit != null ? (interactiveUnit.Invalid() ? 1 : 0) : 1) != 0)
        this.interactiveUnit = GameObjectExtensions.GetCachedComponent<InteractiveObject>(task.Owner.gameObject)?.beUnit;
      if (this.interactiveUnit == null)
      {
        LogManager.LogError("NPC Follow评估组件只支持NPC单位配置");
        return false;
      }
      bool? nullable = Singleton<MapManager>.instance.currentNpcData?.HasNpcEvent(this.interactiveUnit.LevelID, NPCEventType.NpcFollow);
      bool boolEvaTarget = this.consideration.boolEvaTarget;
      return nullable ?? default == boolEvaTarget & nullable.HasValue;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConBoolNpcTalk(ConsiderationData data) : ConsiderationData.ConsiderationCalBase(data)
  {
    private InteractiveUnit interactiveUnit;

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.NpcTalk;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      InteractiveUnit interactiveUnit = this.interactiveUnit;
      if ((interactiveUnit != null ? (interactiveUnit.Invalid() ? 1 : 0) : 1) != 0)
        this.interactiveUnit = GameObjectExtensions.GetCachedComponent<InteractiveObject>(task.Owner.gameObject)?.beUnit;
      if (this.interactiveUnit == null)
      {
        LogManager.LogError("NPC Follow评估组件只支持NPC单位配置");
        return false;
      }
      bool? nullable = Singleton<MapManager>.instance.currentNpcData?.HasNpcEvent(this.interactiveUnit.LevelID, NPCEventType.NpcTalk);
      bool boolEvaTarget = this.consideration.boolEvaTarget;
      return nullable ?? default == boolEvaTarget & nullable.HasValue;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConExistEntityInRange : ConsiderationData.ConsiderationCalBase
  {
    private float _curDis;

    public ConExistEntityInRange(ConsiderationData data)
      : base(data)
    {
      this._curDis = this.consideration.checkEntityRange;
    }

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.ExistEntityInRange;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      BeAIObject aiBeObject = task.AIBeObject;
      if (!(bool) (UnityEngine.Object) aiBeObject)
        return false;
      List<EntityUnit> unitListByExcelId = Singleton<EntityManager>.instance.GetUnitListByExcelID(this.consideration.entityID);
      EntityUnit entityUnit1 = (EntityUnit) null;
      Vector3 position = task.Owner.transform.position;
      this._curDis = this.consideration.checkEntityRange;
      if (unitListByExcelId != null)
      {
        foreach (EntityUnit entityUnit2 in unitListByExcelId)
        {
          if (entityUnit2 != null && (bool) (UnityEngine.Object) entityUnit2.beObject)
          {
            float magnitude = (position - entityUnit2.beObject.CachedTransform.position).magnitude;
            if ((double) magnitude <= (double) this._curDis)
            {
              this._curDis = magnitude;
              entityUnit1 = entityUnit2;
            }
          }
        }
      }
      int num = entityUnit1 != null ? 1 : 0;
      if (num != 0)
        aiBeObject.beUnit.aiData?.aiConfig?.SetTargetEntity(entityUnit1);
      return num == (this.consideration.boolEvaTarget ? 1 : 0);
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConTargetIsInAir(ConsiderationData data) : ConsiderationData.ConsiderationCalBase(data)
  {
    private EnemyUnit emyUnit;

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.TargetIsInAir;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      EnemyUnit emyUnit1 = this.emyUnit;
      if ((emyUnit1 != null ? (emyUnit1.Invalid() ? 1 : 0) : 1) != 0)
        this.emyUnit = GameObjectExtensions.GetCachedComponent<EnemyObject>(task.Owner.gameObject)?.beUnit;
      EnemyUnit emyUnit2 = this.emyUnit;
      if ((emyUnit2 != null ? (emyUnit2.Invalid() ? 1 : 0) : 1) != 0)
        return false;
      BeUnit beUnit = this.consideration.charaOrAtkTarget == 1 ? (BeUnit) Singleton<CharacterManager>.instance.Character : this.emyUnit.beObject.GetAttackTarget();
      if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
        return false;
      float height = this.emyUnit.beObject.AI.height;
      return (double) beUnit.beObject.CachedTransform.position.y - (double) task.Owner.transform.position.y > (double) height == this.consideration.boolEvaTarget;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConObstacleDetection(ConsiderationData data) : ConsiderationData.ConsiderationCalBase(data)
  {
    private BeAIUnit selfUnit;

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.ObstacleDetection;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      BeAIUnit selfUnit1 = this.selfUnit;
      if ((selfUnit1 != null ? (selfUnit1.Invalid() ? 1 : 0) : 1) != 0)
        this.selfUnit = task.AIBeObject?.beUnit;
      BeAIUnit selfUnit2 = this.selfUnit;
      if ((selfUnit2 != null ? (selfUnit2.Invalid() ? 1 : 0) : 1) != 0)
        return false;
      BeUnit beUnit = this.consideration.charaOrAtkTarget == 1 ? (BeUnit) Singleton<CharacterManager>.instance.Character : this.selfUnit.beObject.GetAttackTarget();
      if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
        return false;
      Vector3 pointPos = beUnit.beObject.GetPointPos(TPSData.PointType.fixedChest);
      return BehaviorUtility.LineCastObstacle(this.selfUnit.beObject.GetPointPos(TPSData.PointType.fixedChest), pointPos, (int) this.GetCheckLayer(beUnit.beObject));
    }

    private LayerMask GetCheckLayer(BeObject targetObj)
    {
      LayerMask checkLayer = (LayerMask) (1 << LayerManager.MovingPlatform | 1 << LayerManager.Wall | 1 << LayerManager.Default);
      if (!(targetObj is InteractiveObject))
        checkLayer = (LayerMask) ((int) checkLayer | 1 << LayerManager.InteractiveObject);
      return checkLayer;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConObstacleDetectionCollider : ConsiderationData.ConsiderationCalBase
  {
    private BeAIUnit selfUnit;
    private RaycastHit[] results;

    public ConObstacleDetectionCollider(ConsiderationData data)
      : base(data)
    {
      this.results = new RaycastHit[10];
    }

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.ObstacleDetectionByCollider;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      BeAIUnit selfUnit1 = this.selfUnit;
      if ((selfUnit1 != null ? (selfUnit1.Invalid() ? 1 : 0) : 1) != 0)
        this.selfUnit = task.AIBeObject?.beUnit;
      BeAIUnit selfUnit2 = this.selfUnit;
      if ((selfUnit2 != null ? (selfUnit2.Invalid() ? 1 : 0) : 1) != 0)
        return false;
      BeUnit targetBeUnit = this.consideration.charaOrAtkTarget == 1 ? (BeUnit) Singleton<CharacterManager>.instance.Character : this.selfUnit.beObject.GetAttackTarget();
      if ((targetBeUnit != null ? (targetBeUnit.Invalid() ? 1 : 0) : 1) != 0)
        return false;
      Vector3 pointPos1 = targetBeUnit.beObject.GetPointPos(TPSData.PointType.fixedChest);
      Vector3 pointPos2 = this.selfUnit.beObject.GetPointPos(TPSData.PointType.fixedChest);
      float maxDistance = Vector3.Distance(pointPos1, pointPos2);
      if ((double) this.consideration.distance != 0.0 && (double) maxDistance < (double) this.consideration.distance)
        return false;
      int num1 = this.selfUnit.beObject.CapsuleCastNonAllocByTest((pointPos1 - pointPos2).normalized, this.results, maxDistance, (int) this.GetCheckLayer(targetBeUnit));
      if (num1 > 0)
      {
        for (int index = 0; index < this.results.Length; ++index)
        {
          int num2 = (UnityEngine.Object) this.results[index].collider != (UnityEngine.Object) null ? 1 : 0;
        }
      }
      return num1 > 0;
    }

    private LayerMask GetCheckLayer(BeUnit targetBeUnit)
    {
      return (LayerMask) (1 << LayerManager.MovingPlatform | 1 << LayerManager.Wall | 1 << LayerManager.Default);
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConBoolCompare(ConsiderationData data) : ConsiderationData.ConsiderationCalBase(data)
  {
    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.BoolCompare;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      BeAIObject aiBeObject = task.AIBeObject;
      if (!(bool) (UnityEngine.Object) aiBeObject)
        return false;
      GameEventEnemyAITree aiData = aiBeObject.beUnit.aiData;
      return aiData?.aiConfig != null && aiData.aiConfig.GetCompBool() == this.consideration.boolEvaTarget;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }

  private class ConIfShouldHaveThreat(ConsiderationData data) : 
    ConsiderationData.ConsiderationCalBase(data)
  {
    private BeAIUnit aiUnit;

    public override bool SatisfyEvaType()
    {
      return this.consideration.evaluatorType == EvaluatorType.IfShouldHaveThreat;
    }

    public override bool SatisfyCalCondition(Task task)
    {
      BeAIUnit aiUnit1 = this.aiUnit;
      if ((aiUnit1 != null ? (aiUnit1.Invalid() ? 1 : 0) : 1) != 0)
        this.aiUnit = task.AIBeObject?.beUnit;
      BeAIUnit aiUnit2 = this.aiUnit;
      if ((aiUnit2 != null ? (aiUnit2.Invalid() ? 1 : 0) : 1) != 0)
        return false;
      return LevelManager.InCity ? !this.consideration.boolEvaTarget : Singleton<ThreatManager>.instance.ShouldCalculateThreat(this.aiUnit) == this.consideration.boolEvaTarget;
    }

    public override float GetValue(Task task)
    {
      float num = this.GetUnSatisfyNum();
      if (this.SatisfyCalCondition(task))
        num = this.consideration.boolEvaNum;
      return num;
    }
  }
}
