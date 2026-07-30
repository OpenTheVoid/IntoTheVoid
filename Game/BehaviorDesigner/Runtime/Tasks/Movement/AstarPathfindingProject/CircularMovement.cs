// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.CircularMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("指定一个目标绕圆周运动")]
[TaskCategory("A* Movement")]
public class CircularMovement : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻路目标位置(当Target为空时)")]
  public SharedVector3 centerPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("指定Area点")]
  public SharedString areaName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("运动路径的高度")]
  public float moveHeight;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("圆周运动的半径")]
  public float radius;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("使用随机半径")]
  public bool useRandomRadius;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最大半径")]
  public float maxRadius;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最小半径")]
  public float minRadius;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("切换顺时针逆时针运动方向的时间（有时候圆周运动会走到悬崖边、墙边等，这个值就就很有用）")]
  public float revertMoveDirSeconds;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("重新跟随圆周运动目标的时间")]
  public float refollowSeconds = 3f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("圆周运动的目标")]
  public SharedGameObject centerTarget;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("圆周运动圆心配置类型")]
  public CircularMovement.CircularMoveCenterEnum centerPosType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("圆周运动目标配置类型")]
  public TargetType targetType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("圆周运动速度配置类型")]
  public SpeedType speedType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  private float m_DistanceToCenter;
  private float m_RefollowTimer;
  private bool m_MoveRight = true;
  private float m_RevertMoveDirTimer;
  private Vector3 m_RealCenterPos;
  private float m_CircleBandWidth;
  private BeUnit m_BeUnit;

  public override void OnStart()
  {
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
    BehaviorData.SetSpeed(this.m_BeUnit, this.speedType, ref this.speed, this.index.Value);
    BehaviorData.SetTarget(this.targetType, ref this.m_RealCenterPos, this.centerTarget.Value, this.areaName.Value, this.centerPosition.Value);
    if (this.useRandomRadius)
      this.radius = Random.Range(this.minRadius, this.maxRadius);
    this.m_RevertMoveDirTimer = -1f;
    this.m_RefollowTimer = -1f;
    this.m_CircleBandWidth = this.speed.Value * Time.deltaTime;
    this.m_MoveRight = true;
    this.agent.canMove = false;
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if ((double) this.m_RefollowTimer == -1.0 || (double) this.m_RevertMoveDirTimer == -1.0 || this.HasArrived() || this.ReachedNavmeshEdge())
    {
      this.SetDestination(this.Target());
      this.agent.SearchPath();
    }
    this.CalculateTimer();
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
    this.m_DistanceToCenter = 0.0f;
    this.m_RefollowTimer = 0.0f;
    this.m_MoveRight = true;
    this.m_RevertMoveDirTimer = 0.0f;
    this.m_RealCenterPos = Vector3.zero;
    this.m_CircleBandWidth = 0.0f;
    this.m_BeUnit = (BeUnit) null;
  }

  private void CalculateTimer()
  {
    this.m_RefollowTimer += Time.deltaTime;
    if ((double) this.m_RefollowTimer > (double) this.refollowSeconds)
      this.m_RefollowTimer = -1f;
    this.m_RevertMoveDirTimer += Time.deltaTime;
    if ((double) this.m_RevertMoveDirTimer <= (double) this.revertMoveDirSeconds && !this.ReachedNavmeshEdge())
      return;
    this.m_RevertMoveDirTimer = -1f;
    this.m_MoveRight = !this.m_MoveRight;
  }

  private bool ReachedNavmeshEdge() => this.agent.reachedEndOfPath && !this.agent.pathPending;

  private Vector3 Target()
  {
    this.CalDistanceToCenter();
    Vector3 refPosition = Vector3.zero;
    int num = this.GetInCirclePos(ref refPosition) || this.GetOutCirclePos(ref refPosition) ? 1 : (this.GetOnCirclePos(out refPosition) ? 1 : 0);
    Utility.ProjectionOnGround(ref refPosition);
    refPosition.y += this.moveHeight;
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    return refPosition;
  }

  private void CalDistanceToCenter()
  {
    this.m_DistanceToCenter = Vector3.Distance(this.transform.position, this.m_RealCenterPos);
  }

  private bool GetInCirclePos(ref Vector3 refPosition)
  {
    if ((double) this.m_DistanceToCenter > (double) this.radius - (double) this.m_CircleBandWidth)
      return false;
    Vector3 forward = this.m_RealCenterPos - this.agent.position;
    float num = (float) ((double) this.radius / 2.0 * ((double) this.radius / 2.0));
    Vector3 vector3 = (double) forward.sqrMagnitude >= (double) num ? this.GetRightDir(forward) : -forward;
    vector3 = vector3.normalized;
    refPosition = this.agent.position + vector3 * this.speed.Value;
    return true;
  }

  private bool GetOutCirclePos(ref Vector3 refPosition)
  {
    if ((double) this.m_DistanceToCenter < (double) this.radius + (double) this.m_CircleBandWidth)
      return false;
    Vector3 vector3_1 = this.m_RealCenterPos - this.agent.position;
    float num = (float) ((double) this.radius * 1.5 * ((double) this.radius * 1.5));
    Vector3 vector3_2 = vector3_1;
    if ((double) vector3_1.sqrMagnitude < (double) num)
      vector3_2 = this.GetCutOffDir(this.m_RealCenterPos, this.radius, this.agent.position);
    vector3_2 = vector3_2.normalized;
    refPosition = this.agent.position + vector3_2 * this.speed.Value;
    return true;
  }

  private bool GetOnCirclePos(out Vector3 refPosition)
  {
    Vector3 normalized = (this.agent.position + this.GetRightDir(this.m_RealCenterPos - this.agent.position).normalized * this.speed.Value - this.m_RealCenterPos).normalized;
    refPosition = this.m_RealCenterPos + normalized * this.radius;
    return true;
  }

  private Vector3 GetRightDir(Vector3 forward)
  {
    return Quaternion.AngleAxis(this.m_MoveRight ? 90f : -90f, Vector3.up) * forward;
  }

  private Vector3 GetCutOffDir(Vector3 circlePoint, float radius, Vector3 outPoint)
  {
    outPoint.y = circlePoint.y;
    Vector3 vector3 = circlePoint - outPoint;
    float magnitude = vector3.magnitude;
    float num = Mathf.Asin(radius / magnitude) * 57.29578f;
    return Quaternion.AngleAxis(this.m_MoveRight ? num : -num, Vector3.up) * vector3;
  }

  public enum CircularMoveCenterEnum
  {
    根据目标,
    根据Area获取,
  }
}
