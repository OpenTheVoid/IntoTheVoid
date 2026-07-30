// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.Flee
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using BehaviorDesigner.Runtime.Util;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Flee the target specified using the A* Pathfinding Project.")]
[TaskCategory("A* Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}FleeIcon.png")]
public class Flee : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("逃跑间隔距离(大于则停止)")]
  public SharedFloat fleedDistance = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("触发逃跑间隔距离(在距离内触发逃跑流程)")]
  public SharedFloat lookAheadDistance = (SharedFloat) 5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("交互目标")]
  public SharedGameObject target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻敌速度配置类型")]
  public SpeedType speedType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("启用/关闭寻路的转向")]
  public bool enableRotation;
  private BeUnit m_BeUnit;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
  }

  public override void OnStart()
  {
    BehaviorData.SetSpeed(this.m_BeUnit, this.speedType, ref this.speed, this.index.Value);
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.target.Value == (Object) null)
      return TaskStatus.Failure;
    if ((double) Vector3.Magnitude(this.transform.position - this.target.Value.transform.position) > (double) this.fleedDistance.Value)
      return TaskStatus.Success;
    this.SetDestination(this.Target());
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    return TaskStatus.Running;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_BeUnit.SetStateMachine("STATE_IDLE");
    BehaviorUtility.CancelAstarAIRotation(this.agent, this.enableRotation);
  }

  private Vector3 Target()
  {
    return this.transform.position + (this.transform.position - this.target.Value.transform.position).normalized * this.lookAheadDistance.Value;
  }

  public override void OnReset() => base.OnReset();
}
