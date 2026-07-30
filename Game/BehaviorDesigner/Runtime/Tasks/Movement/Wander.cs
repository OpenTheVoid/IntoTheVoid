// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Wander
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Wander using the Unity NavMesh.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}WanderIcon.png")]
public class Wander : NavMeshMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Minimum distance ahead of the current position to look ahead for a destination")]
  public SharedFloat minWanderDistance = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Maximum distance ahead of the current position to look ahead for a destination")]
  public SharedFloat maxWanderDistance = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount that the agent rotates direction")]
  public SharedFloat wanderRate = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The minimum length of time that the agent should pause at each destination")]
  public SharedFloat minPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum length of time that the agent should pause at each destination (zero to disable)")]
  public SharedFloat maxPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum number of retries per tick (set higher if using a slow tick time)")]
  public SharedInt targetRetries = (SharedInt) 1;
  private float pauseTime;
  private float destinationReachTime;

  public override TaskStatus OnUpdate()
  {
    if (this.HasArrived())
    {
      if ((double) this.maxPauseDuration.Value > 0.0)
      {
        if ((double) this.destinationReachTime == -1.0)
        {
          this.destinationReachTime = Time.time;
          this.pauseTime = Random.Range(this.minPauseDuration.Value, this.maxPauseDuration.Value);
        }
        if ((double) this.destinationReachTime + (double) this.pauseTime <= (double) Time.time && this.TrySetTarget())
          this.destinationReachTime = -1f;
      }
      else
        this.TrySetTarget();
    }
    return TaskStatus.Running;
  }

  private bool TrySetTarget()
  {
    Vector3 forward = this.transform.forward;
    bool flag = false;
    int num = this.targetRetries.Value;
    Vector3 vector3 = this.transform.position;
    for (; !flag && num > 0; --num)
    {
      forward += Random.insideUnitSphere * this.wanderRate.Value;
      vector3 = this.transform.position + forward.normalized * Random.Range(this.minWanderDistance.Value, this.maxWanderDistance.Value);
      flag = this.SamplePosition(vector3);
    }
    if (flag)
      this.SetDestination(vector3);
    return flag;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.pauseTime = 0.0f;
    this.destinationReachTime = -1f;
  }
}
