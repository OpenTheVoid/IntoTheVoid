// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.Evade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using BehaviorDesigner.Runtime.Util;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Evade the target specified using the A* Pathfinding Project.")]
[TaskCategory("A* Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}EvadeIcon.png")]
public class Evade : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The agent has evaded when the magnitude is greater than this value")]
  public SharedFloat evadeDistance = (SharedFloat) 10f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance to look ahead when fleeing")]
  public SharedFloat lookAheadDistance = (SharedFloat) 5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("How far to predict the distance ahead of the target. Lower values indicate less distance should be predicated")]
  public SharedFloat targetDistPrediction = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Multiplier for predicting the look ahead distance")]
  public SharedFloat targetDistPredictionMult = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("交互目标")]
  public SharedGameObject target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻敌速度配置类型")]
  public SpeedType speedType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("启用/关闭寻路的转向")]
  public bool enableRotation;
  private BeUnit m_BeUnit;
  private Vector3 m_TargetPosition;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
  }

  public override void OnStart()
  {
    BehaviorData.SetSpeed(this.m_BeUnit, this.speedType, ref this.speed, this.index.Value);
    this.m_TargetPosition = this.target.Value.transform.position;
    this.SetDestination(this.Target());
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if ((double) Vector3.Magnitude(this.transform.position - this.target.Value.transform.position) > (double) this.evadeDistance.Value)
      return TaskStatus.Success;
    this.SetDestination(this.Target());
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    return TaskStatus.Running;
  }

  private Vector3 Target()
  {
    float magnitude1 = (this.target.Value.transform.position - this.transform.position).magnitude;
    float magnitude2 = this.Velocity().magnitude;
    float num = (double) magnitude2 > (double) magnitude1 / (double) this.targetDistPrediction.Value ? magnitude1 / magnitude2 * this.targetDistPredictionMult.Value : this.targetDistPrediction.Value;
    Vector3 targetPosition = this.m_TargetPosition;
    this.m_TargetPosition = this.target.Value.transform.position;
    return this.transform.position + (this.transform.position - (this.m_TargetPosition + (this.m_TargetPosition - targetPosition) * num)).normalized * this.lookAheadDistance.Value;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_BeUnit.SetStateMachine("STATE_IDLE");
    BehaviorUtility.CancelAstarAIRotation(this.agent, this.enableRotation);
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_TargetPosition = Vector3.zero;
  }
}
