// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Cover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Find a place to hide and move to it using the Unity NavMesh.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}CoverIcon.png")]
public class Cover : NavMeshMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance to search for cover")]
  public SharedFloat maxCoverDistance = (SharedFloat) 1000f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The layermask of the available cover positions")]
  public LayerMask availableLayerCovers;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum number of raycasts that should be fired before the agent gives up looking for an agent to find cover behind")]
  public SharedInt maxRaycasts = (SharedInt) 100;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("How large the step should be between raycasts")]
  public SharedFloat rayStep = (SharedFloat) 1f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Once a cover point has been found, multiply this offset by the normal to prevent the agent from hugging the wall")]
  public SharedFloat coverOffset = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the agent look at the cover point after it has arrived?")]
  public SharedBool lookAtCoverPoint = (SharedBool) false;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The agent is done rotating to the cover point when the square magnitude is less than this value")]
  public SharedFloat rotationEpsilon = (SharedFloat) 0.5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Max rotation delta if lookAtCoverPoint")]
  public SharedFloat maxLookAtRotationDelta;
  private Vector3 coverPoint;
  private Vector3 coverTarget;
  private bool foundCover;

  public override void OnStart()
  {
    int num1 = 0;
    Vector3 direction = this.transform.forward;
    float num2 = 0.0f;
    this.coverTarget = this.transform.position;
    this.foundCover = false;
    for (; num1 < this.maxRaycasts.Value; ++num1)
    {
      RaycastHit hitInfo;
      if (Physics.Raycast(new Ray(this.transform.position, direction), out hitInfo, this.maxCoverDistance.Value, this.availableLayerCovers.value) && hitInfo.collider.Raycast(new Ray(hitInfo.point - hitInfo.normal * this.maxCoverDistance.Value, hitInfo.normal), out hitInfo, float.PositiveInfinity))
      {
        this.coverPoint = hitInfo.point;
        this.coverTarget = hitInfo.point + hitInfo.normal * this.coverOffset.Value;
        this.foundCover = true;
        break;
      }
      num2 += this.rayStep.Value;
      direction = Quaternion.Euler(0.0f, this.transform.eulerAngles.y + num2, 0.0f) * Vector3.forward;
    }
    if (this.foundCover)
      this.SetDestination(this.coverTarget);
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if (!this.foundCover)
      return TaskStatus.Failure;
    if (this.HasArrived())
    {
      Quaternion quaternion = Quaternion.LookRotation(this.coverPoint - this.transform.position);
      if (!this.lookAtCoverPoint.Value || (double) Quaternion.Angle(this.transform.rotation, quaternion) < (double) this.rotationEpsilon.Value)
        return TaskStatus.Success;
      this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, quaternion, this.maxLookAtRotationDelta.Value);
    }
    return TaskStatus.Running;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.coverPoint = Vector3.zero;
    this.coverTarget = Vector3.zero;
    this.foundCover = false;
  }
}
