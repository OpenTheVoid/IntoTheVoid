// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.LocalWander
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Wander using the A* Pathfinding Project.")]
[TaskCategory("A* Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}WanderIcon.png")]
public class LocalWander : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最小漫游距离")]
  public SharedFloat minWanderDistance = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最大漫游距离")]
  public SharedFloat maxWanderDistance = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("限制随机偏转角度")]
  public SharedFloat wanderRate = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最短间隔停留时间,毫秒")]
  public SharedFloat minPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最长间隔停留时间，毫秒(设置0为无限制)")]
  public SharedFloat maxPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("每轮随机目的地的重试次数(如用完次数无结果 则轮空不动 等下轮)")]
  public SharedInt targetRetries = (SharedInt) 1;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻敌速度配置类型")]
  public SpeedType speedType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  private BeUnit m_BeUnit;
  private float m_PauseTime;
  private float m_DestinationReachTime;
  public SharedTetherPoint mCurrentTether;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
  }

  public override void OnStart()
  {
    BehaviorData.SetSpeed(this.m_BeUnit, this.speedType, ref this.speed, this.index.Value);
    this.m_DestinationReachTime = -1f;
    this.TrySetTarget();
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if (this.HasArrived() || this.agent.reachedEndOfPath && !this.agent.pathPending)
    {
      if ((double) this.maxPauseDuration.Value <= 0.0)
        return TaskStatus.Success;
      if ((double) this.m_DestinationReachTime < 0.0)
      {
        this.m_DestinationReachTime = Time.time;
        this.m_PauseTime = Random.Range(this.minPauseDuration.Value, this.maxPauseDuration.Value) / 1000f;
        this.m_BeUnit.SetStateMachine("STATE_IDLE");
      }
      return (double) this.m_DestinationReachTime + (double) this.m_PauseTime <= (double) Time.time ? TaskStatus.Success : TaskStatus.Running;
    }
    Vector3 vector3 = this.m_BeUnit.beObject.transform.InverseTransformDirection(this.agent.velocity.normalized);
    EnemyAnimatorMonitor component = this.m_BeUnit.beObject.GetComponent<EnemyAnimatorMonitor>();
    component.SetHorizontalMovementParameter(vector3.x);
    component.SetForwardMovementParameter(vector3.z);
    this.transform.LookAt(Singleton<GameGlobalManager>.GetInstance().Character.transform.position);
    return TaskStatus.Running;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_BeUnit.SetStateMachine("STATE_IDLE");
  }

  private bool TrySetTarget()
  {
    if ((Object) this.mCurrentTether.Value == (Object) null)
      return false;
    Vector3 vec = this.transform.position;
    this.mCurrentTether.Value.GetRandomPointFromCache(out vec);
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    if ((double) vec.magnitude <= 0.0099999997764825821)
      return false;
    Vector3 position = this.transform.position;
    float num = Mathf.Min(Vector3.Distance(vec, position), Random.Range(this.minWanderDistance.Value, this.maxWanderDistance.Value));
    this.SetDestination(position + (vec - position).normalized * num);
    return true;
  }

  public override void OnReset() => base.OnReset();
}
