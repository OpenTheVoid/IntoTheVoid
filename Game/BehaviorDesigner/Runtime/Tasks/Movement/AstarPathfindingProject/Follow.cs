// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.Follow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Follow the target specified using AIPath.")]
[TaskCategory("A* Movement/Not Implement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}FollowIcon.png")]
public class Follow : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the agent is following")]
  public SharedGameObject target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Start moving towards the target if the target is further than the specified distance")]
  public SharedFloat moveDistance = (SharedFloat) 2f;
  private Vector3 m_LastTargetPosition;
  private bool b_HasMoved;

  public override void OnStart()
  {
    base.OnStart();
    this.m_LastTargetPosition = this.target.Value.transform.position + Vector3.one * (this.moveDistance.Value + 1f);
    this.b_HasMoved = false;
  }

  public override TaskStatus OnUpdate()
  {
    Vector3 position = this.target.Value.transform.position;
    if ((double) (position - this.m_LastTargetPosition).magnitude >= (double) this.moveDistance.Value)
    {
      this.SetDestination(position);
      this.m_LastTargetPosition = position;
      this.b_HasMoved = true;
    }
    else if (this.b_HasMoved && (double) (position - this.transform.position).magnitude < (double) this.moveDistance.Value)
    {
      this.Stop();
      this.b_HasMoved = false;
      this.m_LastTargetPosition = position;
    }
    return TaskStatus.Running;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_LastTargetPosition = Vector3.zero;
    this.b_HasMoved = false;
  }
}
