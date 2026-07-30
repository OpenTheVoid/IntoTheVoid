// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BezierLerpMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BezierLerpMover : MonoBehaviour
{
  public bool DrawGizMos;
  private Vector3[] m_BezierPointList;
  private Vector3[] m_WaypointList;
  private LayerMask m_ImpactLayers;
  private float m_LastingSec;
  private BezierLerpMover.MoveBy m_MoveBy;
  private BezierLerpMover.MoveByTimeInfo m_MoveByTimeInfo;
  private BezierLerpMover.MoveBySpeedInfo m_MoveBySpeedInfo;
  private const float c_ColliderSpacing = 0.01f;
  private bool m_Started;
  private bool m_IsReachBezierEndPoint;
  private Vector3 m_MoveVelocity;
  private bool m_HasCollided;
  private Collider m_Collider;
  private Transform m_Transform;
  public bool LookAtMoveDir;
  private Vector3 startPos;
  private float maxDistance;
  private bool checkMaxDistance;

  public float MaxDistance
  {
    get => this.maxDistance;
    set => this.maxDistance = value;
  }

  public bool CheckMaxDistance
  {
    get => this.checkMaxDistance;
    set => this.checkMaxDistance = value;
  }

  public void StartMove(Vector3[] pointList, LayerMask impactLayer, float totalTime)
  {
    this.InitializeComponentReferences();
    this.m_BezierPointList = pointList;
    this.m_WaypointList = this.CalBezierWaypoint(pointList);
    this.m_ImpactLayers = impactLayer;
    this.m_Started = true;
    this.m_IsReachBezierEndPoint = false;
    this.m_MoveVelocity = Vector3.zero;
    this.m_HasCollided = false;
    this.m_LastingSec = 0.0f;
    this.m_MoveBy = BezierLerpMover.MoveBy.时间;
    this.m_MoveByTimeInfo = new BezierLerpMover.MoveByTimeInfo()
    {
      TotalTime = totalTime,
      WaypointDeltaTime = totalTime / (float) (this.m_WaypointList.Length - 1)
    };
    if (!this.DrawGizMos)
      return;
    this.DrawBezierLine(this.m_WaypointList);
  }

  private void DrawBezierLine(Vector3[] waypoint)
  {
    LineRenderer lineRenderer = this.gameObject.SafeAddComponent<LineRenderer>();
    lineRenderer.positionCount = waypoint.Length;
    lineRenderer.SetPositions(waypoint);
  }

  public void StartMoveBySpeed(
    Vector3[] pointList,
    LayerMask impactLayer,
    float speed,
    float upAcc,
    float fallAcc,
    float minSpeed)
  {
    this.InitializeComponentReferences();
    this.m_BezierPointList = pointList;
    this.m_WaypointList = this.CalBezierWaypoint(pointList, 50);
    this.m_ImpactLayers = impactLayer;
    this.m_Started = true;
    this.m_IsReachBezierEndPoint = false;
    this.m_MoveVelocity = Vector3.zero;
    this.m_HasCollided = false;
    this.m_LastingSec = 0.0f;
    this.m_MoveBy = BezierLerpMover.MoveBy.速度加速度;
    this.m_MoveBySpeedInfo = new BezierLerpMover.MoveBySpeedInfo()
    {
      Speed = speed,
      UpAcc = upAcc,
      FallAcc = fallAcc,
      MinSpeed = minSpeed,
      CurWaypointIdx = 0,
      HighestWaypointIdx = this.GetHighestWaypointIdx(this.m_WaypointList),
      WaypointDistance = (this.m_WaypointList[0] - this.m_WaypointList[1]).magnitude
    };
    if (!this.DrawGizMos)
      return;
    this.DrawBezierLine(this.m_WaypointList);
  }

  private int GetHighestWaypointIdx(Vector3[] waypointList)
  {
    int highestWaypointIdx = 0;
    for (int index = 0; index < waypointList.Length; ++index)
    {
      if ((double) waypointList[index].y >= (double) waypointList[highestWaypointIdx].y)
        highestWaypointIdx = index;
    }
    return highestWaypointIdx;
  }

  private void InitializeComponentReferences()
  {
    foreach (Collider component in this.GetComponents<Collider>())
    {
      if (!component.isTrigger && component.enabled)
      {
        switch (component)
        {
          case SphereCollider _:
          case CapsuleCollider _:
          case BoxCollider _:
            this.m_Collider = component;
            goto label_6;
          default:
            continue;
        }
      }
    }
label_6:
    this.m_Transform = this.transform;
    this.startPos = this.m_Transform.position;
  }

  private void OnDisable()
  {
    this.m_MoveVelocity = Vector3.zero;
    this.m_IsReachBezierEndPoint = false;
    this.m_Started = false;
    this.m_Transform = (Transform) null;
    this.m_Collider = (Collider) null;
  }

  private void FixedUpdate()
  {
    if (!this.m_Started || this.m_HasCollided)
      return;
    this.m_LastingSec += Time.fixedDeltaTime;
    Vector3 position = this.m_Transform.position;
    Vector3 nextMove = this.GetNextMove();
    this.m_MoveVelocity = nextMove - position;
    if (this.LookAtMoveDir)
    {
      if (this.m_MoveVelocity == Vector3.zero)
        this.m_MoveVelocity = new Vector3(0.0f, 0.0f, 0.0001f);
      this.transform.forward = this.m_MoveVelocity;
    }
    RaycastHit raycastHit;
    if (this.SingleCast(position, this.m_Transform.rotation, this.m_MoveVelocity, out raycastHit))
    {
      this.m_HasCollided = true;
      this.CollisionImplement(raycastHit);
    }
    else if (this.checkMaxDistance && (double) Vector3.Distance(nextMove, this.startPos) >= (double) this.maxDistance)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.gameObject, "OnEntityDestroySelf");
    }
    else
    {
      if (nextMove.IsNaN())
        return;
      this.m_Transform.position = nextMove;
    }
  }

  private Vector3 GetNextMove()
  {
    if (this.m_IsReachBezierEndPoint)
    {
      if (this.m_MoveBy == BezierLerpMover.MoveBy.速度加速度)
      {
        this.m_MoveBySpeedInfo.Speed += this.m_MoveBySpeedInfo.FallAcc * Time.fixedDeltaTime;
        this.m_MoveVelocity = this.m_MoveVelocity.normalized * this.m_MoveBySpeedInfo.Speed * Time.fixedDeltaTime;
      }
      return this.m_Transform.position + this.m_MoveVelocity;
    }
    if (this.m_MoveBy == BezierLerpMover.MoveBy.时间)
    {
      int index = (int) ((double) this.m_LastingSec / (double) this.m_MoveByTimeInfo.TotalTime * (double) (this.m_WaypointList.Length - 1));
      if (index >= this.m_WaypointList.Length - 1)
      {
        this.m_IsReachBezierEndPoint = true;
        return this.GetNextMove();
      }
      float t = (this.m_LastingSec - this.m_MoveByTimeInfo.WaypointDeltaTime * (float) index) / this.m_MoveByTimeInfo.WaypointDeltaTime;
      return Vector3.Lerp(this.m_WaypointList[index], this.m_WaypointList[index + 1], t);
    }
    if (this.m_MoveBy != BezierLerpMover.MoveBy.速度加速度)
      return this.m_Transform.position + this.m_MoveVelocity;
    int curWaypointIdx = this.m_MoveBySpeedInfo.CurWaypointIdx;
    if (curWaypointIdx >= this.m_WaypointList.Length - 1)
    {
      this.m_IsReachBezierEndPoint = true;
      return this.GetNextMove();
    }
    this.m_MoveBySpeedInfo.Speed += (curWaypointIdx < this.m_MoveBySpeedInfo.HighestWaypointIdx ? this.m_MoveBySpeedInfo.UpAcc : this.m_MoveBySpeedInfo.FallAcc) * Time.fixedDeltaTime;
    this.m_MoveBySpeedInfo.Speed = Mathf.Max(this.m_MoveBySpeedInfo.Speed, this.m_MoveBySpeedInfo.MinSpeed);
    Vector3 nextMove = Vector3.MoveTowards(this.transform.position, this.m_WaypointList[curWaypointIdx + 1], this.m_MoveBySpeedInfo.Speed * Time.fixedDeltaTime);
    if ((double) (nextMove - this.m_WaypointList[curWaypointIdx + 1]).sqrMagnitude >= 0.10000000149011612)
      return nextMove;
    ++this.m_MoveBySpeedInfo.CurWaypointIdx;
    return nextMove;
  }

  private void CollisionImplement(RaycastHit hit)
  {
    if ((Object) hit.rigidbody != (Object) null)
      hit.rigidbody.AddForceAtPosition(this.m_MoveVelocity, hit.point);
    Collider collider = hit.collider;
    Vector3 point = hit.point;
    if ((Object) this.m_Collider == (Object) null || this.m_Collider.isTrigger)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider>((object) this.gameObject, "OnEntityTriggerEnter", collider);
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider, Vector3, Vector3>((object) this.gameObject, "OnEntityCollision", collider, point, this.m_MoveVelocity);
  }

  private Vector3[] CalBezierWaypoint(Vector3[] pointList, int wayPointCount = 20)
  {
    Vector3[] vector3Array = new Vector3[wayPointCount];
    float num = 1f / (float) wayPointCount;
    float t = 0.0f;
    for (int index = 0; index < wayPointCount; ++index)
    {
      vector3Array[index] = this.BezierLerp(pointList, t);
      t += num;
    }
    return vector3Array;
  }

  private Vector3 BezierLerp(Vector3[] pointList, float t)
  {
    switch (pointList.Length)
    {
      case 1:
        return pointList[0];
      case 2:
        Vector3 point1 = pointList[0];
        Vector3 point2 = pointList[1];
        return (1f - t) * point1 + t * point2;
      case 3:
        Vector3 point3 = pointList[0];
        Vector3 point4 = pointList[1];
        Vector3 point5 = pointList[2];
        return (float) ((1.0 - (double) t) * (1.0 - (double) t)) * point3 + (float) (2.0 * (double) t * (1.0 - (double) t)) * point4 + t * t * point5;
      default:
        Vector3[] pointList1 = new Vector3[pointList.Length - 1];
        for (int index = 0; index < pointList.Length - 1; ++index)
          pointList1[index] = Vector3.Lerp(pointList[index], pointList[index + 1], t);
        return this.BezierLerp(pointList1, t);
    }
  }

  private bool SingleCast(
    Vector3 position,
    Quaternion rotation,
    Vector3 direction,
    out RaycastHit raycastHit)
  {
    bool flag;
    if (this.m_Collider is SphereCollider collider3)
      flag = Physics.SphereCast(position, collider3.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider3), direction.normalized, out raycastHit, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    else if (this.m_Collider is CapsuleCollider collider2)
    {
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(collider2, position, rotation, out firstEndCap, out secondEndCap);
      float radius = collider2.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider2);
      flag = Physics.CapsuleCast(firstEndCap, secondEndCap, radius, direction.normalized, out raycastHit, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    else
      flag = !(this.m_Collider is BoxCollider collider1) ? Physics.Raycast(position, direction.normalized, out raycastHit, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore) : Physics.BoxCast(this.m_Transform.TransformPoint(collider1.center), collider1.size / 4f, direction.normalized, out raycastHit, this.m_Transform.rotation, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    return flag;
  }

  private enum MoveBy
  {
    时间,
    速度加速度,
  }

  private struct MoveByTimeInfo
  {
    public float TotalTime;
    public float WaypointDeltaTime;
  }

  private struct MoveBySpeedInfo
  {
    public float Speed;
    public float UpAcc;
    public float FallAcc;
    public float MinSpeed;
    public float WaypointDistance;
    public int CurWaypointIdx;
    public int HighestWaypointIdx;
  }
}
