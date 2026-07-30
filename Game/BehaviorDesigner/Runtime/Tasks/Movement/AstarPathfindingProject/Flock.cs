// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.Flock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Flock around the scene using the A* Pathfinding Project.")]
[TaskCategory("A* Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}FlockIcon.png")]
public class Flock : IAstarAIGroupMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("相邻间距(最大)")]
  public SharedFloat neighborDistance = (SharedFloat) 100f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻路前方可见距离(最大)")]
  public SharedFloat lookAheadDistance = (SharedFloat) 5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("对齐权重(越大越面朝同个方向)")]
  public SharedFloat alignmentWeight = (SharedFloat) 0.4f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("聚拢权重(越大越朝同个方向行进)")]
  public SharedFloat cohesionWeight = (SharedFloat) 0.5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("分散权重(越大越离散)")]
  public SharedFloat separationWeight = (SharedFloat) 0.6f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻队查找半径(最大)")]
  public SharedFloat maxRadius = (SharedFloat) 50f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最短重新寻队间隔时间")]
  public SharedFloat minPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最长重新寻队间隔时间(设置0为无限制)")]
  public SharedFloat maxPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻敌速度配置类型")]
  public SpeedType speedType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  private EnemyObject m_EnemyObj;
  private EnemyUnit m_EnemyUnit;
  private List<EnemyObject> m_EnemyList;
  private float m_SearchedTime;
  private float m_SearchPauseTime;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_EnemyObj = this.gameObject.GetComponent<EnemyObject>();
    this.m_EnemyUnit = this.m_EnemyObj.beUnit;
  }

  public override void OnStart()
  {
    BehaviorData.SetSpeed((BeUnit) this.m_EnemyUnit, this.speedType, ref this.speed, this.index.Value);
    this.m_EnemyList = Singleton<EnemyManager>.GetInstance().EnemyCompanySeek(this.m_EnemyObj, this.maxRadius.Value);
    this.SyncFlockAgents();
    this.m_SearchedTime = -this.m_SearchPauseTime;
    base.OnStart();
  }

  private void SyncFlockAgents()
  {
    this.agents = new SharedGameObject[this.m_EnemyList.Count + 1];
    for (int index = 0; index < this.m_EnemyList.Count; ++index)
      this.agents[index] = (SharedGameObject) this.m_EnemyList[index].gameObject;
    this.agents[this.agents.Length - 1] = (SharedGameObject) this.Owner.gameObject;
    base.OnStart();
  }

  private void ResearchTeam()
  {
    for (int index = 0; index < this.m_EnemyList.Count; ++index)
    {
      this.m_EnemyList[index].AI.StopMove();
      this.m_EnemyList[index].beUnit.RemoveState(StateFlag.BlockSeek);
      this.m_EnemyList[index].beUnit.SetStateMachine("STATE_IDLE");
    }
    this.m_EnemyList = Singleton<EnemyManager>.GetInstance().EnemyCompanySeek(this.m_EnemyObj, this.maxRadius.Value);
    this.SyncFlockAgents();
  }

  public override TaskStatus OnUpdate()
  {
    if ((double) this.maxPauseDuration.Value > 0.0)
    {
      if ((double) this.m_SearchedTime == -1.0)
      {
        this.m_SearchedTime = Time.time;
        this.m_SearchPauseTime = Random.Range(this.minPauseDuration.Value, this.maxPauseDuration.Value) / 1000f;
      }
      if ((double) this.m_SearchedTime + (double) this.m_SearchPauseTime <= (double) Time.time)
      {
        this.ResearchTeam();
        this.m_SearchedTime = -1f;
      }
    }
    else
      this.ResearchTeam();
    if (this.m_EnemyList.Count == 0 || !this.m_EnemyObj.AI.canMove || !this.m_EnemyObj.AI.hasPath || this.m_EnemyObj.AI.reachedEndOfPath)
      return TaskStatus.Success;
    for (int index = 0; index < this.agents.Length; ++index)
    {
      Vector3 alignment;
      Vector3 cohesion;
      Vector3 separation;
      this.DetermineFlockParameters(index, out alignment, out cohesion, out separation);
      Vector3 vector3_1 = alignment * this.alignmentWeight.Value + cohesion * this.cohesionWeight.Value + separation * this.separationWeight.Value;
      if (index != this.agents.Length - 1 && !this.SetDestination(index, this.transforms[index].position + vector3_1 * this.lookAheadDistance.Value))
      {
        Vector3 vector3_2 = vector3_1 * 1f;
        this.SetDestination(index, this.transforms[index].position + vector3_2 * this.lookAheadDistance.Value);
      }
    }
    for (int index = 0; index < this.m_EnemyList.Count; ++index)
    {
      this.m_EnemyList[index].AI.canMove = true;
      this.m_EnemyList[index].beUnit.AddState(StateFlag.BlockSeek);
      this.m_EnemyList[index].beUnit.SetStateMachine("STATE_MOVE");
    }
    return TaskStatus.Running;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    for (int index = 0; index < this.m_EnemyList.Count; ++index)
    {
      this.m_EnemyList[index].AI.StopMove();
      this.m_EnemyList[index].beUnit.RemoveState(StateFlag.BlockSeek);
      this.m_EnemyList[index].beUnit.SetStateMachine("STATE_IDLE");
    }
  }

  private void DetermineFlockParameters(
    int index,
    out Vector3 alignment,
    out Vector3 cohesion,
    out Vector3 separation)
  {
    alignment = cohesion = separation = Vector3.zero;
    int num = 0;
    Transform transform = this.transforms[index];
    for (int index1 = 0; index1 < this.agents.Length; ++index1)
    {
      if (index != index1 && (double) Vector3.Magnitude(this.transforms[index1].position - transform.position) < (double) this.neighborDistance.Value)
      {
        alignment += this.Velocity(index1);
        cohesion += this.transforms[index1].position;
        separation += this.transforms[index1].position - transform.position;
        ++num;
      }
    }
    if (num == 0)
      return;
    alignment = (alignment / (float) num).normalized;
    cohesion = (cohesion / (float) num - transform.position).normalized;
    separation = (separation / (float) num * -1f).normalized;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_EnemyList = (List<EnemyObject>) null;
    this.m_SearchedTime = 0.0f;
    this.m_SearchPauseTime = 0.0f;
  }
}
