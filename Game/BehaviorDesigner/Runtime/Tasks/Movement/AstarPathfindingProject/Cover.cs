// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.Cover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Util;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Find a place to hide and move to it.")]
[TaskCategory("A* Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}CoverIcon.png")]
public class Cover : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最远掩体搜寻距离")]
  public SharedFloat maxCoverDistance = (SharedFloat) 100f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("躲避目标")]
  public SharedGameObject avoidTraget;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("有效掩体的LayerMask")]
  public LayerMask availableLayerCovers;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("射线检测间隔角度")]
  public SharedFloat rayStep = (SharedFloat) 60f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("掩体偏移量,防止找到掩体后坐标紧贴墙面的情况")]
  public SharedFloat coverOffset = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("抵达掩体坐标后时候要看向坐标")]
  public SharedBool lookAtCoverPoint = (SharedBool) false;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("看向掩体坐标方向的容许值(小于该值认为成功)")]
  public SharedFloat rotationEpsilon = (SharedFloat) 0.5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("看向掩体坐标每秒旋转角度")]
  public SharedFloat maxLookAtRotationDelta;
  private Vector3 m_CoverPoint;
  private bool b_FoundCover;
  private BeUnit m_BeUnit;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
  }

  public override void OnStart()
  {
    Vector3 direction = this.transform.forward;
    float num = 0.0f;
    Vector3 destination = this.transform.position;
    while ((double) num <= 360.0)
    {
      RaycastHit hitInfo;
      if (Physics.Raycast(this.transform.position, direction, out hitInfo, this.maxCoverDistance.Value, this.availableLayerCovers.value) && hitInfo.collider.Raycast(new Ray(hitInfo.point - hitInfo.normal * this.maxCoverDistance.Value, hitInfo.normal), out hitInfo, this.maxCoverDistance.Value) && (!((Object) this.avoidTraget.Value != (Object) null) || BehaviorUtility.LineCastObstacle(hitInfo.point, this.avoidTraget.Value.transform.position, this.availableLayerCovers.value)))
      {
        this.m_CoverPoint = hitInfo.point;
        destination = hitInfo.point + hitInfo.normal * this.coverOffset.Value;
        this.b_FoundCover = true;
        break;
      }
      num += this.rayStep.Value;
      direction = Quaternion.Euler(0.0f, this.transform.eulerAngles.y + num, 0.0f) * Vector3.forward;
    }
    if (this.b_FoundCover)
      this.SetDestination(destination);
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if (!this.b_FoundCover)
      return TaskStatus.Failure;
    if (this.HasArrived() || this.agent.reachedEndOfPath)
    {
      this.m_BeUnit.SetStateMachine("STATE_IDLE");
      Quaternion quaternion = Quaternion.LookRotation(this.m_CoverPoint - this.transform.position);
      if (!this.lookAtCoverPoint.Value || (double) Quaternion.Angle(this.transform.rotation, quaternion) < (double) this.rotationEpsilon.Value)
        return TaskStatus.Success;
      this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, quaternion, this.maxLookAtRotationDelta.Value);
    }
    else
      this.m_BeUnit.SetStateMachine("STATE_MOVE");
    return TaskStatus.Running;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_BeUnit.SetStateMachine("STATE_IDLE");
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_CoverPoint = Vector3.zero;
    this.b_FoundCover = false;
  }
}
