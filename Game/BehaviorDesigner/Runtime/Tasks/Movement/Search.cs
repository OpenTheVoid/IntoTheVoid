// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Search
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Search for a target by combining the wander, within hearing range, and the within seeing range tasks using the Unity NavMesh.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}SearchIcon.png")]
public class Search : NavMeshMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Minimum distance ahead of the current position to look ahead for a destination")]
  public SharedFloat minWanderDistance = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Maximum distance ahead of the current position to look ahead for a destination")]
  public SharedFloat maxWanderDistance = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount that the agent rotates direction")]
  public SharedFloat wanderRate = (SharedFloat) 1f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The minimum length of time that the agent should pause at each destination")]
  public SharedFloat minPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum length of time that the agent should pause at each destination (zero to disable)")]
  public SharedFloat maxPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum number of retries per tick (set higher if using a slow tick time)")]
  public SharedInt targetRetries = (SharedInt) 1;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The field of view angle of the agent (in degrees)")]
  public SharedFloat fieldOfViewAngle = (SharedFloat) 90f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance that the agent can see")]
  public SharedFloat viewDistance = (SharedFloat) 30f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The LayerMask of the objects to ignore when performing the line of sight check")]
  public LayerMask ignoreLayerMask = (LayerMask) (1 << LayerMask.NameToLayer("Ignore Raycast"));
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the search end if audio was heard?")]
  public SharedBool senseAudio = (SharedBool) true;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("How far away the unit can hear")]
  public SharedFloat hearingRadius = (SharedFloat) 30f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The raycast offset relative to the pivot position")]
  public SharedVector3 offset;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The target raycast offset relative to the pivot position")]
  public SharedVector3 targetOffset;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The LayerMask of the objects that we are searching for")]
  public LayerMask objectLayerMask;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Specifies the maximum number of colliders that the physics cast can collide with")]
  public int maxCollisionCount = 200;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the target bone be used?")]
  public SharedBool useTargetBone;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The target's bone if the target is a humanoid")]
  public HumanBodyBones targetBone;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should a debug look ray be drawn to the scene view?")]
  public SharedBool drawDebugRay;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The further away a sound source is the less likely the agent will be able to hear it. Set a threshold for the the minimum audibility level that the agent can hear")]
  public SharedFloat audibilityThreshold = (SharedFloat) 0.05f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The object that is found")]
  public SharedGameObject returnedObject;
  private float pauseTime;
  private float destinationReachTime;
  private Collider[] overlapColliders;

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
    if (this.overlapColliders == null)
      this.overlapColliders = new Collider[this.maxCollisionCount];
    this.returnedObject.Value = MovementUtility.WithinSight(this.transform, this.offset.Value, this.fieldOfViewAngle.Value, this.viewDistance.Value, this.overlapColliders, this.objectLayerMask, this.targetOffset.Value, this.ignoreLayerMask, this.useTargetBone.Value, this.targetBone, this.drawDebugRay.Value);
    if ((Object) this.returnedObject.Value != (Object) null)
      return TaskStatus.Success;
    if (this.senseAudio.Value)
    {
      this.returnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.offset.Value, this.audibilityThreshold.Value, this.hearingRadius.Value, this.overlapColliders, this.objectLayerMask);
      if ((Object) this.returnedObject.Value != (Object) null)
        return TaskStatus.Success;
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
    this.overlapColliders = (Collider[]) null;
    this.pauseTime = 0.0f;
    this.destinationReachTime = -1f;
  }
}
