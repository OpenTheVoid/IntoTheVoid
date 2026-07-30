// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.ReturnToSpawnPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("怪物回到出生点")]
[TaskCategory("Movement/A* Pathfinding Project")]
public class ReturnToSpawnPoint : IAstarAIMovement
{
  [Tooltip("寻敌速度配置类型")]
  public SpeedType speedType;
  [Tooltip("技能组配置序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  private EnemyObject m_EnemyObj;

  public override void OnStart()
  {
    this.m_EnemyObj = this.gameObject.GetComponent<EnemyObject>();
    BehaviorData.SetSpeed((BeUnit) this.m_EnemyObj.beUnit, this.speedType, ref this.speed, this.index.Value);
    this.SetDestination(this.m_EnemyObj.beUnit.BornPos);
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if (this.HasArrived() || !this.HasPath())
    {
      this.m_EnemyObj.beUnit.SetStateMachine("STATE_IDLE");
      return TaskStatus.Success;
    }
    this.m_EnemyObj.beUnit.SetStateMachine("STATE_MOVE");
    return TaskStatus.Running;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_EnemyObj = (EnemyObject) null;
  }
}
